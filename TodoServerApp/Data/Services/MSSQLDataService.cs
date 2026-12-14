
using Microsoft.EntityFrameworkCore;
using TodoServerApp.Data.Interfaces;

namespace TodoServerApp.Data.Services
{
    public class MSSQLDataService(ApplicationDbContext context) : IDataService
    {
        public async Task<Question> GetQuestionAsync(int id)
        {
            return await context.Questions
                .Include(x => x.Answers)
                .FirstAsync(x => x.Id == id);
        }

        public async Task DeleteAsync(int id)
        {
            var question = await context.Questions
                .FirstAsync(x => x.Id == id);

            context.Questions.Remove(question);

            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Question>> GetAllAsync()
        {
            return await context.Questions
                .Include(x => x.Answers)
                .OrderByDescending(x => x.CreateData)
                .ToArrayAsync();
        }

        public async Task SaveAsync(Question question)
        {
            if (question.Id == 0)
            {
                question.CreateData = DateTime.Now;
                await context.Questions.AddAsync(question);
            }
            else
            {
                context.Questions.Update(question);
            }

            await context.SaveChangesAsync();
        }

        public async Task SaveAnswerAsync(Answer answer)
        {
            answer.CreateData = DateTime.Now;

            await context.Answers.AddAsync(answer);

            await context.SaveChangesAsync();
        }
    }
}

