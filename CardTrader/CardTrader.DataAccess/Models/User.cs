using Microsoft.AspNetCore.Identity;

namespace CardTrader.DataAccess.Models;

public class User : IdentityUser
{
    public Guid? RefreshToken { get; set; }

    public int Coins { get; set; }

    public ICollection<MinigameUser> MinigameUsers { get; set; } = [];
}
