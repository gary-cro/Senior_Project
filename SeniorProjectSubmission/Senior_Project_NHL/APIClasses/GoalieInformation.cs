using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.GoalieInfo
{

    public class GoalieInformation
    {
        /// <summary>
        /// https://api-web.nhle.com/v1/player/{a_PlayerID}/landing
        /// </summary>
        /// <param name="a_PlayerID"></param>
        /// <returns>Retrieves Goalie Data</returns>
        public static async Task<GoalieInformation?> GetGoalieInformationAsync(int a_PlayerID)
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync($"https://api-web.nhle.com/v1/player/{a_PlayerID}/landing");

            return JsonConvert.DeserializeObject<GoalieInformation>(json) ?? null;
        }

        [JsonProperty("fullTeamName")]
        public FullTeamName FullTeamName { get; set; } = new FullTeamName();

        [JsonProperty("firstName")]
        public FirstName FirstName { get; set; } = new();

        [JsonProperty("lastName")]
        public LastName LastName { get; set; } = new();

        [JsonProperty("sweaterNumber")]
        public int SweaterNumber { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; } = string.Empty;

        [JsonProperty("headshot")]
        public string Headshot { get; set; } = string.Empty;

        [JsonProperty("heroImage")]
        public string HeroImage { get; set; } = string.Empty;

        [JsonProperty("heightInInches")]
        public int HeightInInches { get; set; }

        [JsonProperty("weightInPounds")]
        public int WeightInPounds { get; set; }

        [JsonProperty("weightInKilograms")]
        public int WeightInKilograms { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; } = string.Empty;

        [JsonProperty("birthCity")]
        public BirthCity BirthCity { get; set; } = new();

        [JsonProperty("birthStateProvince")]
        public BirthStateProvince BirthStateProvince { get; set; } = new();

        [JsonProperty("birthCountry")]
        public string BirthCountry { get; set; } = string.Empty;

        [JsonProperty("shootsCatches")]
        public string ShootsCatches { get; set; } = string.Empty;

        [JsonProperty("draftDetails")]
        public DraftDetails DraftDetails { get; set; } = new();

        [JsonProperty("careerTotals")]
        public CareerTotals CareerTotals { get; set; } = new();

        [JsonProperty("last5Games")]
        public List<Last5Game> Last5Games { get; set; } = [];

        [JsonProperty("seasonTotals")]
        public List<SeasonTotal> SeasonTotals { get; set; } = [];

        [JsonProperty("awards")]
        public List<Award> Awards { get; set; } = [];

        
    }
    public class Award
    {
        [JsonProperty("trophy")]
        public Trophy Trophy { get; set; } = new Trophy();

        [JsonProperty("seasons")]
        public List<Season> Seasons { get; set; } = [];
    }

    public class BirthCity
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;
    }

    public class BirthStateProvince
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;

    }

    public class CareerTotals
    {
        [JsonProperty("regularSeason")]
        public RegularSeason RegularSeason { get; set; } = new();
    }

    public class DraftDetails
    {
        [JsonProperty("year")]
        public int Year { get; set; }

        [JsonProperty("teamAbbrev")]
        public string TeamAbbrev { get; set; } = string.Empty;

        [JsonProperty("round")]
        public int Round { get; set; }

        [JsonProperty("overallPick")]
        public int OverallPick { get; set; }
    }

    public class FirstName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;

    }

    public class FullTeamName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;

    }

    public class Last5Game
    {
        [JsonProperty("decision")]
        public string Decision { get; set; } = string.Empty;

        [JsonProperty("gameDate")]
        public string GameDate { get; set; } = string.Empty;

        [JsonProperty("gameId")]
        public int GameId { get; set; }

        [JsonProperty("goalsAgainst")]
        public int GoalsAgainst { get; set; }

        [JsonProperty("homeRoadFlag")]
        public string HomeRoadFlag { get; set; } = string.Empty;

        [JsonProperty("opponentAbbrev")]
        public string OpponentAbbrev { get; set; } = string.Empty;

        [JsonProperty("savePctg")]
        public double SavePctg { get; set; }

        [JsonProperty("shotsAgainst")]
        public int ShotsAgainst { get; set; }

        [JsonProperty("toi")]
        public string Toi { get; set; } = string.Empty;
    }

    public class LastName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;
    }

    public class RegularSeason
    {

        [JsonProperty("gamesPlayed")]
        public int GamesPlayed { get; set; }

        [JsonProperty("gamesStarted")]
        public int GamesStarted { get; set; }

        [JsonProperty("goalsAgainst")]
        public int GoalsAgainst { get; set; }

        [JsonProperty("goalsAgainstAvg")]
        public double GoalsAgainstAvg { get; set; }

        [JsonProperty("losses")]
        public int Losses { get; set; }

        [JsonProperty("otLosses")]
        public int OtLosses { get; set; }

        [JsonProperty("savePctg")]
        public double SavePctg { get; set; }

        [JsonProperty("shotsAgainst")]
        public int ShotsAgainst { get; set; }

        [JsonProperty("shutouts")]
        public int Shutouts { get; set; }

        [JsonProperty("timeOnIce")]
        public string TimeOnIce { get; set; } = string.Empty;

        [JsonProperty("wins")]
        public int Wins { get; set; }
    }

    

    public class Season
    {

        [JsonProperty("seasonId")]
        public int SeasonId { get; set; }

    }

    public class SeasonTotal
    {
        [JsonProperty("gameTypeId")]
        public int GameTypeId { get; set; }

        [JsonProperty("gamesPlayed")]
        public int GamesPlayed { get; set; }

        [JsonProperty("goalsAgainst")]
        public int GoalsAgainst { get; set; }

        [JsonProperty("goalsAgainstAvg")]
        public double GoalsAgainstAvg { get; set; }

        [JsonProperty("leagueAbbrev")]
        public string LeagueAbbrev { get; set; } = string.Empty;

        [JsonProperty("losses")]
        public int Losses { get; set; }

        [JsonProperty("season")]
        public int Season { get; set; }

        [JsonProperty("shutouts")]
        public int Shutouts { get; set; }

        [JsonProperty("teamName")]
        public TeamName TeamName { get; set; } = new();

        [JsonProperty("timeOnIce")]
        public string TimeOnIce { get; set; } = string.Empty;

        [JsonProperty("wins")]
        public int Wins { get; set; }

        [JsonProperty("savePctg")]
        public double? SavePctg { get; set; }

        [JsonProperty("shotsAgainst")]
        public int? ShotsAgainst { get; set; }

        [JsonProperty("gamesStarted")]
        public int? GamesStarted { get; set; }

        [JsonProperty("otLosses")]
        public int? OtLosses { get; set; }
    }

    public class TeamName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;
    }

    public class Trophy
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;
    }

}
