using Microsoft.EntityFrameworkCore;
using WorldCupPredictor.API.Models;

namespace WorldCupPredictor.API.Data
{
  public class AppDbContext : DbContext
  {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Team> Teams { get; set; }
    public DbSet<Match> Matches { get; set; }
    public DbSet<TeamStats> TeamStats { get; set; }
    public DbSet<Tournament> Tournaments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      // Team–Match relationer
      modelBuilder.Entity<Match>()
          .HasOne(m => m.HomeTeam)
          .WithMany(t => t.HomeMatches)
          .HasForeignKey(m => m.HomeTeamId)
          .OnDelete(DeleteBehavior.Restrict);

      modelBuilder.Entity<Match>()
          .HasOne(m => m.AwayTeam)
          .WithMany(t => t.AwayMatches)
          .HasForeignKey(m => m.AwayTeamId)
          .OnDelete(DeleteBehavior.Restrict);

      // Team–Stats relation
      modelBuilder.Entity<Team>()
          .HasOne(t => t.Stats)
          .WithOne(s => s.Team)
          .HasForeignKey<TeamStats>(s => s.TeamId);
    }
  }
}
