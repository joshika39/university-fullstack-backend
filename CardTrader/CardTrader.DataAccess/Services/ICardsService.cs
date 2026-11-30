using CardTrader.DataAccess.Models;

namespace CardTrader.DataAccess.Services;

public interface ICardsService
{
    Task<IReadOnlyCollection<Card>> GetAllAsync();
    Task<Card> GetByIdAsync(int id);
}
