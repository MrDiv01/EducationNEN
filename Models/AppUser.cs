using Microsoft.AspNetCore.Identity;

namespace StudyAbroad.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
    }
}
