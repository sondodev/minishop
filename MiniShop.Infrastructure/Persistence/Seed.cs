using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniShop.Domain.Entities;
using MiniShop.Infrastructure.Identity;

namespace MiniShop.Infrastructure.Persistence
{
    public static class Seed
    {
        public static async Task SeedDataAsync(
            AppDbContext db,
            UserManager<AppUser> users,
            RoleManager<IdentityRole> roles
            )
        {
            await db.Database.MigrateAsync();

            // Seed roles
            var myRoles = new List<string> { "Admin", "User" };
            foreach (var role in myRoles)
            {
                if (!await roles.RoleExistsAsync(role))
                {
                    await roles.CreateAsync(new IdentityRole(role));
                }
            }

            // Seed users
            async Task<AppUser> SeedUserByEmail(string email, string pass, string role)
            {
                var user = await users.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new AppUser { UserName = email, Email = email, EmailConfirmed = true };
                    await users.CreateAsync(user, pass);
                    await users.AddToRoleAsync(user, role);
                }
                return user;
            }
            await SeedUserByEmail("admin@demo.com", "Admin123!", "Admin");
            await SeedUserByEmail("user@demo.com", "User123!", "User");

            // Seed products
            if (!db.Products.Any())
            {
                db.Products.AddRange(
                    new Product { Name = "T-Shirt", Price = 199000, Stock = 20 },
                    new Product { Name = "Jeans", Price = 499000, Stock = 15 },
                    new Product { Name = "Hoodie", Price = 599000, Stock = 10 }
                );
                await db.SaveChangesAsync();
            }
        }
    }
}
