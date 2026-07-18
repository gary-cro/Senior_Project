using Newtonsoft.Json;
using Senior_Project_NHL.APIClasses.Boxscore;

namespace Senior_Project_NHL.APIClasses.League.Schedule
{
    public class ScheduleWeekByDate
    {
        [JsonProperty("gameWeek")]
        public List<GameWeek> GameWeek { get; set; } = [];

        [JsonProperty("regularSeasonStartDate")]
        public string RegularSeasonStartDate { get; set; } = string.Empty;

        [JsonProperty("regularSeasonEndDate")]
        public string RegularSeasonEndDate { get; set; } = string.Empty;

        /// <summary>
        /// https://api-web.nhle.com/v1/schedule/{strDate}
        /// </summary>
        /// <param name="dateOnly"></param>
        /// <returns>Gets an NHL schedule for a date</returns>
        public static async Task<ScheduleWeekByDate?> GetScheduleWeekByDateAsync(DateOnly dateOnly)
        {
            string strDate = dateOnly.ToString("yyyy-MM-dd");
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync($"https://api-web.nhle.com/v1/schedule/{strDate}");

            return JsonConvert.DeserializeObject<ScheduleWeekByDate>(json) ?? null;
        }
    }
    public class AwayTeam
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("commonName")]
        public CommonName CommonName { get; set; } = new CommonName();

        [JsonProperty("placeName")]
        public PlaceName PlaceName { get; set; } = new PlaceName();

        [JsonProperty("logo")]
        public string Logo { get; set; } = string.Empty;

        [JsonProperty("score")]
        public int Score { get; set; }
    }

    public class CommonName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;

    }

    public class Game
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("gameType")]
        public int GameType { get; set; }

        [JsonProperty("gameState")]
        public string GameState { get; set; } = string.Empty;

        [JsonProperty("awayTeam")]
        public AwayTeam AwayTeam { get; set; } = new();

        [JsonProperty("homeTeam")]
        public HomeTeam HomeTeam { get; set; } = new();

        [JsonProperty("periodDescriptor")]
        public PeriodDescriptor PeriodDescriptor { get; set; } = new();

        [JsonProperty("startTimeUTC")]
        public DateTime StartTimeUTC { get; set; }
    }

    public class GameWeek
    {
        [JsonProperty("games")]
        public List<Game> Games { get; set; } = [];
    }

    public class HomeTeam
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("commonName")]
        public CommonName CommonName { get; set; } = new();

        [JsonProperty("placeName")]
        public PlaceName PlaceName { get; set; } = new();

        [JsonProperty("logo")]
        public string Logo { get; set; } = string.Empty;

        [JsonProperty("score")]
        public int Score { get; set; }

    }

    public class PlaceName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;
    }

    

}
