using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.Teams
{
    public class Teams
    {
        [JsonProperty("data")]
        public List<TeamData> Data { get; set; } = [];

        /// <summary>
        /// https://api.nhle.com/stats/rest/en/team
        /// </summary>
        /// <returns>Retrieves a list of all teams</returns>
        public static async Task<Teams?> GetTeamsDataAsync()
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync("https://api.nhle.com/stats/rest/en/team");

            return JsonConvert.DeserializeObject<Teams>(json) ?? null;
        }
    }

    public class TeamData
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; } = string.Empty;

        [JsonProperty("rawTricode")]
        public string RawTricode { get; set; } = string.Empty;

        [JsonProperty("triCode")]
        public string TriCode { get; set; } = string.Empty;
    }
}
