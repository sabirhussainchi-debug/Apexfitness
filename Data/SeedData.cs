using ApexFitness.Models;
using Microsoft.AspNetCore.Identity;

namespace ApexFitness.Data
{
    // Call SeedData.InitializeAsync(app.Services) once from Program.cs on startup.
    public static class SeedData
    {
        private const string SuperAdminEmail = "superadmin@apexfitness.com";
        private const string SuperAdminPassword = "SuperAdmin@12345"; // CHANGE after first login

        private const string DemoGymOwnerEmail = "owner@demogym.com";
        private const string DemoGymOwnerPassword = "Owner@12345";

        public static async Task InitializeAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var db = services.GetRequiredService<Data.ApplicationDbContext>();

            // ----- Roles -----
            string[] roles = { "SuperAdmin", "GymOwner", "Manager", "Receptionist", "Trainer", "Member" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // ----- Super Admin (platform owner, not tied to any gym) -----
            if (await userManager.FindByEmailAsync(SuperAdminEmail) == null)
            {
                var superAdmin = new ApplicationUser
                {
                    UserName = SuperAdminEmail,
                    Email = SuperAdminEmail,
                    FullName = "Platform Super Admin",
                    EmailConfirmed = true,
                    GymId = null
                };

                var result = await userManager.CreateAsync(superAdmin, SuperAdminPassword);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
            }

            // ----- One demo gym + its owner, so the app isn't empty on first run -----
            if (!db.Gyms.Any())
            {
                var demoGym = new Gym
                {
                    Name = "Demo Gym",
                    OwnerName = "Demo Owner",
                    Email = DemoGymOwnerEmail,
                    City = "Karachi",
                    Country = "Pakistan",
                    Plan = SubscriptionPlan.Monthly,
                    StartDate = DateTime.UtcNow,
                    ExpiryDate = DateTime.UtcNow.AddMonths(1),
                    MaxMembers = 200,
                    Status = GymStatus.Active
                };
                db.Gyms.Add(demoGym);
                await db.SaveChangesAsync(); // need demoGym.Id before assigning it to the owner user

                if (await userManager.FindByEmailAsync(DemoGymOwnerEmail) == null)
                {
                    var gymOwner = new ApplicationUser
                    {
                        UserName = DemoGymOwnerEmail,
                        Email = DemoGymOwnerEmail,
                        FullName = "Demo Owner",
                        EmailConfirmed = true,
                        GymId = demoGym.Id
                    };

                    var result = await userManager.CreateAsync(gymOwner, DemoGymOwnerPassword);
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(gymOwner, "GymOwner");
                }
            }
        }
    }
}
