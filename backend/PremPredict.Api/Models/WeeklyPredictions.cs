namespace PremPredict.Api.Models
{
    public class WeeklyPrediction
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int WeekNumber { get; set; }

        public string Predictions { get; set; } = string.Empty;
    }
}
