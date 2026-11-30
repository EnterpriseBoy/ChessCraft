using System.ComponentModel.DataAnnotations.Schema;

namespace ChessCraft.Models.Entities
{
    [Table("ChessProblem", Schema = "dbo")]
    public class ChessProblem
    {
        public int Id { get; set; }

        public int ChessProblemOverviewId { get; set; }

        public string BoardSetup { get; set; } = string.Empty;

        public string SideToMove { get; set; } = string.Empty;

        public ChessProblemOverview ChessProblemOverview { get; set; } = null!;
    }
}
