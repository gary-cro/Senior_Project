using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.GamePxP
{
    public class GamePxP
    {

        [JsonProperty("awayTeam")]
        public AwayTeam AwayTeam { get; set; } = new();

        [JsonProperty("homeTeam")]
        public HomeTeam HomeTeam { get; set; } = new();

        [JsonProperty("plays")]
        public List<Play> Plays { get; set; } = new();

        /// <summary>
        /// https://api-web.nhle.com/v1/gamecenter/{a_GameID}/play-by-play
        /// </summary>
        /// <param name="a_GameID"></param>
        /// <returns>Gets a game's play by play report</returns>
        public static async Task<GamePxP?> GetGamePxPAsync(int a_GameID)
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync($"https://api-web.nhle.com/v1/gamecenter/{a_GameID}/play-by-play");

            return JsonConvert.DeserializeObject<GamePxP>(json);
        }

    }

    public class AwayTeam
    {
        [JsonProperty("id")]
        public int Id { get; set; } = 0;
    }

    public class Details
    {
        [JsonProperty("eventOwnerTeamId")]
        public int EventOwnerTeamId { get; set; } = 0;

        [JsonProperty("xCoord")]
        public int XCoord { get; set; } = 0;

        [JsonProperty("yCoord")]
        public int YCoord { get; set; } = 0;

        [JsonProperty("zoneCode")]
        public string ZoneCode { get; set; } = string.Empty;
    }

    public class HomeTeam
    {
        [JsonProperty("id")]
        public int Id { get; set; } = 0;

    }

    public class Play
    {
        [JsonProperty("situationCode")]
        public string SituationCode { get; set; } = string.Empty;

        [JsonProperty("typeDescKey")]
        public string TypeDescKey { get; set; } = string.Empty;

        [JsonProperty("details")]
        public Details Details { get; set; } = new();
    }
}
