using HotelEase.Data;
using HotelEase.Models;
using HotelEase.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelEase.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var rooms = await _context.Rooms.Where(r => r.IsActive).ToListAsync();
            var reservations = await _context.Reservations
                .Include(r => r.Guest).Include(r => r.Room)
                .OrderByDescending(r => r.CreatedAt).Take(10).ToListAsync();

            var todayBilling = await _context.BillingRecords
                .Where(b => b.BilledAt.Date == today).SumAsync(b => (decimal?)b.TotalAmount) ?? 0;

            var vm = new DashboardViewModel
            {
                TotalRooms       = rooms.Count,
                AvailableRooms   = rooms.Count(r => r.Status == RoomStatus.Available),
                OccupiedRooms    = rooms.Count(r => r.Status == RoomStatus.Occupied),
                ReservedRooms    = rooms.Count(r => r.Status == RoomStatus.Reserved),
                ForCleaningRooms = rooms.Count(r => r.Status == RoomStatus.ForCleaning),
                TodayArrivals    = await _context.Reservations.CountAsync(r =>
                    r.CheckInDate == today && r.Status == ReservationStatus.Confirmed),
                TodayDepartures  = await _context.Reservations.CountAsync(r =>
                    r.CheckOutDate == today && r.Status == ReservationStatus.CheckedIn),
                PendingReservations = await _context.Reservations.CountAsync(r =>
                    r.Status == ReservationStatus.Pending),
                TodayRevenue     = todayBilling,
                RecentReservations = reservations,
                RoomStatusList   = rooms
            };
            return View(vm);
        }

        public IActionResult Error() => View();
    }
}
