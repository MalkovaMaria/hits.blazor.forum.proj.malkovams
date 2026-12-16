
using Microsoft.EntityFrameworkCore;
using TodoServerApp.Data.Interfaces;

namespace TodoServerApp.Data.Services
{
    public class MSSQLDataService(ApplicationDbContext context) : IDataService
    {
        public async Task<IEnumerable<Question>> GetAllAsync()
        {
            return await context.Questions
                .Include(q => q.Category)
                .Include(q => q.Answers.Where(
                    a => a.ModerationStatus == ModerationStatus.Approved))
                .Include(q => q.Votes)
                .Where(q => q.ModerationStatus == ModerationStatus.Approved)
                .OrderByDescending(q => q.CreateData)
                .ToListAsync();
        }
        public async Task<Question?> GetQuestionAsync(int id)
        {
            return await context.Questions
                .AsNoTracking()
                .Include(q => q.Category)
                .Include(q => q.Votes)
                .Include(q => q.Answers.Where(
                    a => a.ModerationStatus != ModerationStatus.Rejected))
                .ThenInclude(a => a.Votes)
                .FirstOrDefaultAsync(q =>
                    q.Id == id &&
                    q.ModerationStatus == ModerationStatus.Approved);
        }

        public async Task<Question?> GetQuestionForEditAsync(
            int id, string userId)
        {
            return await context.Questions
                .Include(q => q.Category)
                .FirstOrDefaultAsync(q =>
                    q.Id == id && q.AuthorId == userId);
        }

