-- Создания роли гостя
CREATE USER app_guest WITH PASSWORD 'guest123';
GRANT CONNECT ON DATABASE product_reviews TO app_guest;
GRANT USAGE ON SCHEMA public TO guest;
GRANT SELECT ON categories, products, reviews TO guest;

-- Создания роли пользователя
CREATE USER app_user WITH PASSWORD 'user123';
GRANT CONNECT ON DATABASE product_reviews TO app_user;
GRANT USAGE ON SCHEMA public TO app_user;
GRANT SELECT ON categories, products, reviews TO app_user;
GRANT INSERT ON reviews TO app_user;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO app_user;

-- Создания роли администратора
CREATE USER app_admin WITH PASSWORD 'admin123';
GRANT CONNECT ON DATABASE product_reviews TO app_admin;
GRANT USAGE ON SCHEMA public TO app_admin;
GRANT SELECT, INSERT, UPDATE, DELETE ON categories, products, customers, reviews TO app_admin;
GRANT USAGE, SELECT, UPDATE ON ALL SEQUENCES IN SCHEMA public TO app_admin;

-- Создания маски для чуствительной информаций
CREATE VIEW v_customers_masked AS
SELECT
    customer_id,
    full_name,
    REGEXP_REPLACE(email, '^[^@]+', '***') AS email_masked,
    LEFT(phone, 4) || '***' || RIGHT(phone, 2) AS phone_masked
FROM customers;

GRANT SELECT ON v_customers_masked TO app_user;
GRANT SELECT ON v_customers_masked TO app_guest;
