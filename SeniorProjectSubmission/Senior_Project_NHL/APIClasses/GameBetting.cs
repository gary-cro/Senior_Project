using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.Odds
{
    public class GameBetting
    {

        [JsonProperty("bettingPartner")]
        public BettingPartner BettingPartner { get; set; } = new();

        [JsonProperty("games")]
        public List<Game> Games { get; set; } = [];

        /// <summary>
        /// https://api-web.nhle.com/v1/partner-game/US/now
        /// </summary>
        /// <returns>Gets current odds for games from API and DraftKings</returns>
        public static async Task<GameBetting?> GetCurrentGameOddsAsync()
        {
            using HttpClient http = new();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync("https://api-web.nhle.com/v1/partner-game/US/now");

            return JsonConvert.DeserializeObject<GameBetting>(json) ?? null;
        }
    }

    public class AwayTeam
    {

        [JsonProperty("odds")]
        public List<Odd> Odds { get; set; } = [];
    }

    public class BettingPartner
    {
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

    }

    public class Game
    {
        [JsonProperty("gameId")]
        public int GameId { get; set; } = 0;

        [JsonProperty("homeTeam")]
        public HomeTeam HomeTeam { get; set; } = new HomeTeam();

        [JsonProperty("awayTeam")]
        public AwayTeam AwayTeam { get; set; } = new AwayTeam();
    }

    public class HomeTeam
    {

        [JsonProperty("odds")]
        public List<Odd> Odds { get; set; } = [];
    }

    public class Odd
    {
        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;

        [JsonProperty("value")]
        public double Value { get; set; } = 0.0;

    }
}
