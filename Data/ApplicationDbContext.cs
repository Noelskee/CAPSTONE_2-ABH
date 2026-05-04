using HotelEase.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelEase.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<BillingRecord> BillingRecords { get; set; }
        public DbSet<HousekeepingLog> HousekeepingLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Room>(e =>
            {
                e.HasIndex(r => r.RoomNumber).IsUnique();
                e.Property(r => r.RatePerNight).HasColumnType("decimal(10,2)");
            });

            builder.Entity<Reservation>(e =>
            {
                e.HasIndex(r => r.ReferenceNumber).IsUnique();
                e.HasOne(r => r.Guest).WithMany(g => g.Reservations)
                    .HasForeignKey(r => r.GuestId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(r => r.Room).WithMany(rm => rm.Reservations)
                    .HasForeignKey(r => r.RoomId).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<BillingRecord>(e =>
            {
                e.HasOne(b => b.Reservation).WithMany(r => r.BillingRecords)
                    .HasForeignKey(b => b.ReservationId).OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<HousekeepingLog>(e =>
            {
                e.HasOne(h => h.Room).WithMany(r => r.HousekeepingLogs)
                    .HasForeignKey(h => h.RoomId).OnDelete(DeleteBehavior.Cascade);
            });

            // Seed Rooms
            builder.Entity<Room>().HasData(
                new Room { Id = 1, RoomNumber = "101", RoomType = RoomType.Standard, Status = RoomStatus.Available, RatePerNight = 800, Floor = "1", Capacity = 2, Description = "Standard room with one double bed" },
                new Room { Id = 2, RoomNumber = "102", RoomType = RoomType.Standard, Status = RoomStatus.Available, RatePerNight = 800, Floor = "1", Capacity = 2, Description = "Standard room with one double bed" },
                new Room { Id = 3, RoomNumber = "103", RoomType = RoomType.Standard, Status = RoomStatus.Available, RatePerNight = 800, Floor = "1", Capacity = 2, Description = "Standard room with twin beds" },
                new Room { Id = 4, RoomNumber = "201", RoomType = RoomType.Deluxe, Status = RoomStatus.Available, RatePerNight = 1200, Floor = "2", Capacity = 2, Description = "Deluxe room with queen bed" },
                new Room { Id = 5, RoomNumber = "202", RoomType = RoomType.Deluxe, Status = RoomStatus.Available, RatePerNight = 1200, Floor = "2", Capacity = 2, Description = "Deluxe room with king bed" },
                new Room { Id = 6, RoomNumber = "203", RoomType = RoomType.SuperDeluxe, Status = RoomStatus.Available, RatePerNight = 1800, Floor = "2", Capacity = 4, Description = "Family room with two double beds" },
                new Room { Id = 7, RoomNumber = "301", RoomType = RoomType.SuperDuper, Status = RoomStatus.Available, RatePerNight = 2500, Floor = "3", Capacity = 3, Description = "Suite with living area and king bed" },
                new Room { Id = 8, RoomNumber = "302", RoomType = RoomType.Single, Status = RoomStatus.Available, RatePerNight = 300, Floor = "3", Capacity = 3, Description = "Suite with living area and king bed" },
                new Room { Id = 9, RoomNumber = "303", RoomType = RoomType.Double, Status = RoomStatus.Available, RatePerNight = 500, Floor = "3", Capacity = 3, Description = "Suite with living area and king bed" }
            );
        }
    }
}
