using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelEase.Models
{
    public enum PaymentMethod { Cash, Card, BankTransfer, GCash, Maya }

    public class BillingRecord
    {
        public int Id { get; set; }

        [Required]
        public int ReservationId { get; set; }
        public Reservation? Reservation { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Room Charges")]
        public decimal RoomCharges { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Additional Charges")]
        public decimal AdditionalCharges { get; set; } = 0;

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Discount (Senior/PWD)")]
        public decimal Discount { get; set; } = 0;

        [Required, Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Change { get; set; } = 0;

        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

        [StringLength(100)]
        [Display(Name = "Payment Reference")]
        public string? PaymentReference { get; set; }

        [StringLength(500)]
        [Display(Name = "Additional Charges Note")]
        public string? AdditionalChargesNote { get; set; }

        public DateTime BilledAt { get; set; } = DateTime.Now;
        public string? BilledById { get; set; }
    }
}
