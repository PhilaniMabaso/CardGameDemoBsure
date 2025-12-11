
namespace CardGame.Application.DTOs;

public record CardDto(string Rank, string Suit, int Value, int DeckId);
public record ScoreDto(int HandSum, long SuitProduct, bool IsWinner);
public record PlayerDto(Guid Id, string Name, int Seat, List<CardDto> Cards, ScoreDto Score);
public record GameDto(Guid Id, DateTime CreatedAt, List<PlayerDto> Players);
