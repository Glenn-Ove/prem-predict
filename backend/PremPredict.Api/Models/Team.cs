namespace PremPredict.Api.Models
{
    public class Team
    {
        public int Id { get; set; }

        public int FootballDataId { get; set; }

        public required string Name { get; set; }

        public required string ShortName { get; set; }

        public required string Tla { get; set; }

        public required string CrestUrl { get; set; }

        public int CurrentPosition { get; set; }

        public int Points { get; set; }
    }
}
