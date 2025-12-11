
using CardGame.Domain;



namespace CardGame.Infrastructure;

public class GameDealer
{
    private readonly Random _rng = new();

    public Game DealAndScoreNewGame()
    {
        var game = new Game();
        for(int seat=1; seat<=6; seat++) game.Players.Add(new Player{ GameId=game.Id, Name=$"Player {seat}", Seat=seat });
        var deck = BuildDoubleDeck();
        foreach (var p in game.Players)
        {
            p.Cards.AddRange(Deal5(deck));
            p.Score = ComputeScore(p);
        }
        MarkWinners(game.Players);
        return game;
    }

    public void RedealAndRescore(Game game)
    {
        var deck = BuildDoubleDeck();
        foreach (var p in game.Players)
        {
            p.Cards.Clear();
            p.Cards.AddRange(Deal5(deck));
            p.Score = ComputeScore(p);
        }
        MarkWinners(game.Players);
    }

    private List<Card> BuildDoubleDeck()
    {
        var cards = new List<Card>(104);
        for(int deckId=1; deckId<=2; deckId++)
        {
            foreach (Suit s in Enum.GetValues(typeof(Suit)))
            foreach (Rank r in Enum.GetValues(typeof(Rank)))
            {
                cards.Add(new Card{ Rank=r, Suit=s, Value=(int)r, DeckId=deckId });
            }
        }
        return cards;
    }

    private IEnumerable<Card> Deal5(List<Card> deck)
    {
        var hand = new List<Card>(5);
        for(int i=0;i<5;i++)
        {
            var idx = _rng.Next(deck.Count);
            hand.Add(deck[idx]);
            deck.RemoveAt(idx);
        }
        return hand;
    }

    private Score ComputeScore(Player p)
    {
        var sum = p.Cards.Sum(c=>c.Value);
        long suitProd = 1;
        foreach(var c in p.Cards) suitProd *= (int)c.Suit;
        return new Score{ PlayerId=p.Id, HandSum=sum, SuitProduct=suitProd, IsWinner=false };
    }

    private void MarkWinners(List<Player> players)
    {
        var max = players.Max(p=>p.Score!.HandSum);
        var tied = players.Where(p=>p.Score!.HandSum==max).ToList();
        if (tied.Count==1) { tied[0].Score!.IsWinner = true; return; }
        var suitMax = tied.Max(p=>p.Score!.SuitProduct);
        var tieWinners = tied.Where(p=>p.Score!.SuitProduct==suitMax).ToList();
        foreach (var w in tieWinners) w.Score!.IsWinner = true;
    }
}
