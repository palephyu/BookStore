using Microsoft.AspNetCore.Identity;

namespace BookStoreSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
