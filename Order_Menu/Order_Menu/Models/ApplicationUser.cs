using Microsoft.AspNetCore.Identity;
using Microsoft.Build.Framework;

namespace Order_Menu.Models
{
    public class ApplicationUser: IdentityUser
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Age { get; set; }
    }
}
