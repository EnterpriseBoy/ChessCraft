using ChessCraft.Models.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChessCraft.Models
{
    [Table("ChessSolution", Schema = "dbo")]
    public class ChessSolution
    {
        public int Id { get; set; }

        public int ChessProblemId { get; set; }

        public int MoveNumber { get; set; }

        public int MoveOrder { get; set; }

        public string Side { get; set; } = string.Empty;

        public string Move { get; set; } = string.Empty;

        public string FromSquare { get; set; } = string.Empty;

        public string ToSquare { get; set; } = string.Empty;

        public string? Comment { get; set; }

        public ChessProblem ChessProblem { get; set; } = null!;
    }
}
