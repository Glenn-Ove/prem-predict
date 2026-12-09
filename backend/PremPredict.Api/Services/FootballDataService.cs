

namespace PremPredict.Api.Services
{
    public class FootballDataService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public FootballDataService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;

            _httpClient.BaseAddress =
                new Uri(_configuration["FootballData:BaseUrl"]!);

            _httpClient.DefaultRequestHeaders.Add(
                "X-Auth-Token",
                _configuration["FootballData:ApiKey"]);
        }

        public async Task<string> GetMatches()
        {
            var response = await _httpClient.GetAsync("competitions/PL/matches");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }
}
