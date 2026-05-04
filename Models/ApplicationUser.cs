using Microsoft.AspNetCore.Identity;

namespace HotelEase.Models
{
    public enum UserRole { Admin, FrontDesk, Housekeeping }

    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
