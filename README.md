# ForumApp — Форум вопросов и ответов (Вариант №17)

Итоговый проект по дисциплине **«Объектно-ориентированное программирование C#»** на платформе **.NET 8** (ASP.NET Core Blazor Web App, Interactive Server, Entity Framework Core + SQLite, Bootstrap 5).

## Функциональные возможности

- **Лента вопросов (`Home.razor`, `/`)**:
  - Отображение вопросов в виде карточек с категорией, рейтингом, автором, датой и количеством ответов.
  - Живой поиск по заголовку и тексту вопроса.
  - Фильтрация по категориям (`C# / .NET`, `Blazor`, `Entity Framework`, `Оффтоп`).
  - Изменение рейтинга вопросов (`▲` / `▼`).
  - Переключатель **«Режим модератора»**: просмотр скрытых тем, скрытие/показ вопроса, закрытие/открытие обсуждения, удаление темы.
- **Создание и редактирование вопросов (`QuestionForm.razor`, `/questions/add`, `/questions/edit/{Id}`)**:
  - Формы на базе `EditForm`, `DataAnnotationsValidator`, `ValidationSummary`, `ValidationMessage`.
  - Валидация длины заголовка (5–150 символов), текста вопроса, категории и имени автора.
- **Просмотр обсуждения (`QuestionDetails.razor`, `/questions/{Id}`)**:
  - Полный текст вопроса, управление рейтингом вопроса и каждого ответа (`▲` / `▼`).
  - Отметка **«Лучший ответ»** (закрепляется вверху списка ответов).
  - Форма добавления ответа (автоматически блокируется, если тема закрыта).
  - Действия модератора для ответов и самой темы (скрытие/показ, удаление, закрытие/открытие).

## Архитектура проекта

```text
ForumApp/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   ├── MainLayout.razor.css
│   │   ├── NavMenu.razor
│   │   └── NavMenu.razor.css
│   ├── Pages/
│   │   ├── Error.razor
│   │   ├── Home.razor
│   │   ├── QuestionDetails.razor
│   │   └── QuestionForm.razor
│   ├── _Imports.razor
│   ├── App.razor
│   └── Routes.razor
├── Data/
│   ├── Interfaces/
│   │   └── IForumService.cs
│   ├── Services/
│   │   └── SqliteForumService.cs
│   ├── Answer.cs
│   ├── ApplicationDbContext.cs
│   ├── ApplicationUser.cs
│   └── Question.cs
├── Properties/
│   └── launchSettings.json
├── wwwroot/
│   └── app.css
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── ForumApp.csproj
└── README.md
```

## Требования и запуск

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Инструмент командной строки EF Core (если не установлен):

```bash
dotnet tool install --global dotnet-ef
```

### Пошаговый запуск

```bash
cd ForumApp
dotnet restore
dotnet ef migrations add InitForum
dotnet ef database update
dotnet run
```

После запуска откройте в браузере адрес, указанный в консоли (по умолчанию `http://localhost:5180` или `https://localhost:7180`).
База данных SQLite (`forum.db`) будет автоматически создана и заполнена начальными тестовыми вопросами и ответами через `HasData`.
