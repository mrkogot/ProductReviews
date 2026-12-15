const ADMIN_PASSWORD = "admin123"; // Хранения паролей было упрощен
const STORAGE_KEY = "currentUser";

function getCurrentUser() {
    const raw = localStorage.getItem(STORAGE_KEY);
    return raw ? JSON.parse(raw) : null;
}
function setCurrentUser(user) {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(user));
}
function clearCurrentUser() {
    localStorage.removeItem(STORAGE_KEY);
}
async function login() {
    const password = prompt("Введите пароль администратора(admin123) (или оставьте пустым для входа как пользователь):");
    if (password === null) return;

    const customers = await (await fetch("/api/customers")).json();

    const isAdmin = password === ADMIN_PASSWORD;
    const user = customers[0];

    setCurrentUser({
        customerId: user.customerId,
        fullName: user.fullName,
        role: isAdmin ? "admin" : "user"
    });

    alert(isAdmin
        ? `Вход выполнен как администратор: ${user.fullName}`
        : `Вход выполнен как пользователь: ${user.fullName}`);

    renderAuthPanel()
}

function renderAuthPanel() {
    const user = getCurrentUser();
    const panel = document.getElementById("authPanel");

    if (!user) {
        panel.innerHTML = `<button id="loginBtn" class="btn btn-outline-primary">Войти</button>`;
        document.getElementById("loginBtn").addEventListener("click", login);
    } else {
        panel.innerHTML = `
            <span class="me-2">Вы вошли как <b>${user.fullName}</b> (${user.role})</span>
            <button id="logoutBtn" class="btn btn-outline-secondary btn-sm">Выйти</button>`;
        document.getElementById("logoutBtn").addEventListener("click", logout);
    }
}

function logout() {
    clearCurrentUser();
    renderAuthPanel();
    loadProducts();
}

async function loadCategories() {
    const data = await (await fetch("/api/categories")).json()
    const select = document.getElementById("categoryFilter")

    data.forEach(c => {
        select.innerHTML += `<option value="${c.categoryId}">${c.name}</option>`
    });
}

async function loadProducts() {
    let url = "/api/products";
    const category = document.getElementById("categoryFilter").value;
    const sort = document.getElementById("sortSelect").value;

    const params = new URLSearchParams();
    if (category) params.append("categoryId", category);
    if (sort) params.append("sort", sort);
    if (params.toString()) url += "?" + params.toString();

    const data = await (await fetch(url)).json()
    const tbody = document.getElementById("productsBody")

    tbody.innerHTML = "";

    data.forEach(p => {
        tbody.innerHTML += `
            <tr>
                <td>${p.name}</td>
                <td>${p.categoryName ?? ""}</td>
                <td>${p.price.toFixed(2)} ₽</td>
                <td>${p.avgRating ?? "-"} (${p.reviewsCount})</td>
                <td><button class="btn btn-primary btn-sm" onclick="openReviews(${p.productId})">Карточка</button></td>
            </tr>`;
    });
}

async function openReviews(productId) {
    const p = await (await fetch(`/api/products/${productId}`)).json();
    const user = getCurrentUser();

    let html = `
        <hr>
        <h2>Карточка товара</h2>
        <h3>${p.name} <small>(${p.categoryName})</small></h3>
        <p><b>Цена:</b> ${p.price.toFixed(2)} ₽</p>
        <p>${p.description ?? ""}</p>
        <h4>Отзывы (${p.reviews.length})</h4>
        <ul class="reviews-list">`;

    p.reviews.forEach(r => {
        const deleteBtn = user?.role === "admin"
            ? `<button class="btn btn-danger btn-sm ms-2"
                onclick="deleteReview(${r.reviewId}, ${p.productId})">Удалить</button>`
            : "";

        html += `<li>
        <b>${r.author}</b> — ${r.rating}/5 ${deleteBtn}
        <br>${r.reviewText ?? "<i>(без текста)</i>"}
        <br><small>${r.reviewDate}</small>
    </li>`;
    });

    if (user) {
        html += `</ul>
        <form id="reviewForm" class="form-control row">
            <input type="hidden" name="productId" value="${p.productId}" required>
            <input type="hidden" name="customerId" value="${user.customerId}" required>
            <label>Оценка:
                <select class="mb-3" name="rating">
                    <option value="5">5 &#9733;</option>
                    <option value="4">4 &#9733;</option>
                    <option value="3">3 &#9733;</option>
                    <option value="2">2 &#9733;</option>
                    <option value="1">1 &#9733;</option>
                </select>
            </label>
            <textarea name="reviewText" placeholder="Ваш отзыв" maxlength="2000"></textarea>
            <button type="submit" class="btn btn-primary">Добавить отзыв</button>
        </form>`;

        document.getElementById("reviewPanel").innerHTML = html;
        document.getElementById("reviewForm").addEventListener("submit", submitReview);
    }
    else {
        html += `</ul>
        <p class="text-muted">Остовлять отзыву могут только зарегестрированый пользователи</p>`;
        document.getElementById("reviewPanel").innerHTML = html;
    }
}

async function submitReview(e) {
    e.preventDefault();

    const form = e.target;
    const body = {
        productId: +form.productId.value,
        customerId: +form.customerId.value,
        rating: +form.rating.value,
        reviewText: form.reviewText.value || null
    };

    const res = await fetch("/api/reviews", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
    });

    if (res.ok) {
        const data = await res.json();
        openReviews(data.productId);
    } else {
        const err = await res.json();
        alert("Ошибка: " + (err.message ?? "неизвестная"));
    }
}

async function deleteReview(reviewId, productId) {
    if (!confirm("Удалить отзыв?")) return;

    const res = await fetch(`/api/reviews/${reviewId}`, {
        method: "DELETE"
    });

    if (res.ok) {
        openReviews(productId);   // перерисовать карточку
    } else {
        alert("Не удалось удалить отзыв");
    }
}

document.getElementById("categoryFilter").addEventListener("change", loadProducts);
document.getElementById("sortSelect").addEventListener("change", loadProducts);

renderAuthPanel();
loadCategories()
loadProducts()
