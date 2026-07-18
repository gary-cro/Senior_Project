using Senior_Project_NHL.APIClasses.Boxscore;
namespace Senior_Project_NHL
{
    /// <summary>
    /// This class is used to store the boxscore data for a team.
    /// </summary>
    public class Boxscore
    {
        /* Team name */
        public string Name { get; set; } = string.Empty;

        /* Goals scored */
        public int Goals { get; set; } = 0;

        /* Shots on goal */
        public int Sog { get; set; } = 0;

        /* Puck given away to opponent */
        public int Giveaways { get; set; } = 0;

        /* Puck taken away from opponent */
        public int Takeaways { get; set; } = 0;

        /* Power play conversion percentage */
        public double PowerPlayPctg { get; set; } = 0.0;

        /* Penalty minutes */
        public int Pims { get; set; } = 0;

        public int Hits { get; set; } = 0;

        public int Blocks { get; set; } = 0;

        /* Goals scored on team */
        public int GoalsAllowed { get; set; } = 0;

        /* shots on goal allowed */
        public double SogAllowed { get; set; } = 0.0;

        /* Team Logo Link */
        public string ImgRef { get; set; } = string.Empty;

        /* Penalties taken with no opponent goal */
        public double PenaltyKill { get; set; } = 0.0;

        /* Play by play */
        public TeamPxPStats PxPStats { get; set; } = new();

        /* Roster stats */
        public List<Forward> Skaters { get; set; } = [];
        public List<Defense> Defensemen { get; set; } = [];
        public List<Goalie> Goalies { get; set; } = [];

    }

    /// <summary>
    /// This class is used to store the boxscore data for a game. Includes both teams.
    /// </summary>
    public class FullBoxScore
    {
        public string GameVideo { get; set; } = string.Empty;

        public Boxscore Home { get; set; } = new Boxscore();
        public Boxscore Away { get; set; } = new Boxscore();

        public DateTime GameDate { get; set; }

        public string GameState { get; set; } = string.Empty;
        public int Period { get; set; }
        public string Time { get; set; } = string.Empty;
    }

    /// <summary>
    /// Play by play stats for a game.
    /// </summary>
    public class GamePxPStats
    {
        public TeamPxPStats Home { get; set; } = new TeamPxPStats();
        public TeamPxPStats Away { get; set; } = new TeamPxPStats();
        
    }

    /// <summary>
    /// Play by play stats for a team.
    /// </summary>
    public class TeamPxPStats
    {
        public int FaceOffWins { get; set; } = 0;
        public int TotalFaceOffs { get; set; } = 0;
        public int PPGs { get; set; } = 0;
        public int SHGs { get; set; } = 0;

        /*
         * Fenwick = Goals, Shots on goal, and missed shots. NOT blocked shots
         * High, medium, and low danger shots for. Fenwick, not shots on goal
        */
        public int HDSF { get; set; } = 0;
        public int MDSF { get; set; } = 0;
        public int LDSF { get; set; } = 0;

        /* Long range shots for */
        public int LRSF { get; set; } = 0;

        /* Goals for. High, medium, and low danger */
        public int HDGF { get; set; } = 0;
        public int MDGF { get; set; } = 0;
        public int LDGF { get; set; } = 0;

        /* Long range Goals for */
        public int LRGF { get; set; } = 0;

        /* Shots against */
        public int HDSA { get; set; } = 0;
        public int MDSA { get; set; } = 0;
        public int LDSA { get; set; } = 0;

        /* Long range shots against */
        public int LRSA { get; set; } = 0;

        /* Goals against. High, medium, and low danger */
        public int HDGA { get; set; } = 0;
        public int MDGA { get; set; } = 0;
        public int LDGA { get; set; } = 0;

        /* Long range Goals for */
        public int LRGA { get; set; } = 0;

        public void GetOpponentStats(TeamPxPStats a_Opponent)
        {
            this.HDSA = a_Opponent.HDSF;
            this.MDSA = a_Opponent.MDSF;
            this.LDSA = a_Opponent.LDSF;
            this.LRSA = a_Opponent.LRSF;

            this.HDGA = a_Opponent.HDGF;
            this.MDGA = a_Opponent.MDGF;
            this.LRGA = a_Opponent.LRGF;
            this.LDGA = a_Opponent.LDGF;
        }
    }

    /// <summary>
    /// This class is used to store the betting odds for a game.
    /// </summary>
    public class GameBettingOdds
    {
        public string BettingPartner { get; set; } = string.Empty;
        public Dictionary<string, List<decimal>> HomeOdds { get; set; } = [];
        public Dictionary<string, List<decimal>> AwayOdds { get; set; } = [];
    }
}