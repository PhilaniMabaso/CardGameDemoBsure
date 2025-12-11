
using Microsoft.EntityFrameworkCore;
using CardGame.Domain;

namespace CardGame.Infrastructure;

public class CardGameDbContext : DbContext
{
    public CardGameDbContext(DbContextOptions<CardGameDbContext> options) : base(options) {}
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<Score> Scores => Set<Score>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Game>().HasKey(g => g.Id);
        b.Entity<Player>().HasKey(p => p.Id);
        b.Entity<Player>().HasOne<Game>().WithMany(g => g.Players).HasForeignKey(p => p.GameId);
        b.Entity<Card>().HasKey(c => c.Id);
        b.Entity<Card>().HasOne<Player>().WithMany(p => p.Cards).HasForeignKey(c => c.PlayerId);
        b.Entity<Score>().HasKey(s => s.PlayerId);
        b.Entity<Player>().HasOne(p => p.Score).WithOne().HasForeignKey<Score>(s => s.PlayerId);
    }
}
