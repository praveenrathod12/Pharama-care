using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using PharmacyManagement.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace PharmacyManagement.Seeder
{
    public static class DbSeeder
    {
        public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Create Admin role if it doesn't exist
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            
            // Create Doctor role if it doesn't exist
            if (!await roleManager.RoleExistsAsync("Doctor"))
            {
                await roleManager.CreateAsync(new IdentityRole("Doctor"));
            }

            var adminEmail = "praveen@gmail.com";
            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

            if (existingAdmin == null)
            {
                var admin = new User
                {
                    UserName = "Praveen",
                    Email = adminEmail,
                    Role = "Admin",
                    IsActive = true,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, "Praveen@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                    Console.WriteLine("Admin user seeded successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to seed admin user: " + string.Join(", ", result.Errors));
                }
            }
            
            // Seed test special orders
            await SeedSpecialOrdersAsync(serviceProvider);
        }
        
        private static async Task SeedSpecialOrdersAsync(IServiceProvider serviceProvider)
        {
            try
            {
                Console.WriteLine("Starting special orders seeding...");
                var context = serviceProvider.GetRequiredService<PharmacyManagement.Data.ApplicationDbContext>();
                
                var existingCount = context.SpecialOrders.Count();
                Console.WriteLine($"Existing special orders count: {existingCount}");
                
                if (existingCount == 0)
                {
                    Console.WriteLine("No existing special orders found, creating seed data...");
                    var specialOrders = new[]
                    {
                        new PharmacyManagement.Models.SpecialOrder
                        {
                            DrugName = "Rare Disease Medication A",
                            Manufacturer = "Specialty Pharma Inc",
                            Reason = "Patient with rare genetic disorder requires this specific medication",
                            Quantity = 3,
                            Status = "Pending",
                            DoctorId = 1,
                            DateRequested = DateTime.UtcNow.AddDays(-2)
                        },
                        new PharmacyManagement.Models.SpecialOrder
                        {
                            DrugName = "Experimental Cancer Drug B",
                            Manufacturer = "Research Labs Ltd",
                            Reason = "Clinical trial patient needs access to experimental treatment",
                            Quantity = 1,
                            Status = "Approved",
                            DoctorId = 2,
                            DateRequested = DateTime.UtcNow.AddDays(-5),
                            DateResolved = DateTime.UtcNow.AddDays(-1),
                            AdminNotes = "Approved for compassionate use"
                        },
                        new PharmacyManagement.Models.SpecialOrder
                        {
                            DrugName = "Orphan Drug C",
                            Manufacturer = "Orphan Therapeutics",
                            Reason = "Only available treatment for patient's condition",
                            Quantity = 2,
                            Status = "Ordered",
                            DoctorId = 1,
                            DateRequested = DateTime.UtcNow.AddDays(-7),
                            DateResolved = DateTime.UtcNow.AddDays(-3),
                            AdminNotes = "Order placed with supplier, expected delivery in 5-7 days"
                        }
                    };
                    
                    context.SpecialOrders.AddRange(specialOrders);
                    await context.SaveChangesAsync();
                    Console.WriteLine($"Successfully seeded {specialOrders.Length} special orders.");
                }
                else
                {
                    Console.WriteLine($"Special orders already exist ({existingCount} found), skipping seeding.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding special orders: {ex.Message}");
            }
        }
    }
}