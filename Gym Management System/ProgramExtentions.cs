using Gym_Management_System.Context;
using Gym_Management_System.DataSeeding;
using Gym_Management_System.Entities.Enums.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace Gym_Management_System
{
    public static class ProgramExtentions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if(pending.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending migrations...",pending.Count);

                await dbContext.Database.MigrateAsync();
            }

            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbContext, seedPath,logger);

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await IdentityDataSeeding.SeedIdentityAsync(roleManager, userManager,logger);
        }
    }
}
