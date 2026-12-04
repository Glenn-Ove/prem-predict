namespace PremPredict.Api.Dtos
{
    public class TableEntryDto
    {
        public int Position { get; set; }

        public TeamDto Team { get; set; } = null!;

        public int PlayedGames { get; set; }

        public string? Form { get; set; }

        public int Won { get; set; }

        public int Draw { get; set; }

        public int Lost { get; set; }

        public int Points { get; set; }

        public int GoalsFor { get; set; }

        public int GoalsAgainst { get; set; }

        public int GoalDifference { get; set; }
    }
}
