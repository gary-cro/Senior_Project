using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.Standings
{

    public class CurrentStandings
    {

        [JsonProperty("standings")]
        public List<Standing> Standings { get; set; } = [];

        /// <summary>
        /// https://api-web.nhle.com/v1/standings/now
        /// </summary>
        /// <returns>Returns the current NHL standings</returns>
        public static async Task<CurrentStandings?> GetCurrentStandingsAsync()
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync("https://api-web.nhle.com/v1/standings/now");

            return JsonConvert.DeserializeObject<CurrentStandings>(json) ?? null;
        }
    }

    public class Standing
    {

        [JsonProperty("conferenceName")]
        public string ConferenceName { get; set; } = string.Empty;

        [JsonProperty("divisionName")]
        public string DivisionName { get; set;} = string.Empty;

        [JsonProperty("conferenceSequence")]
        public int ConferenceSequence { get; set; } = 0;

        [JsonProperty("divisionSequence")]
        public int DivisionSequence { get; set; } = 0;

        [JsonProperty("goalAgainst")]
        public int GoalAgainst { get; set; } = 0;

        [JsonProperty("goalFor")]
        public int GoalFor { get; set; } = 0;

        [JsonProperty("homeLosses")]
        public int HomeLosses { get; set; } = 0;

        [JsonProperty("homeOtLosses")]
        public int HomeOtLosses { get; set; } = 0;

        [JsonProperty("homeWins")]
        public int HomeWins { get; set; } = 0;

        [JsonProperty("l10Wins")]
        public int L10Wins { get; set; } = 0;

        [JsonProperty("leagueSequence")]
        public int LeagueSequence { get; set; } = 0;

        [JsonProperty("losses")]
        public int Losses { get; set; } = 0;

        [JsonProperty("otLosses")]
        public int OtLosses { get; set; } = 0;

        [JsonProperty("pointPctg")]
        public double PointPctg { get; set; } = 0.0;

        [JsonProperty("points")]
        public int Points { get; set; } = 0;

        [JsonProperty("roadLosses")]
        public int RoadLosses { get; set; } = 0;

        [JsonProperty("roadOtLosses")]
        public int RoadOtLosses { get; set; } = 0;

        [JsonProperty("roadWins")]
        public int RoadWins { get; set; } = 0;

        [JsonProperty("teamName")]
        public TeamName TeamName { get; set; } = new TeamName();

        [JsonProperty("teamAbbrev")]
        public TeamAbbrev TeamAbbrev { get; set; } = new TeamAbbrev();

        [JsonProperty("teamLogo")]
        public string TeamLogo { get; set; } = string.Empty;

        [JsonProperty("wildcardSequence")]
        public int WildcardSequence { get; set; } = 0;

        [JsonProperty("wins")]
        public int Wins { get; set; } = 0;
    }

    public class TeamAbbrev
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;
    }

    public class TeamName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;
    }
}
