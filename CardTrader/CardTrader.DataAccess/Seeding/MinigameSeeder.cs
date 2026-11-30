using CardTrader.DataAccess.Models;

namespace CardTrader.DataAccess.Seeding;

internal static class MinigameSeeder
{
    public static void Seed(CardTraderDbContext context)
    {
        if (context.Minigames.Any())
        {
            return;
        }

        var minigames = new List<Minigame>
        {
            new()
            {
                RedeemKey = Guid.Parse("430be6e5-0fd2-4460-b318-f67959b04138"),
                Name = "Math Problems",
                Reward = 50,
                Cooldown = TimeSpan.FromMinutes(5),
            },
            new()
            {
                RedeemKey = Guid.Parse("2e6b3b4b-7456-4866-8476-6cb263210823"),
                Name = "Clicker",
                Reward = 10,
                Cooldown = TimeSpan.FromMinutes(1),
            },
        };

        context.Minigames.AddRange(minigames);
    }
}
