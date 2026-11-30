using CardTrader.DataAccess.Services;
using CardTrader.Shared.Dtos.Minigames;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CardTrader.WebApi.Controllers;

[Authorize]
[Route("api/minigames")]
[ApiController]
public class MinigamesController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly IMinigamesService _minigamesService;

    public MinigamesController(IMapper mapper, IMinigamesService minigamesService)
    {
        _mapper = mapper;
        _minigamesService = minigamesService;
    }

    [HttpPost("{redeemKey:guid}/redeem")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<RedeemResponseDto>> Redeem([FromRoute] Guid redeemKey)
    {
        var redeemResult = await _minigamesService.RedeemAsync(redeemKey);

        return _mapper.Map<RedeemResponseDto>(redeemResult);
    }
}
