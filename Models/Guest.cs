using System.ComponentModel.DataAnnotations;

namespace HotelEase.Models
{
    public class Guest
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required, StringLength(200)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(20)]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Nationality { get; set; }

        [StringLength(20)]
        [Display(Name = "ID Type")]
        public string? IdType { get; set; }

        [StringLength(50)]
        [Display(Name = "ID Number")]
        public string? IdNumber { get; set; }

        public bool IsSeniorCitizen { get; set; } = false;
        public bool IsPwd { get; set; } = false;

        [StringLength(500)]
        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string FullName => $"{FirstName} {LastName}";

        // Navigation
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
