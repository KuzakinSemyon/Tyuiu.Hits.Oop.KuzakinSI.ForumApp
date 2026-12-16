using ForumApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ForumApp.Data.Services;

public class SqliteForumService : IForumService
{
    private readonly ApplicationDbContext _context;

    public SqliteForumService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Question>> GetAllQuestionsAsync(bool includeHidden = false)
    {
        var query = _context.Questions
            .AsNoTracking()
            .Include(q => q.Answers)
            .AsQueryable();

        if (!includeHidden)
        {
            query = query.Where(q => !q.IsHiddenByModerator);
        }

        var questions = await query
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();

        if (!includeHidden)
        {
            foreach (var question in questions)
            {
                question.Answers = question.Answers
                    .Where(a => !a.IsHiddenByModerator)
                    .ToList();
            }
        }

        return questions;
    }

    public async Task<Question?> GetQuestionByIdAsync(int id, bool includeHiddenAnswers = false)
    {
        var question = await _context.Questions
            .AsNoTracking()
            .Include(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (question is null)
        {
            return null;
        }

        if (!includeHiddenAnswers)
        {
            question.Answers = question.Answers
                .Where(a => !a.IsHiddenByModerator)
                .ToList();
        }

        question.Answers = question.Answers
            .OrderByDescending(a => a.IsAccepted)
            .ThenByDescending(a => a.Rating)
            .ThenBy(a => a.CreatedAt)
            .ToList();

        return question;
    }

    public async Task<Question> CreateQuestionAsync(Question question)
    {
        var entity = new Question
        {
            Title = question.Title.Trim(),
            Content = question.Content.Trim(),
            Category = question.Category.Trim(),
            AuthorName = question.AuthorName.Trim(),
            Rating = 0,
            IsClosed = false,
            IsHiddenByModerator = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Questions.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateQuestionAsync(Question question)
    {
        var existing = await _context.Questions.FindAsync(question.Id);
        if (existing is null)
        {
            return false;
        }

        existing.Title = question.Title.Trim();
        existing.Content = question.Content.Trim();
        existing.Category = question.Category.Trim();
        existing.AuthorName = question.AuthorName.Trim();

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteQuestionAsync(int id)
    {
        var existing = await _context.Questions.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        _context.Questions.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Answer?> AddAnswerAsync(Answer answer)
    {
        var question = await _context.Questions.FindAsync(answer.QuestionId);
        if (question is null || question.IsClosed)
        {
            return null;
        }

        var entity = new Answer
        {
            QuestionId = answer.QuestionId,
            Content = answer.Content.Trim(),
            AuthorName = answer.AuthorName.Trim(),
            Rating = 0,
            IsAccepted = false,
            IsHiddenByModerator = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Answers.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAnswerAsync(int answerId)
    {
        var existing = await _context.Answers.FindAsync(answerId);
        if (existing is null)
        {
            return false;
        }

        _context.Answers.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int?> ChangeQuestionRatingAsync(int questionId, int delta)
    {
        var question = await _context.Questions.FindAsync(questionId);
        if (question is null)
        {
            return null;
        }

        question.Rating += delta;
        await _context.SaveChangesAsync();
        return question.Rating;
    }

    public async Task<int?> ChangeAnswerRatingAsync(int answerId, int delta)
    {
        var answer = await _context.Answers.FindAsync(answerId);
        if (answer is null)
        {
            return null;
        }

        answer.Rating += delta;
        await _context.SaveChangesAsync();
        return answer.Rating;
    }

    public async Task<bool> ToggleAcceptAnswerAsync(int questionId, int answerId)
    {
        var answers = await _context.Answers
            .Where(a => a.QuestionId == questionId)
            .ToListAsync();

        var target = answers.FirstOrDefault(a => a.Id == answerId);
        if (target is null)
        {
            return false;
        }

        var newState = !target.IsAccepted;
        foreach (var answer in answers)
        {
            answer.IsAccepted = answer.Id == answerId && newState;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleQuestionClosedAsync(int questionId)
    {
        var question = await _context.Questions.FindAsync(questionId);
        if (question is null)
        {
            return false;
        }

        question.IsClosed = !question.IsClosed;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleQuestionHiddenAsync(int questionId)
    {
        var question = await _context.Questions.FindAsync(questionId);
        if (question is null)
        {
            return false;
        }

        question.IsHiddenByModerator = !question.IsHiddenByModerator;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleAnswerHiddenAsync(int answerId)
    {
        var answer = await _context.Answers.FindAsync(answerId);
        if (answer is null)
        {
            return false;
        }

        answer.IsHiddenByModerator = !answer.IsHiddenByModerator;
        await _context.SaveChangesAsync();
        return true;
    }
}
