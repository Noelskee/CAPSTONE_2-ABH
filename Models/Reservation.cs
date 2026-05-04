using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelEase.Models
{
    public enum ReservationStatus
    {
        Pending,
        Confirmed,
        CheckedIn,
        CheckedOut,
        Cancelled,
        NoShow
    }

    public enum ReservationType { WalkIn, Online, Phone }

    public class Reservation
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Reference Number")]
        public string ReferenceNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Guest")]
        public int GuestId { get; set; }
        public Guest? Guest { get; set; }

        [Required]
        [Display(Name = "Room")]
        public int RoomId { get; set; }
        public Room? Room { get; set; }

        [Required]
        [Display(Name = "Check-In Date")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required]
        [Display(Name = "Check-Out Date")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        public DateTime? ActualCheckIn { get; set; }
        public DateTime? ActualCheckOut { get; set; }

        [Required]
        [Display(Name = "Number of Guests")]
        public int NumberOfGuests { get; set; } = 1;

        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public ReservationType ReservationType { get; set; } = ReservationType.WalkIn;

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Room Rate")]
        public decimal RoomRate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Amount Due")]
        public decimal AmountDue { get; set; }

        [StringLength(500)]
        [Display(Name = "Special Requests")]
        public string? SpecialRequests { get; set; }

        [StringLength(100)]
        [Display(Name = "Payment Reference")]
        public string? PaymentReference { get; set; }

        public bool IsPaid { get; set; } = false;

        [StringLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? CreatedById { get; set; }

        public int NumberOfNights => (CheckOutDate - CheckInDate).Days;

        // Navigation
        public ICollection<BillingRecord> BillingRecords { get; set; } = new List<BillingRecord>();
    }
}
