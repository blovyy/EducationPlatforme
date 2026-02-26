using Microsoft.AspNetCore.Identity;

namespace EducationPlatforme.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        
            public string? Family { get; set; }
            public string? Name { get; set; }
            public string? Patronymic { get; set; }
            public string? FullName { get; set; }
    }
    }


