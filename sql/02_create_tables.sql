-- Создания таблицы категории
CREATE TABLE categories (
	category_id SERIAL PRIMARY KEY,
	name VARCHAR(100) NOT NULL UNIQUE
);

-- Создания таблицы товаров
CREATE TABLE products (
	product_id SERIAL PRIMARY KEY,
	category_id INT NOT NULL REFERENCES categories(category_id) ON DELETE RESTRICT,
	name VARCHAR(100) NOT NULL,
	description TEXT,
	price NUMERIC(10,2) NOT NULL CHECK (price >= 0)
);

-- Создания таблицы пользователей
CREATE TABLE customers (
	customer_id SERIAL PRIMARY KEY,
	full_name VARCHAR(150) NOT NULL,
	email VARCHAR(100) UNIQUE NOT NULL CHECK (email LIKE '%@%'),
	phone VARCHAR(15) UNIQUE
);

-- Создания таблицы отзывов
CREATE TABLE reviews (
	review_id SERIAL PRIMARY KEY,
	customer_id INT REFERENCES customers(customer_id) ON DELETE SET NULL,
	product_id INT NOT NULL REFERENCES products(product_id) ON DELETE CASCADE,
	review_text TEXT,
	review_date DATE NOT NULL DEFAULT CURRENT_DATE,
	rating INT NOT NULL CHECK (rating >= 1 AND rating <= 5)
);
