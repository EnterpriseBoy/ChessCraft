using System.ComponentModel.DataAnnotations.Schema;

namespace ChessCraft.Models.Entities
{
    [Table("ChessProblemOverview")]
    public class ChessProblemOverview
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Hint { get; set; }

        public string? History { get; set; }

        public string? Level { get; set; }

        public string ProblemType { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}