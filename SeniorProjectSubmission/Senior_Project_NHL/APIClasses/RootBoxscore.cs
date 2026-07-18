using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.Boxscore
{
    public class RootBoxscore
    {

        [JsonProperty("startTimeUTC")]
        public DateTime StartTimeUTC { get; set; } = new();

        [JsonProperty("gameState")]
        public string GameState { get; set; } = string.Empty;

        [JsonProperty("awayTeam")]
        public AwayTeam AwayTeam { get; set; } = new();

        [JsonProperty("homeTeam")]
        public HomeTeam HomeTeam { get; set; } = new();

        [JsonProperty("periodDescriptor")]
        public PeriodDescriptor PeriodDescriptor { get; set; } = new();

        [JsonProperty("clock")]
        public Clock Clock { get; set; } = new();

        [JsonProperty("playerByGameStats")]
        public PlayerByGameStats PlayerByGameStats { get; set; } = new();

        [JsonProperty("gameOutcome")]
        public GameOutcome GameOutcome { get; set; } = new();

        /// <summary>
        /// https://api-web.nhle.com/v1/gamecenter/{a_GameID}/boxscore
        /// </summary>
        /// <param name="a_GameID"></param>
        /// <returns>Returns boxscore for a given gameID</returns>
        public static async Task<RootBoxscore?> GetGameBoxscoreAsync(int a_GameID)
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync($"https://api-web.nhle.com/v1/gamecenter/{a_GameID}/boxscore");

            return JsonConvert.DeserializeObject<RootBoxscore>(json);
        }

    }
    public class AwayTeam
    {

        [JsonProperty("abbrev")]
        public string Abbrev { get; set; } = string.Empty;

        [JsonProperty("score")]
        public int Score { get; set; }

        [JsonProperty("sog")]
        public int Sog { get; set; }

        [JsonProperty("logo")]
        public string Logo { get; set; } = string.Empty;

        [JsonProperty("forwards")]
        public List<Forward> Forwards { get; set; } = new();

        [JsonProperty("defense")]
        public List<Defense> Defense { get; set; } = new();

        [JsonProperty("goalies")]
        public List<Goalie> Goalies { get; set; } = new();
    }

    public class Clock
    {
        [JsonProperty("timeRemaining")]
        public string TimeRemaining { get; set; } = string.Empty;

        [JsonProperty("secondsRemaining")]
        public int SecondsRemaining { get; set; }

        [JsonProperty("running")]
        public bool Running { get; set; }

        [JsonProperty("inIntermission")]
        public bool InIntermission { get; set; }
    }

    public class Defense
    {
        [JsonProperty("playerId")]
        public int PlayerId { get; set; }

        [JsonProperty("sweaterNumber")]
        public int SweaterNumber { get; set; }

        [JsonProperty("name")]
        public Name Name { get; set; } = new();

        [JsonProperty("position")]
        public string Position { get; set; } = string.Empty;

        [JsonProperty("goals")]
        public int Goals { get; set; }

        [JsonProperty("assists")]
        public int Assists { get; set; }

        [JsonProperty("points")]
        public int Points { get; set; }

        [JsonProperty("plusMinus")]
        public int PlusMinus { get; set; }

        [JsonProperty("pim")]
        public int Pim { get; set; }

        [JsonProperty("hits")]
        public int Hits { get; set; }

        [JsonProperty("powerPlayGoals")]
        public int PowerPlayGoals { get; set; }

        [JsonProperty("sog")]
        public int Sog { get; set; }

        [JsonProperty("faceoffWinningPctg")]
        public double FaceoffWinningPctg { get; set; }

        [JsonProperty("toi")]
        public string Toi { get; set; } = string.Empty;

        [JsonProperty("blockedShots")]
        public int BlockedShots { get; set; }

        [JsonProperty("shifts")]
        public int Shifts { get; set; }

        [JsonProperty("giveaways")]
        public int Giveaways { get; set; }

        [JsonProperty("takeaways")]
        public int Takeaways { get; set; }
    }

    public class Forward
    {
        [JsonProperty("playerId")]
        public int PlayerId { get; set; }

        [JsonProperty("sweaterNumber")]
        public int SweaterNumber { get; set; }

        [JsonProperty("name")]
        public Name Name { get; set; } = new();

        [JsonProperty("position")]
        public string Position { get; set; } = string.Empty;

        [JsonProperty("goals")]
        public int Goals { get; set; }

        [JsonProperty("assists")]
        public int Assists { get; set; }

        [JsonProperty("points")]
        public int Points { get; set; }

        [JsonProperty("plusMinus")]
        public int PlusMinus { get; set; }

        [JsonProperty("pim")]
        public int Pim { get; set; }

        [JsonProperty("hits")]
        public int Hits { get; set; }

        [JsonProperty("powerPlayGoals")]
        public int PowerPlayGoals { get; set; }

        [JsonProperty("sog")]
        public int Sog { get; set; }

        [JsonProperty("faceoffWinningPctg")]
        public double FaceoffWinningPctg { get; set; }

        [JsonProperty("toi")]
        public string Toi { get; set; } = string.Empty;

        [JsonProperty("blockedShots")]
        public int BlockedShots { get; set; }

        [JsonProperty("shifts")]
        public int Shifts { get; set; }

        [JsonProperty("giveaways")]
        public int Giveaways { get; set; }

        [JsonProperty("takeaways")]
        public int Takeaways { get; set; }
    }

    public class GameOutcome
    {
        [JsonProperty("lastPeriodType")]
        public string LastPeriodType { get; set; } = string.Empty;
    }

    public class Goalie
    {
        [JsonProperty("playerId")]
        public int PlayerId { get; set; }

        [JsonProperty("sweaterNumber")]
        public int SweaterNumber { get; set; }

        [JsonProperty("name")]
        public Name Name { get; set; } = new();

        [JsonProperty("position")]
        public string Position { get; set; } = string.Empty;

        [JsonProperty("evenStrengthShotsAgainst")]
        public string EvenStrengthShotsAgainst { get; set; } = string.Empty;

        [JsonProperty("powerPlayShotsAgainst")]
        public string PowerPlayShotsAgainst { get; set; } = string.Empty;

        [JsonProperty("shorthandedShotsAgainst")]
        public string ShorthandedShotsAgainst { get; set; } = string.Empty;

        [JsonProperty("saveShotsAgainst")]
        public string SaveShotsAgainst { get; set; } = string.Empty;

        [JsonProperty("evenStrengthGoalsAgainst")]
        public int EvenStrengthGoalsAgainst { get; set; }

        [JsonProperty("powerPlayGoalsAgainst")]
        public int PowerPlayGoalsAgainst { get; set; }

        [JsonProperty("shorthandedGoalsAgainst")]
        public int ShorthandedGoalsAgainst { get; set; }

        [JsonProperty("pim")]
        public int Pim { get; set; }

        [JsonProperty("goalsAgainst")]
        public int GoalsAgainst { get; set; }

        [JsonProperty("toi")]
        public string Toi { get; set; } = string.Empty;

        [JsonProperty("starter")]
        public bool Starter { get; set; }

        [JsonProperty("shotsAgainst")]
        public int ShotsAgainst { get; set; }

        [JsonProperty("saves")]
        public int Saves { get; set; }

        [JsonProperty("savePctg")]
        public double? SavePctg { get; set; }

        [JsonProperty("decision")]
        public string Decision { get; set; } = string.Empty;
    }

    public class HomeTeam
    {

        [JsonProperty("abbrev")]
        public string Abbrev { get; set; } = string.Empty;

        [JsonProperty("score")]
        public int Score { get; set; }

        [JsonProperty("sog")]
        public int Sog { get; set; }

        [JsonProperty("logo")]
        public string Logo { get; set; } = string.Empty;

        [JsonProperty("forwards")]
        public List<Forward> Forwards { get; set; } = new();

        [JsonProperty("defense")]
        public List<Defense> Defense { get; set; } = new();

        [JsonProperty("goalies")]
        public List<Goalie> Goalies { get; set; } = new();
    }

    public class Name
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;
    }

    public class PeriodDescriptor
    {
        [JsonProperty("number")]
        public int Number { get; set; }

        [JsonProperty("periodType")]
        public string PeriodType { get; set; } = string.Empty;

        [JsonProperty("maxRegulationPeriods")]
        public int MaxRegulationPeriods { get; set; }
    }

    public class PlayerByGameStats
    {
        [JsonProperty("awayTeam")]
        public AwayTeam AwayTeam { get; set; } = new();

        [JsonProperty("homeTeam")]
        public HomeTeam HomeTeam { get; set; } = new();
    }
}
