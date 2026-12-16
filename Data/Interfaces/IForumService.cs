namespace ForumApp.Data.Interfaces;

public interface IForumService
{
    Task<List<Question>> GetAllQuestionsAsync(bool includeHidden = false);

    Task<Question?> GetQuestionByIdAsync(int id, bool includeHiddenAnswers = false);

    Task<Question> CreateQuestionAsync(Question question);

    Task<bool> UpdateQuestionAsync(Question question);

    Task<bool> DeleteQuestionAsync(int id);

    Task<Answer?> AddAnswerAsync(Answer answer);

    Task<bool> DeleteAnswerAsync(int answerId);

    Task<int?> ChangeQuestionRatingAsync(int questionId, int delta);

    Task<int?> ChangeAnswerRatingAsync(int answerId, int delta);

    Task<bool> ToggleAcceptAnswerAsync(int questionId, int answerId);

    Task<bool> ToggleQuestionClosedAsync(int questionId);

    Task<bool> ToggleQuestionHiddenAsync(int questionId);

    Task<bool> ToggleAnswerHiddenAsync(int answerId);
}