        public async Task SaveAsync(Question question, string userId)
        {
            if (question.Id == 0)
            {
                question.AuthorId = userId;
                question.CreateData = DateTime.Now;
                question.ModerationStatus = ModerationStatus.Pending;

                context.Questions.Add(question);
            }
            else
            {
                var existing = await context.Questions
                    .FirstOrDefaultAsync(q =>
                        q.Id == question.Id && q.AuthorId == userId);

                if (existing == null)
                    throw new UnauthorizedAccessException();

                existing.Title = question.Title;
                existing.Description = question.Description;
                existing.CategoryId = question.CategoryId;
                existing.ModerationStatus = ModerationStatus.Pending;
                existing.ModeratorId = null;
                existing.ModeratedAt = null;
            }

            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(
        int id,
        string userId,
        bool isModerator = false)
        {
            var question = await context.Questions
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
                throw new InvalidOperationException("Вопрос не найден.");

            if (!isModerator && question.AuthorId != userId)
                throw new UnauthorizedAccessException();

            context.Questions.Remove(question);

            await context.SaveChangesAsync();
        }

        public async Task SaveAnswerAsync(Answer answer, string userId)
        {
            var question = await context.Questions
                .FirstOrDefaultAsync(q =>
                    q.Id == answer.QuestionId &&
                    q.ModerationStatus == ModerationStatus.Approved);

            if (question == null)
                throw new InvalidOperationException("Вопрос не найден.");

            answer.AuthorId = userId;
            answer.CreateData = DateTime.Now;
            answer.ModerationStatus = ModerationStatus.Pending;

            context.Answers.Add(answer);
            await context.SaveChangesAsync();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
            return await context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task VoteQuestionAsync(
            int questionId, string userId, int value)
        {
            if (value != 1 && value != -1)
                throw new ArgumentException("Недопустимый голос.");

            var question = await context.Questions
                .FirstOrDefaultAsync(q =>
                    q.Id == questionId &&
                    q.ModerationStatus == ModerationStatus.Approved);

            if (question == null)
                throw new InvalidOperationException("Вопрос не найден.");

            var vote = await context.QuestionVotes
                .FirstOrDefaultAsync(v =>
                    v.QuestionId == questionId && v.UserId == userId);

            if (vote == null)
            {
                context.QuestionVotes.Add(new QuestionVote
                {
                    QuestionId = questionId,
                    UserId = userId,
                    Value = value
                });
            }
            else if (vote.Value == value)
            {
                context.QuestionVotes.Remove(vote);
            }
            else
            {
                vote.Value = value;
            }

            await context.SaveChangesAsync();
        }

        public async Task VoteAnswerAsync(
            int answerId, string userId, int value)
        {
            if (value != 1 && value != -1)
                throw new ArgumentException("Недопустимый голос.");

            var answer = await context.Answers
                .FirstOrDefaultAsync(a =>
                    a.Id == answerId &&
                    a.ModerationStatus == ModerationStatus.Approved);

            if (answer == null)
                throw new InvalidOperationException("Ответ не найден.");

            var vote = await context.AnswerVotes
                .FirstOrDefaultAsync(v =>
                    v.AnswerId == answerId && v.UserId == userId);

            if (vote == null)
            {
                context.AnswerVotes.Add(new AnswerVote
                {
                    AnswerId = answerId,
                    UserId = userId,
                    Value = value
                });
            }
            else if (vote.Value == value)
            {
                context.AnswerVotes.Remove(vote);
            }
            else
            {
                vote.Value = value;
            }

            await context.SaveChangesAsync();
        }

        public async Task<List<Question>> GetPendingQuestionsAsync()
        {
            return await context.Questions
                .Include(q => q.Category)
                .Where(q => q.ModerationStatus == ModerationStatus.Pending)
                .OrderBy(q => q.CreateData)
                .ToListAsync();
        }

        public async Task<List<Answer>> GetPendingAnswersAsync()
        {
            return await context.Answers
                .Include(a => a.Question)
                .Where(a => a.ModerationStatus == ModerationStatus.Pending)
                .OrderBy(a => a.CreateData)
                .ToListAsync();
        }

        public async Task ModerateQuestionAsync(
            int id, string moderatorId, ModerationStatus status)
        {
            var question = await context.Questions.FindAsync(id);

            if (question == null)
                throw new InvalidOperationException("Вопрос не найден.");

            question.ModerationStatus = status;
            question.ModeratorId = moderatorId;
            question.ModeratedAt = DateTime.Now;

            await context.SaveChangesAsync();
        }

        public async Task ModerateAnswerAsync(
            int id, string moderatorId, ModerationStatus status)
        {
            var answer = await context.Answers.FindAsync(id);

            if (answer == null)
                throw new InvalidOperationException("Ответ не найден.");

            answer.ModerationStatus = status;
            answer.ModeratorId = moderatorId;
            answer.ModeratedAt = DateTime.Now;

            await context.SaveChangesAsync();
        }

        public async Task<List<Question>> GetMyQuestionsAsync(string userId)
        {
            return await context.Questions
                .AsNoTracking()
                .Include(q => q.Category)
                .Include(q => q.Answers.Where(
                    a => a.ModerationStatus != ModerationStatus.Rejected))
                .Where(q => q.AuthorId == userId)
                .OrderByDescending(q => q.CreateData)
                .ToListAsync();
        }

        public async Task SuggestCategoryAsync(
        string name,
        string userId,
        string? authorName)
        {
            name = name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException(
                    "Название категории не может быть пустым.");

            bool categoryExists = await context.Categories
                .AnyAsync(c => c.Name.ToLower() == name.ToLower());

            if (categoryExists)
                throw new InvalidOperationException(
                    "Такая категория уже существует.");

            bool suggestionExists = await context.CategorySuggestions
                .AnyAsync(c =>
                    c.Name.ToLower() == name.ToLower() &&
                    c.ModerationStatus == ModerationStatus.Pending);

            if (suggestionExists)
                throw new InvalidOperationException(
                    "Такая категория уже отправлена на проверку.");

            context.CategorySuggestions.Add(new CategorySuggestion
            {
                Name = name,
                UserId = userId,
                AuthorName = authorName,
                CreatedAt = DateTime.Now,
                ModerationStatus = ModerationStatus.Pending
            });

            await context.SaveChangesAsync();
        }


        public async Task<List<CategorySuggestion>>
            GetPendingCategorySuggestionsAsync()
        {
            return await context.CategorySuggestions
                .Where(c => c.ModerationStatus == ModerationStatus.Pending)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }


        public async Task ModerateCategorySuggestionAsync(
            int id,
            string moderatorId,
            ModerationStatus status)
        {
            if (status != ModerationStatus.Approved &&
                status != ModerationStatus.Rejected)
            {
                throw new ArgumentException("Недопустимый статус.");
            }

            var suggestion = await context.CategorySuggestions
                .FirstOrDefaultAsync(c => c.Id == id);

            if (suggestion == null)
                throw new InvalidOperationException(
                    "Предложение категории не найдено.");

            if (status == ModerationStatus.Approved)
            {
                bool categoryExists = await context.Categories
                    .AnyAsync(c =>
                        c.Name.ToLower() == suggestion.Name.ToLower());

                if (!categoryExists)
                {
                    context.Categories.Add(new Category
                    {
                        Name = suggestion.Name
                    });
                }
            }

            suggestion.ModerationStatus = status;
            suggestion.ModeratorId = moderatorId;
            suggestion.ModeratedAt = DateTime.Now;

            await context.SaveChangesAsync();
        }


        public async Task CreateCategoryAsync(string name)
        {
            name = name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException(
                    "Введите название категории.");

            bool categoryExists = await context.Categories
                .AnyAsync(c => c.Name.ToLower() == name.ToLower());

            if (categoryExists)
                throw new InvalidOperationException(
                    "Такая категория уже существует.");

            context.Categories.Add(new Category
            {
                Name = name
            });

            await context.SaveChangesAsync();
        }

        public async Task<List<Question>> GetAllQuestionsForModerationAsync()
        {
            return await context.Questions
                .Include(q => q.Category)
                .OrderByDescending(q => q.CreateData)
                .ToListAsync();
        }
    }
}

