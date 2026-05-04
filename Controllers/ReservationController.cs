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
    public class ReservationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BillingService _billing;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReservationController(ApplicationDbContext ctx, BillingService billing,
            UserManager<ApplicationUser> um)
        {
            _context = ctx; _billing = billing; _userManager = um;
        }

        // GET: /Reservation
        public async Task<IActionResult> Index(string? status, string? search)
        {
            var query = _context.Reservations
                .Include(r => r.Guest).Include(r => r.Room)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<ReservationStatus>(status, out var s))
                query = query.Where(r => r.Status == s);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(r =>
                    r.ReferenceNumber.Contains(search) ||
                    r.Guest!.FirstName.Contains(search) ||
                    r.Guest.LastName.Contains(search));

            ViewBag.CurrentStatus = status;
            ViewBag.Search = search;
            return View(await query.OrderByDescending(r => r.CreatedAt).ToListAsync());
        }

        // GET: /Reservation/Create
        public async Task<IActionResult> Create()
        {
            var vm = new ReservationCreateViewModel
            {
                CheckInDate  = DateTime.Today,
                CheckOutDate = DateTime.Today.AddDays(1),
                AvailableRooms = await _context.Rooms
                    .Where(r => r.Status == RoomStatus.Available && r.IsActive)
                    .ToListAsync()
            };
            return View(vm);
        }

        // POST: /Reservation/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservationCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableRooms = await _context.Rooms
                    .Where(r => r.Status == RoomStatus.Available && r.IsActive).ToListAsync();
                return View(vm);
            }

            // Create or find guest
            var guest = await _context.Guests.FirstOrDefaultAsync(g => g.Email == vm.GuestEmail);
            if (guest == null)
            {
                guest = new Guest
                {
                    FirstName = vm.GuestFirstName, LastName = vm.GuestLastName,
                    Email = vm.GuestEmail, ContactNumber = vm.GuestContact,
                    Nationality = vm.GuestNationality,
                    IsSeniorCitizen = vm.IsSeniorCitizen, IsPwd = vm.IsPwd
                };
                _context.Guests.Add(guest);
                await _context.SaveChangesAsync();
            }

            var room = await _context.Rooms.FindAsync(vm.RoomId);
            if (room == null) { ModelState.AddModelError("", "Room not found."); return View(vm); }

            int nights = (vm.CheckOutDate - vm.CheckInDate).Days;
            var (total, discount, amountDue) = _billing.ComputeBilling(
                room.RatePerNight, nights, vm.IsSeniorCitizen || guest.IsSeniorCitizen,
                vm.IsPwd || guest.IsPwd);

            var reservation = new Reservation
            {
                ReferenceNumber  = _billing.GenerateReferenceNumber(),
                GuestId          = guest.Id,
                RoomId           = room.Id,
                CheckInDate      = vm.CheckInDate,
                CheckOutDate     = vm.CheckOutDate,
                NumberOfGuests   = vm.NumberOfGuests,
                ReservationType  = vm.ReservationType,
                SpecialRequests  = vm.SpecialRequests,
                Status           = ReservationStatus.Confirmed,
                RoomRate         = room.RatePerNight,
                TotalAmount      = total,
                DiscountAmount   = discount,
                AmountDue        = amountDue,
                CreatedById      = _userManager.GetUserId(User)
            };

            room.Status = RoomStatus.Reserved;
            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Reservation {reservation.ReferenceNumber} created successfully!";
            return RedirectToAction("Details", new { id = reservation.Id });
        }

        // GET: /Reservation/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Guest).Include(r => r.Room)
                .Include(r => r.BillingRecords)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (reservation == null) return NotFound();

            var vm = new ReservationDetailViewModel
            {
                Reservation    = reservation,
                LatestBilling  = reservation.BillingRecords.OrderByDescending(b => b.BilledAt).FirstOrDefault()
            };
            return View(vm);
        }

        // POST: /Reservation/Cancel
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var reservation = await _context.Reservations.Include(r => r.Room).FirstOrDefaultAsync(r => r.Id == id);
            if (reservation == null) return NotFound();

            reservation.Status = ReservationStatus.Cancelled;
            if (reservation.Room != null)
                reservation.Room.Status = RoomStatus.ForCleaning;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Reservation cancelled.";
            return RedirectToAction("Index");
        }

        // GET: /Reservation/Public (for guests – no auth required)
        [AllowAnonymous]
        public async Task<IActionResult> Public()
        {
            var rooms = await _context.Rooms
                .Where(r => r.Status == RoomStatus.Available && r.IsActive).ToListAsync();
            return View(rooms);
        }

        // POST: /Reservation/PublicCreate (guest submits reservation)
        [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> PublicCreate(ReservationCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AvailableRooms = await _context.Rooms
                    .Where(r => r.Status == RoomStatus.Available && r.IsActive).ToListAsync();
                return View("Public", vm.AvailableRooms);
            }

            var guest = await _context.Guests.FirstOrDefaultAsync(g => g.Email == vm.GuestEmail)
                ?? new Guest
                {
                    FirstName = vm.GuestFirstName, LastName = vm.GuestLastName,
                    Email = vm.GuestEmail, ContactNumber = vm.GuestContact,
                    Nationality = vm.GuestNationality,
                    IsSeniorCitizen = vm.IsSeniorCitizen, IsPwd = vm.IsPwd
                };
            if (guest.Id == 0) { _context.Guests.Add(guest); await _context.SaveChangesAsync(); }

            var room = await _context.Rooms.FindAsync(vm.RoomId);
            if (room == null) return RedirectToAction("Public");

            int nights = (vm.CheckOutDate - vm.CheckInDate).Days;
            var (total, discount, amountDue) = _billing.ComputeBilling(
                room.RatePerNight, nights, vm.IsSeniorCitizen, vm.IsPwd);

            var reservation = new Reservation
            {
                ReferenceNumber = _billing.GenerateReferenceNumber(),
                GuestId = guest.Id, RoomId = room.Id,
                CheckInDate = vm.CheckInDate, CheckOutDate = vm.CheckOutDate,
                NumberOfGuests = vm.NumberOfGuests, ReservationType = ReservationType.Online,
                SpecialRequests = vm.SpecialRequests, Status = ReservationStatus.Pending,
                RoomRate = room.RatePerNight, TotalAmount = total,
                DiscountAmount = discount, AmountDue = amountDue
            };

            room.Status = RoomStatus.Reserved;
            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            TempData["RefNumber"] = reservation.ReferenceNumber;
            return RedirectToAction("Confirmation");
        }

        [AllowAnonymous]
        public IActionResult Confirmation() => View();
    }
}
