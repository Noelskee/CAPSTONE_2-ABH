using System.ComponentModel.DataAnnotations;

namespace HotelEase.Models
{
    public enum HousekeepingAction
    {
        MarkedForCleaning,
        CleaningStarted,
        CleaningCompleted,
        MarkedAvailable,
        MaintenanceRequired,
        MaintenanceCompleted
    }

    public class HousekeepingLog
    {
        public int Id { get; set; }

        [Required]
        public int RoomId { get; set; }
        public Room? Room { get; set; }

        [Required]
        public HousekeepingAction Action { get; set; }

        public RoomStatus PreviousStatus { get; set; }
        public RoomStatus NewStatus { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateTime LoggedAt { get; set; } = DateTime.Now;

        [StringLength(256)]
        public string? LoggedById { get; set; }
        public string? LoggedByName { get; set; }
    }
}
