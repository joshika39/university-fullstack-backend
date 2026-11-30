using CardTrader.DataAccess.Services;
using CardTrader.Shared.Dtos.Cards;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;

namespace CardTrader.WebApi.Controllers;

[Route("api/cards")]
[ApiController]
public class CardsController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly ICardsService _cardsService;

    public CardsController(IMapper mapper, ICardsService cardsService)
    {
        _mapper = mapper;
        _cardsService = cardsService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CardResponseDto>>> GetCards()
    {
        var cards = await _cardsService.GetAllAsync();
        var cardResponseDtos = _mapper.Map<List<CardResponseDto>>(cards);

        return cardResponseDtos;
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CardResponseDto>> GetCardById([FromRoute] int id)
    {
        var card = await _cardsService.GetByIdAsync(id);
        var cardResponseDto = _mapper.Map<CardResponseDto>(card);

        return cardResponseDto;
    }
}
