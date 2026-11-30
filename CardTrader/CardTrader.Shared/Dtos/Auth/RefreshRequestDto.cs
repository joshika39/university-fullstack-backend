namespace CardTrader.Shared.Dtos.Auth;

public record RefreshRequestDto
{
    public required string RefreshToken { get; init; }
}
