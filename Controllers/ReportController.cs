using HotelEase.Data;
using HotelEase.Models;
using HotelEase.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelEase.Controllers
{
    [Authorize(Roles = "Admin,FrontDesk")]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ReportController(ApplicationDbContext ctx) => _context = ctx;

        public IActionResult Index() => View(new ReportFilterViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Generate(ReportFilterViewModel filter)
        {
            var from = filter.DateFrom.Date;
            var to   = filter.DateTo.Date.AddDays(1).AddSeconds(-1);

            var vm = new ReportResultViewModel { Filter = filter };

            switch (filter.ReportType)
            {
                case "Arrivals":
                    vm.Reservations = await _context.Reservations
                        .Include(r => r.Guest).Include(r => r.Room)
                        .Where(r => r.CheckInDate >= from && r.CheckInDate <= to)
                        .OrderBy(r => r.CheckInDate).ToListAsync();
                    break;

                case "Departures":
                    vm.Reservations = await _context.Reservations
                        .Include(r => r.Guest).Include(r => r.Room)
                        .Where(r => r.CheckOutDate >= from && r.CheckOutDate <= to)
                        .OrderBy(r => r.CheckOutDate).ToListAsync();
                    break;

                case "Transactions":
                    vm.BillingRecords = await _context.BillingRecords
                        .Include(b => b.Reservation).ThenInclude(r => r!.Guest)
                        .Include(b => b.Reservation).ThenInclude(r => r!.Room)
                        .Where(b => b.BilledAt >= from && b.BilledAt <= to)
                        .OrderByDescending(b => b.BilledAt).ToListAsync();
                    vm.TotalRevenue = vm.BillingRecords.Sum(b => b.TotalAmount);
                    break;

                case "Occupancy":
                    vm.Reservations = await _context.Reservations
                        .Include(r => r.Guest).Include(r => r.Room)
                        .Where(r => r.Status == ReservationStatus.CheckedIn ||
                                    r.Status == ReservationStatus.CheckedOut)
                        .ToListAsync();
                    break;
            }

            vm.TotalGuests = vm.Reservations.Sum(r => r.NumberOfGuests);
            return View("Result", vm);
        }
    }
}
