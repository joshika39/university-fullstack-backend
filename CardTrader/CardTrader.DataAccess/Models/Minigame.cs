using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CardTrader.DataAccess.Models;

[Index(nameof(RedeemKey), IsUnique = true)]
public class Minigame
{
    [Key]
    public int Id { get; set; }

    public Guid RedeemKey { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public int Reward { get; set; }

    public TimeSpan Cooldown { get; set; }

    public ICollection<MinigameUser> MinigameUsers { get; set; } = [];
}
