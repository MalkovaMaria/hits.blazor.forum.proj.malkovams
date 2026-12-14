namespace TodoServerApp.Data.Interfaces
{
    public interface IDataService
    {
        Task<IEnumerable<Question>> GetAllAsync();

        Task SaveAsync(Question question);

        Task<Question> GetQuestionAsync(int id);

        Task DeleteAsync(int id);

        Task SaveAnswerAsync(Answer answer);
    }
}