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

        public string Comment { get; set; }
        public int Star { get; set; }
    }
}

