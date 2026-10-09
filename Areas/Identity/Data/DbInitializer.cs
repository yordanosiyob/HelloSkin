using Microsoft.AspNetCore.Identity;
using CustomUserManagement.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace CustomUserManagement.Areas.Identity.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationContext>();
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();

            // Lösenorden hämtas från konfigurationen.
            // De ska INTE ligga direkt i koden eller på GitHub.
            var adminPassword = configuration["SeedUsers:AdminPassword"];
            var customerPassword = configuration["SeedUsers:CustomerPassword"];

            // 1. Skapa roller
            string[] roleNames = { "Admin", "Kund" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Skapa Admin-användare
            await CreateUser(
                userManager,
                "admin@ehandel.se",
                adminPassword,
                "Admin",
                new ApplicationUser
                {
                    FirstName = "Anna",
                    LastName = "Andersson",
                    Address = "Adminvägen 1",
                    City = "Stockholm",
                    ZipCode = "123 45",
                    EmailConfirmed = true
                });

            // 3. Skapa Kund-användare
            await CreateUser(
                userManager,
                "kund@ehandel.se",
                customerPassword,
                "Kund",
                new ApplicationUser
                {
                    FirstName = "Karin",
                    LastName = "Karlsson",
                    Address = "Kundgatan 10",
                    City = "Göteborg",
                    ZipCode = "411 20",
                    EmailConfirmed = true
                });

            // 4. Skapa testordrar
            if (!context.Orders.Any())
            {
                context.Orders.AddRange(
                    new Order
                    {
                        CustomerName = "Anna Andersson",
                        Address = "Adminvägen 1",
                        City = "Stockholm",
                        ZipCode = "123 45",
                        OrderDate = DateTime.Now.AddDays(-3),
                        TotalAmount = 1495.00m,
                        OrderItems = new List<OrderItem>
                        {
                            new OrderItem
                            {
                                ProductName = "iPhone 15",
                                Quantity = 1,
                                Price = 12995.00m
                            },
                            new OrderItem
                            {
                                ProductName = "AirPods",
                                Quantity = 1,
                                Price = 2495.00m
                            }
                        }
                    },
                    new Order
                    {
                        CustomerName = "Karin Karlsson",
                        Address = "Kundgatan 10",
                        City = "Göteborg",
                        ZipCode = "411 20",
                        OrderDate = DateTime.Now.AddDays(-1),
                        TotalAmount = 7990.00m,
                        OrderItems = new List<OrderItem>
                        {
                            new OrderItem
                            {
                                ProductName = "Samsung TV 55\"",
                                Quantity = 1,
                                Price = 7990.00m
                            }
                        }
                    }
                );

                await context.SaveChangesAsync();
            }
        }

        private static async Task CreateUser(
            UserManager<ApplicationUser> userManager,
            string email,
            string? password,
            string role,
            ApplicationUser userData)
        {
            var user = await userManager.FindByEmailAsync(email);

            // Om användaren redan finns behöver vi inte lösenordet igen.
            if (user != null)
            {
                return;
            }

            // På en ny databas måste lösenordet finnas i konfigurationen.
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    $"Lösenord för användaren {email} saknas i konfigurationen.");
            }

            userData.UserName = email;
            userData.Email = email;

            var result = await userManager.CreateAsync(userData, password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(userData, role);
            }
            else
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(e => e.Description));

                throw new Exception(
                    $"Kunde inte skapa användare {email}: {errors}");
            }
        }
    }
}