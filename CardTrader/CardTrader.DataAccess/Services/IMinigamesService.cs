namespace CardTrader.DataAccess.Services;

public record RedeemResult(int Reward, DateTime NextRedeemAt);

public interface IMinigamesService
{
    /// <summary>
    /// Credits the reward of the minigame with the given redeem key to the current user,
    /// if its cooldown has passed since the user's last redeem.
    /// </summary>
    Task<RedeemResult> RedeemAsync(Guid redeemKey);
}
