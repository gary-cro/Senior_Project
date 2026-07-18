namespace Senior_Project_NHL
{

    /// <summary>
    /// Holds on to simple game data, used by schedule pages and database
    /// </summary>
    public class Game
    {
        public string HomeName {  get; set; } = string.Empty;
        public string HomeImgRef { get; set; } = string.Empty;
        public string AwayImgRef { get; set; } = string.Empty;
        public string AwayName { get; set; } = string.Empty;
        public int HomeScore { get; set; } = 0;
        public int AwayScore { get; set; } = 0;
        public string Winner { get; set; } = string.Empty;
        public string GameState { get; set; } = string.Empty;
        
        public int GameID { get; set; } = 0;

        public DateOnly GameDate {get; set; } = DateOnly.MinValue;

        public DateTime GameDateTime { get; set; } = DateTime.MinValue;
        public int PeriodNumber { get; set; } = 0;

        public bool HomeWin { get; set; } = false;
        public Game(string a_homeName, string a_awayName, string a_homeImg, string a_awayImg, int a_homeScore, int a_awayScore, string a_State, int a_gameID, DateOnly a_ScheduleDate, int a_number, DateTime a_dateTime)
        {
            HomeName = a_homeName;
            AwayName = a_awayName;
            HomeImgRef = a_homeImg;
            AwayImgRef = a_awayImg;
            HomeScore = a_homeScore;
            AwayScore = a_awayScore;
            GameState = a_State;
            GameID = a_gameID;
            GameDate = a_ScheduleDate;
            PeriodNumber = a_number;
            GameDateTime = a_dateTime;

            /* Determine the winner of the game */
            if (GameState == "OFF" || GameState == "FINAL")
            {
                HomeWin = HomeScore > AwayScore;
                Winner = HomeWin ? HomeName : AwayName;
            }
            else
            {
                Winner = "Undecided";
            }

           
        }
    }

}
