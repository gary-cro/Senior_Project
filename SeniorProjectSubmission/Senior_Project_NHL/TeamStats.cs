using Senior_Project_NHL.APIClasses.Teams.SeasonGameStats;
using Senior_Project_NHL.APIClasses.Teams.SeasonSchedule;
namespace Senior_Project_NHL
{

    /// <summary>
    /// Simplification of the API classes for the current standings
    /// </summary>
    public class Standing
    {
        public string Name { get; set; } = string.Empty;
        public int Wins { get; set; }
        public int Losses { get; set; }
        /* Overtime losses */
        public int OTL { get; set; }
        public double PointPctg { get; set; }
        /* Goals For */
        public int GF { get; set; }
        /* Goals Against */
        public int GA { get; set; }
        /* Last 10 Wins */
        public int L10W { get; set; }
        /* Logo link */
        public string ImgRef { get; set; } = string.Empty;
        public int Points { get; set; }
        public int Place { get; set; } = 0;
        public Standing() { }
    }

    /// <summary>
    /// Current data for a team used by TeamSelect.razor page
    /// </summary>
    public class TeamDisplayStats
    {
        /* Roster */
        public TeamPlayerRoot TeamPlayerRoot { get; set; } = new TeamPlayerRoot();
        /* Standing */
        public APIClasses.Standings.Standing CurrentStanding { get; set; } = new APIClasses.Standings.Standing();
        /* Team schedule */
        public TeamSeasonSchedule TeamSeasonSchedule { get; set; } = new TeamSeasonSchedule();

        public TeamDisplayStats() { }

        public TeamDisplayStats(TeamPlayerRoot a_teamPlayerRoot, APIClasses.Standings.Standing a_currentStanding, TeamSeasonSchedule a_teamSeasonSchedule)
        {
            this.TeamPlayerRoot = a_teamPlayerRoot;
            this.CurrentStanding = a_currentStanding;
            this.TeamSeasonSchedule = a_teamSeasonSchedule;
        }

    }

}
