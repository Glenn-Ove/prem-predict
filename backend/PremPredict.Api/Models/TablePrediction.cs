using PremPredict.Api.Dtos;

namespace PremPredict.Api.Models
{
    public class TablePrediction
    {
        public int Id { get; set; }

        public int Position { get; set; }

        public int TeamId { get; set; }

        public Team Team { get; set; } = null!;

        public int UserId { get; set; }

        public User User { get; set; } = null!;
    }
}
