namespace CardTrader.Shared.Dtos.Minigames;

public record RedeemResponseDto
{
    public required int Reward { get; init; }
    public required DateTime NextRedeemAt { get; init; }
}
