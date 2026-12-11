# Product reviews API

Учебная практика, УрТИСИ СиБГУТИ.\
Данный проект является реализацией API для учебной практики по теме: "система оценки и анализа отзывов о продуктах."

## Стек
- ASP.NET Core 11 MVC
- PostgreSQL 19
- pgAdmin

## Запуск
1. Создать БД: последовательно выполнить команды из папки `sql/` (01 -> 06)
2. В `appsettings.json` прописать строку подключения (*Так как проект учебный логин и пароль предоставлены в таблице ниже*)

| Логин     | Пароль   |
| :-------- | :------- |
| app_guest | guest123 |
| app_user  | user123  |
| app_admin | admin123 |

3. `dotnet restore` -> `dotnet run`

## API Reference
> В разработке

## License
[MIT](https://choosealicense.com/licenses/mit/)
