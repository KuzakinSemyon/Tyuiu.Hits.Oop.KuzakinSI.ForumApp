using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ForumApp.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Question>(entity =>
        {
            entity.HasKey(q => q.Id);
            entity.Property(q => q.Title).IsRequired().HasMaxLength(150);
            entity.Property(q => q.Content).IsRequired();
            entity.Property(q => q.Category).IsRequired().HasMaxLength(50);
            entity.Property(q => q.AuthorName).IsRequired().HasMaxLength(80);

            entity.HasMany(q => q.Answers)
                  .WithOne(a => a.Question)
                  .HasForeignKey(a => a.QuestionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Answer>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Content).IsRequired();
            entity.Property(a => a.AuthorName).IsRequired().HasMaxLength(80);
        });

        builder.Entity<Question>().HasData(
            new Question
            {
                Id = 1,
                Title = "Как правильно настроить Dependency Injection для DbContext в Blazor Server?",
                Content = "В приложении на .NET 8 (Interactive Server) возникает ошибка параллельного обращения к ApplicationDbContext при быстрых кликах пользователя. Как лучше регистрировать сервис и контекст базы данных — через AddScoped или AddDbContextFactory?",
                Category = "Blazor",
                AuthorName = "Алексей Соколов",
                Rating = 14,
                IsClosed = false,
                IsHiddenByModerator = false,
                CreatedAt = new DateTime(2026, 5, 10, 9, 15, 0, DateTimeKind.Utc)
            },
            new Question
            {
                Id = 2,
                Title = "Разница между AsNoTracking() и обычным запросом в Entity Framework Core",
                Content = "Подскажите, в каких сценариях обязательно использовать AsNoTracking() при чтении списков сущностей из SQLite, а когда отслеживание изменений (Change Tracker) действительно необходимо?",
                Category = "Entity Framework",
                AuthorName = "Мария Волкова",
                Rating = 9,
                IsClosed = false,
                IsHiddenByModerator = false,
                CreatedAt = new DateTime(2026, 5, 11, 14, 20, 0, DateTimeKind.Utc)
            },
            new Question
            {
                Id = 3,
                Title = "Использование record vs class для DTO и доменных моделей в C# 12",
                Content = "Обсуждаем на курсе ООП: когда лучше выбирать record (value-based equality и immutability), а когда классический class с get/set свойствами — особенно при работе с формами EditForm в Blazor.",
                Category = "C# / .NET",
                AuthorName = "Дмитрий Кузнецов",
                Rating = 11,
                IsClosed = true,
                IsHiddenByModerator = false,
                CreatedAt = new DateTime(2026, 5, 8, 17, 45, 0, DateTimeKind.Utc)
            },
            new Question
            {
                Id = 4,
                Title = "Какую IDE и расширения вы используете для разработки на .NET 8?",
                Content = "Делитесь опытом: Visual Studio 2022, JetBrains Rider или VS Code с C# Dev Kit? Какие плагины помогают быстрее отлаживать Razor-компоненты и миграции EF Core?",
                Category = "Оффтоп",
                AuthorName = "Екатерина Морозова",
                Rating = 5,
                IsClosed = false,
                IsHiddenByModerator = false,
                CreatedAt = new DateTime(2026, 5, 12, 11, 0, 0, DateTimeKind.Utc)
            },
            new Question
            {
                Id = 5,
                Title = "Проверка скрытия темы модератором (оффтоп-дубликат)",
                Content = "Этот вопрос скрыт модератором как дубликат существующего обсуждения, но остаётся доступным в режиме модератора для аудита или восстановления.",
                Category = "Оффтоп",
                AuthorName = "Тестовый Пользователь",
                Rating = -2,
                IsClosed = true,
                IsHiddenByModerator = true,
                CreatedAt = new DateTime(2026, 5, 9, 8, 10, 0, DateTimeKind.Utc)
            }
        );

        builder.Entity<Answer>().HasData(
            new Answer
            {
                Id = 1,
                QuestionId = 1,
                Content = "Для Blazor Interactive Server в рамках одного SignalR-соединения стандартный Scoped DbContext живёт всё время жизни цепи (circuit). Чтобы избежать конкурентных вызовов в рамках одного компонента, используйте async/await последовательно или применяйте IDbContextFactory<ApplicationDbContext>, создавая короткоживущий контекст на каждую операцию сервиса.",
                AuthorName = "Игорь Петров",
                Rating = 12,
                IsAccepted = true,
                IsHiddenByModerator = false,
                CreatedAt = new DateTime(2026, 5, 10, 10, 5, 0, DateTimeKind.Utc)
            },
            new Answer
            {
                Id = 2,
                QuestionId = 1,
                Content = "Дополню: если вы используете Scoped DbContext и один сервис на компонент, важно не запускать несколько async-запросов через Task.WhenAll к одному и тому же экземпляру DbContext.",
                AuthorName = "Анна Белова",
                Rating = 4,
                IsAccepted = false,
                IsHiddenByModerator = false,
                CreatedAt = new DateTime(2026, 5, 10, 12, 30, 0, DateTimeKind.Utc)
            },
            new Answer
            {
                Id = 3,
                QuestionId = 2,
                Content = "AsNoTracking() отключает помещение загруженных сущностей в ChangeTracker. Это снижает потребление памяти и ускоряет read-only выборки (например, главную страницу со списком тем). Для редактирования или удаления лучше загружать сущность с отслеживанием.",
                AuthorName = "Сергей Новиков",
                Rating = 8,
                IsAccepted = true,
                IsHiddenByModerator = false,
                CreatedAt = new DateTime(2026, 5, 11, 15, 10, 0, DateTimeKind.Utc)
            },
            new Answer
            {
                Id = 4,
                QuestionId = 3,
                Content = "Для EditForm в Blazor удобнее использовать изменяемые классы (class) или отдельные ViewModel-классы с DataAnnotations, так как двухсторонняя привязка @bind-Value требует сеттеров свойств. Для неизменяемых DTO и результатов запросов отлично подходят record.",
                AuthorName = "Ольга Смирнова",
                Rating = 7,
                IsAccepted = true,
                IsHiddenByModerator = false,
                CreatedAt = new DateTime(2026, 5, 8, 19, 0, 0, DateTimeKind.Utc)
            },
            new Answer
            {
                Id = 5,
                QuestionId = 2,
                Content = "Неинформативный комментарий, скрытый модератором в качестве демонстрации фильтрации контента.",
                AuthorName = "Гость",
                Rating = -3,
                IsAccepted = false,
                IsHiddenByModerator = true,
                CreatedAt = new DateTime(2026, 5, 11, 16, 40, 0, DateTimeKind.Utc)
            }
        );
    }
}
