using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.Teams.SeasonSchedule
{
    public class TeamSeasonSchedule
    {

        [JsonProperty("games")]
        public List<Game> Games { get; set; } = [];

        /// <summary>
        /// https://api-web.nhle.com/v1/club-schedule-season/{teamAbbrev}/{seasonID}
        /// </summary>
        /// <param name="a_TeamAbbrev"></param>
        /// <param name="a_SeasonID"></param>
        /// <returns>Retrieves a team's schedule by season</returns>
        public static async Task<TeamSeasonSchedule?> GetTeamsScheduleAsync(string a_TeamAbbrev, int a_SeasonID)
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync($"https://api-web.nhle.com/v1/club-schedule-season/{a_TeamAbbrev}/{a_SeasonID}");

            return JsonConvert.DeserializeObject<TeamSeasonSchedule>(json) ?? null;
        }
    }
    public class AwayTeam
    {

        [JsonProperty("abbrev")]
        public string Abbrev { get; set; } = string.Empty;

        [JsonProperty("score")]
        public int Score { get; set; }
    }

    public class Game
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("gameState")]
        public string GameState { get; set; } = string.Empty;

        [JsonProperty("awayTeam")]
        public AwayTeam AwayTeam { get; set; } = new AwayTeam();

        [JsonProperty("homeTeam")]
        public HomeTeam HomeTeam { get; set; } = new HomeTeam();
    }

    public class HomeTeam
    {

        [JsonProperty("abbrev")]
        public string Abbrev { get; set; } = string.Empty;

        [JsonProperty("score")]
        public int Score { get; set; }
    }
}
