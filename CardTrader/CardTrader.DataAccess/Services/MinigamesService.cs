using CardTrader.DataAccess.Exceptions;
using CardTrader.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace CardTrader.DataAccess.Services;

internal class MinigamesService : IMinigamesService
{
    private readonly CardTraderDbContext _context;
    private readonly IUsersService _usersService;

    public MinigamesService(CardTraderDbContext context, IUsersService usersService)
    {
        _context = context;
        _usersService = usersService;
    }

    public async Task<RedeemResult> RedeemAsync(Guid redeemKey)
    {
        // Find current user
        var userId = _usersService.GetCurrentUserId()
            ?? throw new AccessDeniedException();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new EntityNotFoundException($"User with id {userId} not found");

        // Find minigame (by redeem key)
        var minigame = await _context.Minigames.FirstOrDefaultAsync(m => m.RedeemKey == redeemKey)
            ?? throw new EntityNotFoundException("Minigame not found");

        // Check cooldown since the last redeem
        var now = DateTime.UtcNow;
        var minigameUser = await _context.MinigameUsers
            .FirstOrDefaultAsync(mu => mu.UserId == userId && mu.MinigameId == minigame.Id);

        if (minigameUser is null)
        {
            minigameUser = new MinigameUser { UserId = userId, MinigameId = minigame.Id };
            _context.MinigameUsers.Add(minigameUser);
        }
        else
        {
            var nextRedeemAt = minigameUser.LastRedeemAt + minigame.Cooldown;
            if (now < nextRedeemAt)
                throw new MinigameOnCooldownException(nextRedeemAt);
        }

        // Credit reward
        minigameUser.LastRedeemAt = now;
        user.Coins += minigame.Reward;

        await _context.SaveChangesAsync();

        return new RedeemResult(minigame.Reward, now + minigame.Cooldown);
    }
}
