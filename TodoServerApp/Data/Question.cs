using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    public class Question
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите заголовок")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Введите описание")]
        public string? Description { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public DateTime? CreateData { get; set; }

        public string? AuthorId { get; set; }

        public string? AuthorName { get; set; }

        public List<Answer> Answers { get; set; } = new();

        public List<QuestionVote> Votes { get; set; } = new();

        public ModerationStatus ModerationStatus { get; set; }
            = ModerationStatus.Pending;

        public string? ModeratorId { get; set; }

        public DateTime? ModeratedAt { get; set; }
    }
}
