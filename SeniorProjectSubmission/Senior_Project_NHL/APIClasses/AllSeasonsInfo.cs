using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.Seasons
{
    public class AllSeasonsInfo
    {

        [JsonProperty("seasons")]
        public List<Season> Seasons { get; set; } = [];

        /// <summary>
        /// https://api-web.nhle.com/v1/standings-season
        /// </summary>
        /// <returns>Retrieves all NHL seasons with start and end dates</returns>
        public static async Task<AllSeasonsInfo?> GetAllSeasonsInfoAsync()
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync("https://api-web.nhle.com/v1/standings-season");

            return JsonConvert.DeserializeObject<AllSeasonsInfo>(json) ?? null;
        }
    }
    public class Season
    {
        [JsonProperty("id")]
        public int Id { get; set; } = 0;

        [JsonProperty("standingsEnd")]
        public string StandingsEnd { get; set; } = string.Empty;

        [JsonProperty("standingsStart")]
        public string StandingsStart { get; set; } = string.Empty;

    }
}
