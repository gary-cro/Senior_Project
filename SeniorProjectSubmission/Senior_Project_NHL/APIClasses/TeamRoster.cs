using Newtonsoft.Json;

namespace Senior_Project_NHL.APIClasses.Roster
{
    public class TeamRoster
    {
        [JsonProperty("forwards")]
        public List<RosterForward> Forwards { get; set; } = [];

        [JsonProperty("defensemen")]
        public List<RosterDefenseman> Defensemen { get; set; } = [];

        [JsonProperty("goalies")]
        public List<RosterGoalie> Goalies { get; set; } = [];

        /// <summary>
        /// https://api-web.nhle.com/v1/roster/{a_TeamAbbrev}/{a_SeasonID}
        /// </summary>
        /// <param name="a_TeamAbbrev"></param>
        /// <param name="a_SeasonID"></param>
        /// <returns>Retrieves current data on a team</returns>
        public static async Task<TeamRoster?> GetTeamsDataAsync(string a_TeamAbbrev, int a_SeasonID)
        {
            using HttpClient http = new HttpClient();
            http.Timeout = TimeSpan.FromSeconds(90);
            string json = await http.GetStringAsync($"https://api-web.nhle.com/v1/roster/{a_TeamAbbrev}/{a_SeasonID}");

            return JsonConvert.DeserializeObject<TeamRoster>(json) ?? null;
        }
    }

    public class RosterDefenseman
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("headshot")]
        public string Headshot { get; set; } = string.Empty;

        [JsonProperty("firstName")]
        public RosterFirstName FirstName { get; set; } = new();

        [JsonProperty("lastName")]
        public RosterLastName LastName { get; set; } = new();

        [JsonProperty("sweaterNumber")]
        public int SweaterNumber { get; set; }

        [JsonProperty("positionCode")]
        public string PositionCode { get; set; } = string.Empty;

    }

    public class RosterFirstName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;

    }

    public class RosterForward
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("headshot")]
        public string Headshot { get; set; } = string.Empty;

        [JsonProperty("firstName")]
        public RosterFirstName FirstName { get; set; } = new();

        [JsonProperty("lastName")]
        public RosterLastName LastName { get; set; } = new();

        [JsonProperty("sweaterNumber")]
        public int SweaterNumber { get; set; }

        [JsonProperty("positionCode")]
        public string PositionCode { get; set; } = string.Empty;

    }

    public class RosterGoalie
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("headshot")]
        public string Headshot { get; set; } = string.Empty;

        [JsonProperty("firstName")]
        public RosterFirstName FirstName { get; set; } = new();

        [JsonProperty("lastName")]
        public RosterLastName LastName { get; set; } = new();

        [JsonProperty("sweaterNumber")]
        public int SweaterNumber { get; set; }

        [JsonProperty("positionCode")]
        public string PositionCode { get; set; } = string.Empty;


    }

    public class RosterLastName
    {
        [JsonProperty("default")]
        public string Default { get; set; } = string.Empty;

    }
}
