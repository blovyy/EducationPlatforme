using EducationPlatforme.Data.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EducationPlatforme.Data
{
    public class Order
    {
        [Key] public int Id { get; set; }

        public string? UserId { get; set; }
        [ForeignKey("UserId")] public ApplicationUser? User { get; set; }

        public int? CourseId { get; set; }
        [ForeignKey("CourseId")] public Course? Course { get; set; }

        public DateOnly WishStart { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        public PaymentType PaymentType { get; set; }

        public OrderStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
