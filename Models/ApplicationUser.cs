using Microsoft.AspNetCore.Identity;

namespace PCM.Web.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public double DuprRank { get; set; } = 2.5; // Default rank
        public string? AvatarUrl { get; set; }
    }
}
