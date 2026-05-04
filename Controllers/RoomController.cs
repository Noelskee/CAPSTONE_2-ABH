using HotelEase.Data;
using HotelEase.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelEase.Controllers
{
    [Authorize(Roles = "Admin,FrontDesk")]
    public class RoomController : Controller
    {
        private readonly ApplicationDbContext _context;
        public RoomController(ApplicationDbContext ctx) => _context = ctx;

        public async Task<IActionResult> Index()
            => View(await _context.Rooms.Where(r => r.IsActive).OrderBy(r => r.RoomNumber).ToListAsync());

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Room room)
        {
            if (!ModelState.IsValid) return View(room);
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Room {room.RoomNumber} added.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return NotFound();
            return View(room);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Room room)
        {
            if (!ModelState.IsValid) return View(room);
            _context.Update(room);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Room {room.RoomNumber} updated.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room != null) { room.IsActive = false; await _context.SaveChangesAsync(); }
            TempData["Success"] = "Room deactivated.";
            return RedirectToAction("Index");
        }
    }
}
