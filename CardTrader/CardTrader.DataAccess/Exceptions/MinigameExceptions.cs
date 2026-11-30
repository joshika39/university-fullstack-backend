namespace CardTrader.DataAccess.Exceptions;

// Redeem limits

public class MinigameOnCooldownException(DateTime nextRedeemAt)
    : Exception($"Minigame is on cooldown until {nextRedeemAt:O}")
{
    public DateTime NextRedeemAt { get; } = nextRedeemAt;
}
