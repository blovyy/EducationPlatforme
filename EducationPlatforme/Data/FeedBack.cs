using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EducationPlatforme.Data
{
    public class FeedBack
    {
        [Key] public int Id { get; set; }
        public string? UserId { get; set; }
        [ForeignKey("UserId")] public ApplicationUser? User { get; set; }

        public int? CourseId { get; set; }
        [ForeignKey("CourseId")] public Course? Course { get; set; }

        [Required(ErrorMessage = "Комментарий обязателен")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Комментарий должен быть от 10 до 1000 символов")]
        public string? Comment { get; set; }

        [Required(ErrorMessage = "Поставьте оценку")]
        [Range(1, 5, ErrorMessage = "Оценка должна быть от 1 до 5")]
        public int Star { get; set; }
    }
}

