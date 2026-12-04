namespace PremPredict.Api.Dtos
{
    public class TeamDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string Tla { get; set; } = string.Empty;
        public string Crest { get; set; } = string.Empty;
    }
}
