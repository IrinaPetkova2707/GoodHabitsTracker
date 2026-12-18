using DataLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataLayer.Seeding
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.MigrateAsync();

            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Health and sport" },
                    new Category { Name = "Productivity" },
                    new Category { Name = "Learning" },
                    new Category { Name = "Mental health" },
                    new Category { Name = "Budgeting and finance" }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            if (!await context.Challenges.AnyAsync())
            {
                var challenges = new List<Challenge>
                {
                    new Challenge
                    {
                        Title = "30 Days of Reading",
                        Description = "Read at least 20 pages every day for 30 consecutive days.",
                        DurationDays = 30
                    },
                    new Challenge
                    {
                        Title = "14 Days Water Challenge",
                        Description = "Drink at least 2 liters of water every single day.",
                        DurationDays = 14
                    },
                    new Challenge
                    {
                        Title = "7 Days Morning Walk",
                        Description = "Start your morning with a 30-minute walk outdoors.",
                        DurationDays = 7
                    }
                };

                await context.Challenges.AddRangeAsync(challenges);
                await context.SaveChangesAsync();
            }

            const string adminRoleName = "Administrator";
            if (!await roleManager.RoleExistsAsync(adminRoleName))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRoleName));
            }

            const string adminEmail = "admin@goodhabits.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, adminRoleName);
                }
            }
        }
    }
}