using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using ChainStoreSalesManagement.Models;

namespace ChainStoreSalesManagement.Data
{
    public static class SeedUser
    {
        public static async Task SeedDefaultUserAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userManager.FindByEmailAsync("hieu@gmail.com");
            if (user == null)
            {
                var newUser = new ApplicationUser
                {
                    UserName = "hieu@gmail.com",
                    Email = "hieu@gmail.com",
                    EmailConfirmed = true,
                    FullName = "Nguyen Van Hieu"
                };
                var result = await userManager.CreateAsync(newUser, "TrungHieu@2000");
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"Seed user error: {error.Code} - {error.Description}");
                    }
                }
                else
                {
                    Console.WriteLine("Seed user thành công!");
                }
            }
        }
    }
}
