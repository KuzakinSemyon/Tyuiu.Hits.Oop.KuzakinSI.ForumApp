using System.ComponentModel.DataAnnotations;

namespace ForumApp.Data;

public class Answer
{
    public int Id { get; set; }

    public int QuestionId { get; set; }

    public Question? Question { get; set; }

    [Required(ErrorMessage = "Текст ответа обязателен для заполнения.")]
    [MinLength(5, ErrorMessage = "Ответ должен содержать не менее 5 символов.")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите имя автора ответа.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Имя автора должно содержать от 2 до 80 символов.")]
    public string AuthorName { get; set; } = string.Empty;

    public int Rating { get; set; } = 0;

    public bool IsAccepted { get; set; } = false;

    public bool IsHiddenByModerator { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
