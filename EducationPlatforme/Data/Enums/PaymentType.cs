using System.ComponentModel.DataAnnotations;

namespace EducationPlatforme.Data.Enums
{
    public enum PaymentType
    {
        [Display(Name = "Наличные")]
        Cash,
        [Display(Name = "Перед по номеру")]
        Transfer
    }
}
