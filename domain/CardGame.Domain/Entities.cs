
namespace CardGame.Domain;

public enum Suit { Diamonds=1, Hearts=2, Spades=3, Clubs=4 }
public enum Rank { Two=2, Three=3, Four=4, Five=5, Six=6, Seven=7, Eight=8, Nine=9, Ten=10, Jack=11, Queen=12, King=13, Ace=11 }

public sealed class Game { public Guid Id { get; set; } = Guid.NewGuid(); public DateTime CreatedAt { get; set; } = DateTime.UtcNow; public List<Player> Players { get; set; } = new(); }
public sealed class Player { public Guid Id { get; set; } = Guid.NewGuid(); public Guid GameId { get; set; } public string Name { get; set; } = string.Empty; public int Seat { get; set; } public List<Card> Cards { get; set; } = new(); public Score? Score { get; set; } }
public sealed class Card { public Guid Id { get; set; } = Guid.NewGuid(); public Guid PlayerId { get; set; } public Rank Rank { get; set; } public Suit Suit { get; set; } public int Value { get; set; } public int DeckId { get; set; } public bool IsJoker { get; set; } = false; }
public sealed class Score { public Guid PlayerId { get; set; } public int HandSum { get; set; } public long SuitProduct { get; set; } public bool IsWinner { get; set; } }

public interface IGameRepository
{
    Task<Game> CreateDealtGameAsync(CancellationToken ct);
    Task<Game?> GetGameAsync(Guid id, CancellationToken ct);
    Task<(IReadOnlyList<Game> games, int total)> GetGamesAsync(int page, int pageSize, CancellationToken ct);
    Task<Game?> RedealAsync(Guid id, CancellationToken ct);
}
