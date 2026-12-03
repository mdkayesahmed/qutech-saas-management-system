using Microsoft.AspNetCore.Identity;

namespace KayesAhmed_Lab2.Models
{
    // Represents an authenticated QuTech administrator.
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = "Administrator";
    }
}