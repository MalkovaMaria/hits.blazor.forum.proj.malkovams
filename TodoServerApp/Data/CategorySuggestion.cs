using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    public class CategorySuggestion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название категории")]
        [StringLength(60, ErrorMessage = "Название не должно превышать 60 символов")]
        public string Name { get; set; } = "";

        public string? UserId { get; set; }

        public string? AuthorName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ModerationStatus ModerationStatus { get; set; }
            = ModerationStatus.Pending;

        public string? ModeratorId { get; set; }

        public DateTime? ModeratedAt { get; set; }
    }
}