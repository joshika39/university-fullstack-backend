using CardTrader.DataAccess.Models;
using CardTrader.DataAccess.Seeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CardTrader.DataAccess;

public static class DbInitializer
{
    public static void Initialize(CardTraderDbContext context, UserManager<User>? userManager = null)
    {
        // Run migrations
        context.Database.Migrate();

        // Seed users
        if (userManager is not null)
            UserSeeder.SeedAsync(userManager).GetAwaiter().GetResult();

        // Seed sample data
        CardSeeder.Seed(context);
        MinigameSeeder.Seed(context);

        // Save changes to the DB
        context.SaveChanges();
    }
}
