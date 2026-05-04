using System.ComponentModel.DataAnnotations;
using HotelEase.Models;

namespace HotelEase.ViewModels
{
    // ── Auth ──────────────────────────────────────────────────────────────────
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required, StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;
        [DataType(DataType.Password), Compare("Password")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
        [Required]
        public UserRole Role { get; set; }
    }

    // ── Dashboard ─────────────────────────────────────────────────────────────
    public class DashboardViewModel
    {
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int ReservedRooms { get; set; }
        public int ForCleaningRooms { get; set; }
        public int TodayArrivals { get; set; }
        public int TodayDepartures { get; set; }
        public int PendingReservations { get; set; }
        public decimal TodayRevenue { get; set; }
        public List<Reservation> RecentReservations { get; set; } = new();
        public List<Room> RoomStatusList { get; set; } = new();
    }

    // ── Reservation ───────────────────────────────────────────────────────────
    public class ReservationCreateViewModel
    {
        // Guest info
        [Required, StringLength(100), Display(Name = "First Name")]
        public string GuestFirstName { get; set; } = string.Empty;
        [Required, StringLength(100), Display(Name = "Last Name")]
        public string GuestLastName { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string GuestEmail { get; set; } = string.Empty;
        [Required, StringLength(20), Display(Name = "Contact Number")]
        public string GuestContact { get; set; } = string.Empty;
        [StringLength(100)]
        public string? GuestNationality { get; set; }
        [Display(Name = "Senior Citizen")]
        public bool IsSeniorCitizen { get; set; }
        [Display(Name = "Person with Disability (PWD)")]
        public bool IsPwd { get; set; }

        // Reservation info
        [Required, Display(Name = "Room")]
        public int RoomId { get; set; }
        [Required, DataType(DataType.Date), Display(Name = "Check-In Date")]
        public DateTime CheckInDate { get; set; } = DateTime.Today;
        [Required, DataType(DataType.Date), Display(Name = "Check-Out Date")]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(1);
        [Required, Display(Name = "Number of Guests")]
        public int NumberOfGuests { get; set; } = 1;
        public ReservationType ReservationType { get; set; } = ReservationType.WalkIn;
        [StringLength(500), Display(Name = "Special Requests")]
        public string? SpecialRequests { get; set; }

        // Computed (read-only display)
        public decimal RoomRate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal AmountDue { get; set; }
        public int NumberOfNights { get; set; }

        public List<Room> AvailableRooms { get; set; } = new();
    }

    public class ReservationDetailViewModel
    {
        public Reservation Reservation { get; set; } = null!;
        public BillingRecord? LatestBilling { get; set; }
    }

    // ── Billing ───────────────────────────────────────────────────────────────
    public class BillingViewModel
    {
        public int ReservationId { get; set; }
        public Reservation? Reservation { get; set; }
        public decimal RoomCharges { get; set; }
        [Display(Name = "Additional Charges")]
        public decimal AdditionalCharges { get; set; } = 0;
        [StringLength(500), Display(Name = "Additional Charges Note")]
        public string? AdditionalChargesNote { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        [Required, Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }
        public decimal Change { get; set; }
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
        [StringLength(100), Display(Name = "Payment Reference")]
        public string? PaymentReference { get; set; }
    }

    // ── Report ────────────────────────────────────────────────────────────────
    public class ReportFilterViewModel
    {
        [DataType(DataType.Date), Display(Name = "From")]
        public DateTime DateFrom { get; set; } = DateTime.Today;
        [DataType(DataType.Date), Display(Name = "To")]
        public DateTime DateTo { get; set; } = DateTime.Today;
        public string ReportType { get; set; } = "Arrivals";
    }

    public class ReportResultViewModel
    {
        public ReportFilterViewModel Filter { get; set; } = new();
        public List<Reservation> Reservations { get; set; } = new();
        public List<BillingRecord> BillingRecords { get; set; } = new();
        public decimal TotalRevenue { get; set; }
        public int TotalGuests { get; set; }
    }

    // ── Housekeeping ──────────────────────────────────────────────────────────
    public class HousekeepingUpdateViewModel
    {
        public int RoomId { get; set; }
        public RoomStatus NewStatus { get; set; }
        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
