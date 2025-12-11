
using Microsoft.EntityFrameworkCore;
using CardGame.Domain;

namespace CardGame.Infrastructure;

public class GameRepository : IGameRepository
{
    private readonly CardGameDbContext _db;
    private readonly GameDealer _dealer;
    public GameRepository(CardGameDbContext db, GameDealer dealer) { _db=db; _dealer=dealer; }

    public async Task<Game> CreateDealtGameAsync(CancellationToken ct)
    {
        var game = _dealer.DealAndScoreNewGame();
        await _db.Games.AddAsync(game, ct);
        await _db.SaveChangesAsync(ct);
        return game;
    }

    public Task<Game?> GetGameAsync(Guid id, CancellationToken ct) =>
        _db.Games.AsNoTracking().Include(g=>g.Players).ThenInclude(p=>p.Cards)
                 .Include(g=>g.Players).ThenInclude(p=>p.Score)
                 .FirstOrDefaultAsync(g=>g.Id==id, ct);

    public async Task<(IReadOnlyList<Game> games, int total)> GetGamesAsync(int page, int size, CancellationToken ct)
    {
        var q = _db.Games.AsNoTracking().OrderByDescending(g=>g.CreatedAt);
        var total = await q.CountAsync(ct);
        var list = await q.Skip((page-1)*size).Take(size).ToListAsync(ct);
        return (list, total);
    }

    public async Task<Game?> RedealAsync(Guid id, CancellationToken ct)
    {
        var game = await _db.Games.Include(g=>g.Players).ThenInclude(p=>p.Cards)
                                  .Include(g=>g.Players).ThenInclude(p=>p.Score)
                                  .FirstOrDefaultAsync(g=>g.Id==id, ct);
        if (game is null) return null;
        _dealer.RedealAndRescore(game);
        await _db.SaveChangesAsync(ct);
        return game;
    }
}
