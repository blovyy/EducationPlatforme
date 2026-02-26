using System.ComponentModel.DataAnnotations;

namespace EducationPlatforme.Data
{
    public class Course
    {
        [Key] public int Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }
    }
}
