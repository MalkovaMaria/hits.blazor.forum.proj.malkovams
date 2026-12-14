using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    public class Answer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ответ")]
        [StringLength(3000, ErrorMessage = "Ответ не должен превышать 3000 символов")]
        public string? Text { get; set; }

        public DateTime? CreateData { get; set; }

        public string? AuthorName { get; set; }

        public string? AuthorId { get; set; }

        public int QuestionId { get; set; }

        public Question? Question { get; set; }

        public List<AnswerVote> Votes { get; set; } = new();

        public ModerationStatus ModerationStatus { get; set; }
            = ModerationStatus.Pending;

        public string? ModeratorId { get; set; }

        public DateTime? ModeratedAt { get; set; }
    }
}
