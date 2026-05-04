using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelEase.Models
{
    public enum RoomStatus { Available, Reserved, Occupied, ForCleaning }
    public enum RoomType { Single, Double, Standard, Deluxe, SuperDeluxe, SuperDuper }

    public class Room
    {
        public int Id { get; set; }

        [Required, StringLength(10)]
        [Display(Name = "Room Number")]
        public string RoomNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Room Type")]
        public RoomType RoomType { get; set; }

        [Required]
        public RoomStatus Status { get; set; } = RoomStatus.Available;

        [Required, Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Rate Per Night")]
        public decimal RatePerNight { get; set; }

        [StringLength(10)]
        public string? Floor { get; set; }

        public int Capacity { get; set; } = 2;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<HousekeepingLog> HousekeepingLogs { get; set; } = new List<HousekeepingLog>();
    }
}
