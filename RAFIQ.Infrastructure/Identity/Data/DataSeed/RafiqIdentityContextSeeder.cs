using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RAFIQ.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Identity.Data.DataSeed
{
    public static class RafiqIdentityContextSeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            if(!await roleManager.Roles.AnyAsync())
            {
                var json = await File.ReadAllTextAsync("../RAFIQ.Infrastructure/Identity/Data/DataSeed/Roles.json");
                var roles = JsonSerializer.Deserialize<List<IdentityRole>>(json);

                if(roles is not null && roles.Count > 0)
                    foreach (var role in roles)
                        await roleManager.CreateAsync(role);
            }
        }

        public static async Task SeedUsersAsync(UserManager<AppUser> userManager)
        {
            if (!await userManager.Users.AnyAsync())
            {
                var admin = new AppUser()
                {
                    UserName = "Rafiq",
                    Email = "rafiq@gmail.com",
                    PhoneNumber = "01234567899"
                };

                await userManager.CreateAsync(admin, "Rafiq@123");
                await userManager.AddToRoleAsync(admin, "Admin");

                var instructor = new AppUser()
                {
                    UserName = "Hamada",
                    Email = "Hamada@gmail.com",
                    PhoneNumber = "01234567869"
                };
                await userManager.CreateAsync(instructor, "Hamada@1");
                await userManager.AddToRolesAsync(instructor, new List<string>() { "Instructor", "Student" });
            }
        }
    }
}
