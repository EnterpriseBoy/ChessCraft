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
    }
}