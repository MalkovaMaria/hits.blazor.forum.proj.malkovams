using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    public class Question
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите заголовок")]
        [StringLength(150, ErrorMessage = "Заголовок не должен превышать 150 символов")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Введите описание")]
        [StringLength(5000, ErrorMessage = "Описание не должно превышать 5000 символов")]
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
