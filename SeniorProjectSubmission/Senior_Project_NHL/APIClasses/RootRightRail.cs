using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.RightRail
{
    public class RootRightRail
    {
        [JsonProperty("gameVideo")]
        public GameVideo GameVideo { get; set; } = new();

        [JsonProperty("teamGameStats")]
        public List<TeamGameStat> TeamGameStats { get; set; } = [];

        /// <summary>
        /// https://api-web.nhle.com/v1/gamecenter/{a_GameID}/right-rail
        /// </summary>
        /// <param name="a_GameID"></param>
        /// <returns>Gets additional details on a game</returns>
        public static async Task<RootRightRail?> GetGameRightRailAsync(int a_GameID)
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync($"https://api-web.nhle.com/v1/gamecenter/{a_GameID}/right-rail");

            return JsonConvert.DeserializeObject<RootRightRail>(json) ?? null;
        }
    }
    public class GameVideo
    {

        [JsonProperty("condensedGame")]
        public long CondensedGame { get; set; }
    }

    public class TeamGameStat
    {

        [JsonProperty("awayValue")]
        public object AwayValue { get; set; } = new();

        [JsonProperty("homeValue")]
        public object HomeValue { get; set; } = new();
    }

}
