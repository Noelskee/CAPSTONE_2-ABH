using HotelEase.Data;
using HotelEase.Models;
using HotelEase.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelEase.Controllers
{
    [Authorize(Roles = "Admin,FrontDesk,Housekeeping")]
    public class HousekeepingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HousekeepingController(ApplicationDbContext ctx, UserManager<ApplicationUser> um)
        {
            _context = ctx; _userManager = um;
        }

        public async Task<IActionResult> Index()
        {
            var rooms = await _context.Rooms.Where(r => r.IsActive)
                .OrderBy(r => r.Floor).ThenBy(r => r.RoomNumber).ToListAsync();
            return View(rooms);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(HousekeepingUpdateViewModel vm)
        {
            var room = await _context.Rooms.FindAsync(vm.RoomId);
            if (room == null) return NotFound();

            var prevStatus = room.Status;
            room.Status = vm.NewStatus;

            var action = vm.NewStatus switch
            {
                RoomStatus.ForCleaning => HousekeepingAction.MarkedForCleaning,
                RoomStatus.Available   => HousekeepingAction.CleaningCompleted,
                RoomStatus.Occupied    => HousekeepingAction.CleaningStarted,
                _                      => HousekeepingAction.MarkedForCleaning
            };

            _context.HousekeepingLogs.Add(new HousekeepingLog
            {
                RoomId         = room.Id,
                Action         = action,
                PreviousStatus = prevStatus,
                NewStatus      = vm.NewStatus,
                Notes          = vm.Notes,
                LoggedById     = _userManager.GetUserId(User),
                LoggedByName   = User.Identity?.Name
            });

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Room {room.RoomNumber} status updated to {vm.NewStatus}.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Logs(int? roomId)
        {
            var query = _context.HousekeepingLogs.Include(h => h.Room).AsQueryable();
            if (roomId.HasValue) query = query.Where(h => h.RoomId == roomId.Value);
            var logs = await query.OrderByDescending(h => h.LoggedAt).Take(100).ToListAsync();
            ViewBag.RoomId = roomId;
            return View(logs);
        }
    }
}
