using Microsoft.AspNetCore.Identity;
using Bookshelf.Models;

namespace Bookshelf.Data;

public static class DbInitializer
{
    public static async Task SeedAdminUser(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        const string adminEmail = "admin@bookshelf.com";
        const string adminPassword = "Admin@123!";
        const string adminRole = "Administrator";

        if (await roleManager.RoleExistsAsync(adminRole))
        {
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    DateCreated = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, adminRole);
                }
            }
        }
    }
}

