using CardTrader.DataAccess.Models;
using CardTrader.DataAccess.Services;
using CardTrader.Shared.Dtos.Auth;
using CardTrader.Shared.Dtos.Cards;
using CardTrader.Shared.Dtos.Minigames;
using CardTrader.Shared.Dtos.Users;
using Mapster;

namespace CardTrader.WebApi.Infrastructure;

public class MappingRegister : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // Mapping rules
        config.NewConfig<Card, CardResponseDto>()
            .Map(dest => dest.ImageUrl, src => $"/images/cards/{src.ImageUrl}");

        config.NewConfig<User, UserResponseDto>();

        config.NewConfig<UserRequestDto, User>()
            .IgnoreNonMapped(true)
            .Map(dest => dest.UserName, src => src.UserName)
            .Map(dest => dest.Email, src => src.Email);

        config.NewConfig<LoginResult, LoginResponseDto>();

        config.NewConfig<RedeemResult, RedeemResponseDto>();
    }
}
