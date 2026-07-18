using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.SkaterInfo
{

    public class SkaterInformation
    {
        /// <summary>
        /// https://api-web.nhle.com/v1/player/{a_PlayerID}/landing
        /// </summary>
        /// <param name="a_PlayerID"></param>
        /// <returns>Retrieves data on a skater</returns>
        public static async Task<SkaterInformation?> GetSkaterInformationAsync(int a_PlayerID)
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync($"https://api-web.nhle.com/v1/player/{a_PlayerID}/landing");

            return JsonConvert.DeserializeObject<SkaterInformation>(json) ?? null;
        }

        [JsonProperty("fullTeamName")]
        public FullTeamName FullTeamName { get; set; } = new();

        [JsonProperty("firstName")]
        public FirstName FirstName { get; set; } = new();

        [JsonProperty("lastName")]
        public LastName LastName { get; set; } = new();

        [JsonProperty("sweaterNumber")]
        public int SweaterNumber { get; set; }

        [JsonProperty("position")]
        public string Position { get; set; } = string.Empty;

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

        [JsonProperty("birthCountry")]
        public string BirthCountry { get; set; } = string.Empty;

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
        public Trophy Trophy { get; set; } = new();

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
        [JsonProperty("assists")]
        public int Assists { get; set; }

        [JsonProperty("gameDate")]
        public string GameDate { get; set; } = string.Empty;

        [JsonProperty("gameId")]
        public int GameId { get; set; }

        [JsonProperty("goals")]
        public int Goals { get; set; }

        [JsonProperty("homeRoadFlag")]
        public string HomeRoadFlag { get; set; } = string.Empty;

        [JsonProperty("opponentAbbrev")]
        public string OpponentAbbrev { get; set; } = string.Empty;

        [JsonProperty("pim")]
        public int Pim { get; set; }

        [JsonProperty("plusMinus")]
        public int PlusMinus { get; set; }

        [JsonProperty("points")]
        public int Points { get; set; }

        [JsonProperty("powerPlayGoals")]
        public int PowerPlayGoals { get; set; }

        [JsonProperty("shifts")]
        public int Shifts { get; set; }

        [JsonProperty("shorthandedGoals")]
        public int ShorthandedGoals { get; set; }

        [JsonProperty("shots")]
        public int Shots { get; set; }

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

        [JsonProperty("assists")]
        public int Assists { get; set; }

        [JsonProperty("avgToi")]
        public string AvgToi { get; set; } = string.Empty;

        [JsonProperty("faceoffWinningPctg")]
        public double FaceoffWinningPctg { get; set; }

        [JsonProperty("gamesPlayed")]
        public int GamesPlayed { get; set; }

        [JsonProperty("goals")]
        public int Goals { get; set; }

        [JsonProperty("pim")]
        public int Pim { get; set; }

        [JsonProperty("plusMinus")]
        public int PlusMinus { get; set; }

        [JsonProperty("points")]
        public int Points { get; set; }

        [JsonProperty("powerPlayPoints")]
        public int PowerPlayPoints { get; set; }

        [JsonProperty("shootingPctg")]
        public double ShootingPctg { get; set; }

        [JsonProperty("shorthandedPoints")]
        public int ShorthandedPoints { get; set; }

        [JsonProperty("shots")]
        public int Shots { get; set; }
    }

    

    public class Season
    {

        [JsonProperty("seasonId")]
        public int SeasonId { get; set; }
    }

    public class SeasonTotal
    {
        [JsonProperty("assists")]
        public int Assists { get; set; }

        [JsonProperty("gameTypeId")]
        public int GameTypeId { get; set; }

        [JsonProperty("gamesPlayed")]
        public int GamesPlayed { get; set; }

        [JsonProperty("goals")]
        public int Goals { get; set; }

        [JsonProperty("leagueAbbrev")]
        public string LeagueAbbrev { get; set; } = string.Empty;

        [JsonProperty("pim")]
        public int Pim { get; set; }

        [JsonProperty("points")]
        public int Points { get; set; }

        [JsonProperty("season")]
        public int Season { get; set; }

        [JsonProperty("teamName")]
        public TeamName TeamName { get; set; } = new();

        [JsonProperty("plusMinus")]
        public int? PlusMinus { get; set; }

        [JsonProperty("shots")]
        public int? Shots { get; set; }

        [JsonProperty("avgToi")]
        public string AvgToi { get; set; } = string.Empty;

        [JsonProperty("faceoffWinningPctg")]
        public double? FaceoffWinningPctg { get; set; }

        [JsonProperty("powerPlayPoints")]
        public int? PowerPlayPoints { get; set; }

        [JsonProperty("shootingPctg")]
        public double? ShootingPctg { get; set; }

        [JsonProperty("shorthandedPoints")]
        public int? ShorthandedPoints { get; set; }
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
