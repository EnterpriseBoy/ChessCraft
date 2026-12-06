using ChessCraft.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChessCraft.Models
{
    public class ChessCraftContext : DbContext
    {
        public ChessCraftContext(DbContextOptions<ChessCraftContext> options)
            : base(options)
        {
        }

        public DbSet<ChessProblemOverview> ChessProblemOverviews { get; set; }
        public DbSet<ChessProblem> ChessProblems { get; set; }
        public DbSet<ChessSolution> ChessSolutions { get; set; }
        public DbSet<LichessPuzzle> LichessPuzzles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LichessPuzzle>(entity =>
            {
                entity.ToTable("LichessPuzzle");

                entity.HasKey(e => e.PuzzleId);

                entity.Property(e => e.PuzzleId)
                    .HasMaxLength(10)
                    .IsRequired();

                entity.Property(e => e.FEN)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Moves)
                    .IsRequired();

                entity.Property(e => e.Themes)
                    .HasMaxLength(1000);

                entity.Property(e => e.GameUrl)
                    .HasMaxLength(500);

                entity.Property(e => e.OpeningTags)
                    .HasMaxLength(1000);

                entity.Property(e => e.DailyDate)
                    .HasMaxLength(50);
            });
        }
    }
}