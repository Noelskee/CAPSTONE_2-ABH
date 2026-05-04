using HotelEase.Models;
using Microsoft.AspNetCore.Identity;

namespace HotelEase.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Seed roles
            string[] roles = { "Admin", "FrontDesk", "Housekeeping" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Seed Admin user
            const string adminEmail = "admin@hotelease.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    Role = UserRole.Admin,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Seed FrontDesk user
            const string fdEmail = "frontdesk@hotelease.com";
            if (await userManager.FindByEmailAsync(fdEmail) == null)
            {
                var fd = new ApplicationUser
                {
                    UserName = fdEmail,
                    Email = fdEmail,
                    FullName = "Front Desk Staff",
                    Role = UserRole.FrontDesk,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(fd, "FrontDesk@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(fd, "FrontDesk");
            }

            // Seed Housekeeping user
            const string hkEmail = "housekeeping@hotelease.com";
            if (await userManager.FindByEmailAsync(hkEmail) == null)
            {
                var hk = new ApplicationUser
                {
                    UserName = hkEmail,
                    Email = hkEmail,
                    FullName = "Housekeeping Staff",
                    Role = UserRole.Housekeeping,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(hk, "Housekeeping@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(hk, "Housekeeping");
            }
        }
    }
}
