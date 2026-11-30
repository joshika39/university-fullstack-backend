using CardTrader.DataAccess.Exceptions;
using CardTrader.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace CardTrader.DataAccess.Services;

internal class CardsService : ICardsService
{
    private readonly CardTraderDbContext _context;

    public CardsService(CardTraderDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Card>> GetAllAsync()
    {
        return await _context.Cards.ToListAsync();
    }

    public async Task<Card> GetByIdAsync(int id)
    {
        var card = await _context.Cards.FirstOrDefaultAsync(c => c.Id == id);
        if (card is null)
            throw new EntityNotFoundException($"Card with id {id} not found");

        return card;
    }
}
