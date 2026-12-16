namespace TodoServerApp.Data.Interfaces
{
    public interface IDataService
    {
        Task<IEnumerable<Question>> GetAllAsync();

        Task<Question?> GetQuestionAsync(int id);

        Task<Question?> GetQuestionForEditAsync(int id, string userId);

        Task SaveAsync(Question question, string userId);

        Task DeleteAsync(int id, string userId, bool isModerator = false);

        Task SaveAnswerAsync(Answer answer, string userId);

        Task<List<Category>> GetCategoriesAsync();

        Task VoteQuestionAsync(int questionId, string userId, int value);

        Task VoteAnswerAsync(int answerId, string userId, int value);

        Task<List<Question>> GetPendingQuestionsAsync();

        Task<List<Answer>> GetPendingAnswersAsync();

        Task ModerateQuestionAsync(
            int id, string moderatorId, ModerationStatus status);

        Task ModerateAnswerAsync(
            int id, string moderatorId, ModerationStatus status);

        Task<List<Question>> GetMyQuestionsAsync(string userId);

        Task SuggestCategoryAsync(
        string name,
        string userId,
        string? authorName);

        Task<List<CategorySuggestion>> GetPendingCategorySuggestionsAsync();

        Task ModerateCategorySuggestionAsync(
            int id,
            string moderatorId,
            ModerationStatus status);

        Task CreateCategoryAsync(string name);

        Task<List<Question>> GetAllQuestionsForModerationAsync();
    }
}
