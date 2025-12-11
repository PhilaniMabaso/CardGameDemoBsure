
using Microsoft.AspNetCore.Mvc;
using CardGame.Domain;
using CardGame.Application.DTOs;

namespace CardGame.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly IGameRepository _repo;
    public GamesController(IGameRepository repo) => _repo = repo;

    [HttpPost]
    public async Task<ActionResult<GameDto>> Create(CancellationToken ct)
    {
        var game = await _repo.CreateDealtGameAsync(ct);
        return Ok(ToDto(game));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GameDto>> Get(Guid id, CancellationToken ct)
    {
        var game = await _repo.GetGameAsync(id, ct);
        return game is null ? NotFound() : Ok(ToDto(game));
    }

    [HttpGet]
    public async Task<ActionResult<object>> List([FromQuery]int page=1, [FromQuery]int pageSize=20, CancellationToken ct=default)
    {
        var (games,total)=await _repo.GetGamesAsync(page, pageSize, ct);
        return Ok(new { total, page, pageSize, items = games.Select(ToDto).ToList() });
    }

    [HttpPost("{id:guid}/redeal")]
    public async Task<ActionResult<GameDto>> Redeal(Guid id, CancellationToken ct)
    {
        var game = await _repo.RedealAsync(id, ct);
        return game is null ? NotFound() : Ok(ToDto(game));
    }

    private static GameDto ToDto(CardGame.Domain.Game g) => new(
        g.Id, g.CreatedAt,
        g.Players.Select(p => new PlayerDto(
            p.Id, p.Name, p.Seat,
            p.Cards.Select(c => new CardDto(c.Rank.ToString(), c.Suit.ToString(), c.Value, c.DeckId)).ToList(),
            new ScoreDto(p.Score!.HandSum, p.Score!.SuitProduct, p.Score!.IsWinner)
        )).ToList()
    );
}
