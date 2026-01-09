using Demo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Demo.Data.Seed
{
    public static class DBSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Apply migrations automatically
            await context.Database.MigrateAsync();

            // 1. Roles
            string[] roles = { "Admin", "Client" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Admin User
            var adminEmail = "admin@demo.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(admin, "Demo@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // 3. Client User
            var clientEmail = "client@demo.com";
            if (await userManager.FindByEmailAsync(clientEmail) == null)
            {
                var client = new IdentityUser
                {
                    UserName = clientEmail,
                    Email = clientEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(client, "Demo@123");
                await userManager.AddToRoleAsync(client, "Client");
            }

            // 4. Sample Business Data
            if (!context.Clients.Any())
            {
                var sampleClient = new Client
                {
                    Name = "Demo Company",
                    Email = "demo@company.com"
                };

                context.Clients.Add(sampleClient);
                await context.SaveChangesAsync();

                context.Projects.Add(new Project
                {
                    Name = "Demo Project",
                    Status = "Active",
                    ClientId = sampleClient.Id,
                    StartDate = DateTime.UtcNow
                });

                await context.SaveChangesAsync();
            }
        }
    }
}
