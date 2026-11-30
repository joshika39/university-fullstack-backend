using Microsoft.EntityFrameworkCore;

namespace CardTrader.DataAccess.Models;

[PrimaryKey(nameof(UserId), nameof(MinigameId))]
public class MinigameUser
{
    public string UserId { get; set; } = null!;

    public int MinigameId { get; set; }

    public DateTime LastRedeemAt { get; set; }

    public User User { get; set; } = null!;

    public Minigame Minigame { get; set; } = null!;
}
