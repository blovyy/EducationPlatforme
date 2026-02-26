
using System.ComponentModel.DataAnnotations;
namespace EducationPlatforme.Data.Enums

{
    public enum OrderStatus
    {
        [Display(Name = "Новое")]
        New,
        [Display(Name = "Начата обучение")]
        EduationStart,
        [Display(Name = "Обучение завершено")]
        EducationFinish
    }
}

