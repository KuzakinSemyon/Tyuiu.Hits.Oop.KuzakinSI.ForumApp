using System.ComponentModel.DataAnnotations;

namespace ForumApp.Data;

public class Question
{
    public static readonly string[] Categories =
    [
        "C# / .NET",
        "Blazor",
        "Entity Framework",
        "Оффтоп"
    ];

    public int Id { get; set; }

    [Required(ErrorMessage = "Заголовок вопроса обязателен для заполнения.")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "Заголовок должен содержать от 5 до 150 символов.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Текст вопроса обязателен для заполнения.")]
    [MinLength(10, ErrorMessage = "Описание вопроса должно содержать не менее 10 символов.")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Выберите категорию вопроса.")]
    [StringLength(50)]
    public string Category { get; set; } = "C# / .NET";

    [Required(ErrorMessage = "Укажите имя автора.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Имя автора должно содержать от 2 до 80 символов.")]
    public string AuthorName { get; set; } = string.Empty;

    public int Rating { get; set; } = 0;

    public bool IsClosed { get; set; } = false;

    public bool IsHiddenByModerator { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Answer> Answers { get; set; } = new();
}
