using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.Teams.SeasonGameStats
{
    public class TeamPlayerRoot
    {

        [JsonProperty("skaters")]
        public List<Skater> Skaters { get; set; } = [];

        [JsonProperty("goalies")]
        public List<Goalie> Goalies { get; set; } = [];

        /// <summary>
        /// https://api-web.nhle.com/v1/club-stats/{a_TeamAbbrev}/{a_SeasonID}/{a_GameType}
        /// </summary>
        /// <param name="a_TeamAbbrev"></param>
        /// <param name="a_SeasonID"></param>
        /// <param name="a_GameType"></param>
        /// <returns>Retrieves data on a team's players by season and game type</returns>
        public static async Task<TeamPlayerRoot?> GetTeamsDataAsync(string a_TeamAbbrev, int a_SeasonID, int a_GameType)
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync($"https://api-web.nhle.com/v1/club-stats/{a_TeamAbbrev}/{a_SeasonID}/{a_GameType}");

            return JsonConvert.DeserializeObject<TeamPlayerRoot>(json) ?? null;
        }
    }

    public class FirstName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;
    }

    public class Goalie
    {
        [JsonProperty("playerId")]
        public int PlayerId { get; set; }

        [JsonProperty("headshot")]
        public string Headshot { get; set; } = string.Empty;

        [JsonProperty("firstName")]
        public FirstName FirstName { get; set; } = new FirstName();

        [JsonProperty("lastName")]
        public LastName LastName { get; set; } = new LastName();

        [JsonProperty("gamesPlayed")]
        public int GamesPlayed { get; set; }

        [JsonProperty("gamesStarted")]
        public int GamesStarted { get; set; }

        [JsonProperty("wins")]
        public int Wins { get; set; }

        [JsonProperty("losses")]
        public int Losses { get; set; }

        [JsonProperty("overtimeLosses")]
        public int OvertimeLosses { get; set; }

        [JsonProperty("goalsAgainstAverage")]
        public double GoalsAgainstAverage { get; set; }

        [JsonProperty("savePercentage")]
        public double SavePercentage { get; set; }

        [JsonProperty("shotsAgainst")]
        public int ShotsAgainst { get; set; }
    }

    public class LastName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;
    }

    public class Skater
    {
        [JsonProperty("playerId")]
        public int PlayerId { get; set; }

        [JsonProperty("headshot")]
        public string Headshot { get; set; } = string.Empty;

        [JsonProperty("firstName")]
        public FirstName FirstName { get; set; } = new FirstName();

        [JsonProperty("lastName")]
        public LastName LastName { get; set; } = new LastName();

        [JsonProperty("positionCode")]
        public string PositionCode { get; set; } = string.Empty;

        [JsonProperty("gamesPlayed")]
        public int GamesPlayed { get; set; }

        [JsonProperty("goals")]
        public int Goals { get; set; }

        [JsonProperty("assists")]
        public int Assists { get; set; }

        [JsonProperty("plusMinus")]
        public int PlusMinus { get; set; }

        [JsonProperty("penaltyMinutes")]
        public int PenaltyMinutes { get; set; }

        [JsonProperty("shootingPctg")]
        public double ShootingPctg { get; set; }

        [JsonProperty("avgTimeOnIcePerGame")]
        public double AvgTimeOnIcePerGame { get; set; }

    }
}
