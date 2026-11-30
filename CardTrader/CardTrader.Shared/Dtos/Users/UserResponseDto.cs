namespace CardTrader.Shared.Dtos.Users;

public record UserResponseDto
{
    public required string Id { get; init; }
    public required string UserName { get; init; }
    public required string Email { get; init; }
    public required int Coins { get; init; }
}
