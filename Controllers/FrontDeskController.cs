using HotelEase.Data;
using HotelEase.Models;
using HotelEase.Services;
using HotelEase.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelEase.Controllers
{
    [Authorize(Roles = "Admin,FrontDesk")]
    public class FrontDeskController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BillingService _billing;
        private readonly UserManager<ApplicationUser> _userManager;

        public FrontDeskController(ApplicationDbContext ctx, BillingService billing,
            UserManager<ApplicationUser> um)
        {
            _context = ctx; _billing = billing; _userManager = um;
        }

        // Today's arrivals
        public async Task<IActionResult> Arrivals()
        {
            var today = DateTime.Today;
            var arrivals = await _context.Reservations
                .Include(r => r.Guest).Include(r => r.Room)
                .Where(r => r.CheckInDate == today &&
                    (r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Pending))
                .ToListAsync();
            return View(arrivals);
        }

        // Today's departures
        public async Task<IActionResult> Departures()
        {
            var today = DateTime.Today;
            var departures = await _context.Reservations
                .Include(r => r.Guest).Include(r => r.Room)
                .Where(r => r.CheckOutDate == today && r.Status == ReservationStatus.CheckedIn)
                .ToListAsync();
            return View(departures);
        }

        // POST: Check-In
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Room).FirstOrDefaultAsync(r => r.Id == id);
            if (reservation == null) return NotFound();

            reservation.Status = ReservationStatus.CheckedIn;
            reservation.ActualCheckIn = DateTime.Now;
            if (reservation.Room != null)
                reservation.Room.Status = RoomStatus.Occupied;

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Guest checked in to Room {reservation.Room?.RoomNumber}.";
            return RedirectToAction("Arrivals");
        }

        // GET: Billing page before check-out
        public async Task<IActionResult> CheckOut(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Guest).Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (reservation == null) return NotFound();

            var vm = new BillingViewModel
            {
                ReservationId = reservation.Id,
                Reservation   = reservation,
                RoomCharges   = reservation.AmountDue,
                Discount      = reservation.DiscountAmount,
                TotalAmount   = reservation.AmountDue
            };
            return View(vm);
        }

        // POST: Process check-out + payment
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOut(BillingViewModel vm)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Room).Include(r => r.Guest)
                .FirstOrDefaultAsync(r => r.Id == vm.ReservationId);
            if (reservation == null) return NotFound();

            decimal total = vm.RoomCharges + vm.AdditionalCharges - vm.Discount;
            decimal change = vm.AmountPaid - total;

            var billing = new BillingRecord
            {
                ReservationId        = reservation.Id,
                RoomCharges          = vm.RoomCharges,
                AdditionalCharges    = vm.AdditionalCharges,
                AdditionalChargesNote = vm.AdditionalChargesNote,
                Discount             = vm.Discount,
                TotalAmount          = total,
                AmountPaid           = vm.AmountPaid,
                Change               = change,
                PaymentMethod        = vm.PaymentMethod,
                PaymentReference     = vm.PaymentReference,
                BilledById           = _userManager.GetUserId(User)
            };

            reservation.Status = ReservationStatus.CheckedOut;
            reservation.ActualCheckOut = DateTime.Now;
            reservation.IsPaid = true;
            if (reservation.Room != null)
                reservation.Room.Status = RoomStatus.ForCleaning;

            _context.BillingRecords.Add(billing);
            await _context.SaveChangesAsync();

            // Log housekeeping
            _context.HousekeepingLogs.Add(new HousekeepingLog
            {
                RoomId         = reservation.RoomId,
                Action         = HousekeepingAction.MarkedForCleaning,
                PreviousStatus = RoomStatus.Occupied,
                NewStatus      = RoomStatus.ForCleaning,
                Notes          = $"Auto-logged after check-out of {reservation.Guest?.FullName}",
                LoggedById     = _userManager.GetUserId(User),
                LoggedByName   = User.Identity?.Name
            });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Check-out and payment processed successfully.";
            return RedirectToAction("Receipt", new { billingId = billing.Id });
        }

        // Receipt
        public async Task<IActionResult> Receipt(int billingId)
        {
            var billing = await _context.BillingRecords
                .Include(b => b.Reservation).ThenInclude(r => r!.Guest)
                .Include(b => b.Reservation).ThenInclude(r => r!.Room)
                .FirstOrDefaultAsync(b => b.Id == billingId);
            if (billing == null) return NotFound();
            return View(billing);
        }
    }
}
