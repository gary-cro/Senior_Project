using Microsoft.Data.SqlClient;
using Microsoft.ML.Data;

namespace Senior_Project_NHL
{
    /// <summary>
    /// Player game log, used to store player data for a game.
    /// Does not include goalies
    /// </summary>
    public class PlayerDataRow
    {
        /* Non factors ------------------------------ */
        public int GameId { get; set; } = 0;
        public DateOnly GameDate { get; set; } = DateOnly.MinValue;
        public int Id { get; set; } = 0;
        /* ----------------------------------------- */

        /* Factors --------------------------------- */
        public int PositionCode { get; set; } = 0;
        public int Goals { get; set; } = 0;
        public int Assists { get; set; } = 0;
        public int Points { get; set; } = 0;
        public int PlusMinus { get; set; } = 0;
        public int PenaltyMinutes { get; set; } = 0;
        public int TimeOnIce { get; set; } = 0;
        public int Shots { get; set; } = 0;
        public int Shifts { get; set; } = 0;
        public int Giveaways { get; set; } = 0;
        public int Takeaways { get; set; } = 0;
        public int TeamGoals { get; set; } = 0;
        /* -------------------------------------------- */


        public PlayerDataRow() { }

        /// <summary>
        /// Forward Constructor for PlayerDataRow
        /// </summary>
        /// <param name="a_gameID"> Game ID number </param>
        /// <param name="a_gameDate"> date of the Game </param>
        /// <param name="a_forward"> Data on a forward </param>
        /// <param name="a_teamGoals"> number of goals scored for the team the player plays for</param>
        public PlayerDataRow(int a_gameID, DateOnly a_gameDate, APIClasses.Boxscore.Forward a_forward, int a_teamGoals)
        {
            GameId = a_gameID;
            GameDate = a_gameDate;
            Id = a_forward.PlayerId;
            PositionCode = a_forward.Position == "C" ? 1 : a_forward.Position == "R" ? 2 : a_forward.Position == "L" ? 3 : 0;
            Goals = a_forward.Goals;
            Assists = a_forward.Assists;
            Points = a_forward.Points;
            PlusMinus = a_forward.PlusMinus;
            PenaltyMinutes = a_forward.Pim;
            TimeOnIce = TimeToSeconds(a_forward.Toi);
            Shots = a_forward.Sog;
            Shifts = a_forward.Shifts;
            Giveaways = a_forward.Giveaways;
            Takeaways = a_forward.Takeaways;
            TeamGoals = a_teamGoals;
        }

        /// <summary>
        /// Defenseman Constructor for PlayerDataRow
        /// </summary>
        /// <param name="a_gameID"> Game ID number </param>
        /// <param name="a_gameDate"> date of the Game </param>
        /// <param name="a_defense"> Data on a defenseman </param>
        /// <param name="a_teamGoals"> number of goals scored for the team the player plays for</param>
        public PlayerDataRow(int a_gameID, DateOnly a_gameDate, APIClasses.Boxscore.Defense a_defense, int a_teamGoals)
        {
            GameId = a_gameID;
            GameDate = a_gameDate;
            Id = a_defense.PlayerId;
            PositionCode = 4;
            Goals = a_defense.Goals;
            Assists = a_defense.Assists;
            Points = a_defense.Points;
            PlusMinus = a_defense.PlusMinus;
            PenaltyMinutes = a_defense.Pim;
            TimeOnIce = TimeToSeconds(a_defense.Toi);
            Shots = a_defense.Sog;
            Shifts = a_defense.Shifts;
            Giveaways = a_defense.Giveaways;
            Takeaways = a_defense.Takeaways;
            TeamGoals = a_teamGoals;
        }

        /// <summary>
        /// Helper function to convert time string to seconds int
        /// </summary>
        /// <param name="a_time"> time in the mm:ss format </param>
        /// <returns> number of seconds </returns>
        private static int TimeToSeconds(string a_time)
        {
            string[] timeSplit = a_time.Split(':');
            int minutes = int.Parse(timeSplit[0]);
            int seconds = int.Parse(timeSplit[1]);
            return (minutes * 60) + seconds;
        }

        /// <summary>
        /// Creates the PlayerLog table if it doesn't exist
        /// </summary>
        /// <returns> string query </returns>
        public static string GetCreationQuery() { return @" 
                    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'PlayerLog')
                    CREATE TABLE PlayerLog (

                        id INT IDENTITY(1,1) PRIMARY KEY, GameId INT, GameDate DATE,
                        
                        playerID INT, positionCode INT,

                        Goals INT, Assists INT, Points INT, PlusMinus INT, PenaltyMinutes INT,
                        TimeOnIce INT, Shots INT, Shifts INT, Giveaways INT, Takeaways INT,
                        TeamGoals INT
                        
                    );"; }

        /// <summary>
        /// Insert into PlayerLog table, uses bulk insert for all players from a game
        /// </summary>
        /// <param name="a_playerData"> players from a game and their stats from the game </param>
        /// <returns> string query </returns>
        public static string GetInsertQuery(List<PlayerDataRow> a_playerData)
        {
            List<string> playerRows = new List<string>();

            foreach (PlayerDataRow playerData in a_playerData)
            {
                /* Insert row for a player */
                string formattedRow = $@"
                    ({playerData.GameId}, '{playerData.GameDate:yyyy-MM-dd}', {playerData.Id}, {playerData.PositionCode},
                    {playerData.Goals}, {playerData.Assists}, {playerData.Points}, {playerData.PlusMinus}, {playerData.PenaltyMinutes},
                    {playerData.TimeOnIce}, {playerData.Shots}, {playerData.Shifts}, {playerData.Giveaways}, {playerData.Takeaways},
                    {playerData.TeamGoals})";

                playerRows.Add(formattedRow.Trim());
            }

            return $@"
                INSERT INTO PlayerLog (
                    GameId, GameDate, playerID, positionCode,
                    Goals, Assists, Points, PlusMinus, PenaltyMinutes,
                    TimeOnIce, Shots, Shifts, Giveaways, Takeaways,
                    TeamGoals
                )
                VALUES 
                    {string.Join(",", playerRows)};
            ";
        }

        /// <summary>
        /// Select query for PlayerLog table, Average query for players in last 40 games played
        /// </summary>
        /// <param name="a_players"> List of players from a game </param>
        /// <returns> string query </returns>
        public static string GetAvgQuery(List<PlayerDataRow> a_players)
        {
            string playerIdParams = string.Join(",", a_players.Select((p, i) => $"@id{i}"));

            return $@"
                WITH RankedPlayerLogs AS (
                    SELECT *,
                           ROW_NUMBER() OVER (PARTITION BY playerID ORDER BY GameDate DESC) AS rn
                    FROM PlayerLog
                    WHERE GameDate <= @GameDate
                      AND playerID IN ({playerIdParams})
                )

                SELECT
                    playerID,
                    positionCode,
                    AVG(CAST(Goals AS FLOAT)) AS AvgGoals,
                    AVG(CAST(Assists AS FLOAT)) AS AvgAssists,
                    AVG(CAST(Points AS FLOAT)) AS AvgPoints,
                    AVG(CAST(PlusMinus AS FLOAT)) AS AvgPM,
                    AVG(CAST(PenaltyMinutes AS FLOAT)) AS AvgPIMS,
                    AVG(CAST(TimeOnIce AS FLOAT)) AS AvgTOI,
                    AVG(CAST(Shots AS FLOAT)) AS AvgShots,
                    AVG(CAST(Shifts AS FLOAT)) AS AvgShifts,
                    AVG(CAST(Giveaways AS FLOAT)) AS AvgGiveaways,
                    AVG(CAST(Takeaways AS FLOAT)) AS AvgTakeaways,
                    AVG(CAST(TeamGoals AS FLOAT)) AS AvgTeamGoals,
                    (CAST(COUNT(*) AS FLOAT) / 40.0) AS GPpctg,

                    (
                        SELECT AVG(CAST(Goals AS FLOAT))
                        FROM (
                            SELECT TOP (5) Goals
                            FROM PlayerLog pl
                            WHERE pl.GameDate <= @GameDate
                              AND pl.playerID = rpl.playerID
                            ORDER BY pl.GameDate DESC
                        ) AS Last5Games
                    ) AS AvgGoalsLast5

                FROM RankedPlayerLogs rpl
                WHERE rn <= 40
                GROUP BY positionCode, playerID;

            ";
        }


    }

    /// <summary>
    /// Stores a player's average stats for the last 40 games played
    /// </summary>
    public class PlayerAverageRow
    {
        /* Non factors ------------------------------ */
        [LoadColumn(0), NoColumn] public int GameId { get; set; } = 0;
        [LoadColumn(1), NoColumn] public DateOnly GameDate { get; set; } = DateOnly.MinValue;
        [LoadColumn(2), NoColumn] public int PlayerID { get; set; } = 0;
        /* ----------------------------------------- */

        /* Factors --------------------------------- */
        [LoadColumn(3)] public bool PlayerScored { get; set; } = false;
        [LoadColumn(4)] public float PositionCode { get; set; } = 0;
        [LoadColumn(5)] public float AvgGoals { get; set; } = 0;
        [LoadColumn(6)] public float AvgAssists { get; set; } = 0;
        [LoadColumn(7)] public float AvgPoints { get; set; } = 0;
        [LoadColumn(8)] public float AvgPM { get; set; } = 0;
        [LoadColumn(9)] public float AvgPIMS { get; set; } = 0;
        [LoadColumn(10)] public float AvgTOI { get; set; } = 0;
        [LoadColumn(11)] public float AvgShots { get; set; } = 0;
        [LoadColumn(12)] public float AvgShifts { get; set; } = 0;
        [LoadColumn(13)] public float AvgGiveaways { get; set; } = 0;
        [LoadColumn(14)] public float AvgTakeaways { get; set; } = 0;
        [LoadColumn(15)] public float AvgTeamGoals { get; set; } = 0;
        [LoadColumn(16)] public float AvgGoalsLast5 { get; set; } = 0;

        /*
        * Game played percentage - percentage of games played in the findable last 40 games
        * If player has played less than 40 games, percentage is based on the number of games played divided by 40
        * If player has played more than 40 games, percentage is always 1(100%)
        */
        [LoadColumn(17)] public float GamePlayedPctg { get; set; } = 0;
        /* -------------------------------------------- */

        /// <summary>
        /// Creates the PlayerAverage table if it doesn't exist
        /// </summary>
        /// <returns>string query</returns>
        public static string GetCreationQuery() { return @" 
                    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'PlayerAverage')
                    CREATE TABLE PlayerAverage (

                        id INT IDENTITY(1,1) PRIMARY KEY, GameId INT, GameDate DATE,

                        PlayerScored BIT,
                        
                        playerID INT, positionCode FLOAT,

                        GoalsAvg FLOAT, AssistsAvg FLOAT, PointsAvg FLOAT, PlusMinusAvg FLOAT, PenaltyMinutesAvg FLOAT,
                        TimeOnIceAvg FLOAT, ShotsAvg FLOAT, ShiftsAvg FLOAT, GiveawaysAvg FLOAT, TakeawaysAvg FLOAT,
                        TeamGoalsAvg FLOAT, Last5GoalsAvg FLOAT, GPpctg FLOAT
                        
                    );"; }

        /// <summary>
        /// Insert into PlayerAverage table, uses bulk insert for all players from a game
        /// </summary>
        /// <param name="a_playerAverageRows"> List of players from a game and their last 40 averages </param>
        /// <returns> string query </returns>
        public static string GetInsertQuery(List<PlayerAverageRow> a_playerAverageRows)
        {
            List<string> playerRows = new List<string>();

            foreach (PlayerAverageRow playerAverage in a_playerAverageRows)
            {
                /* Insert row for a player */
                string formattedRow = $@"
                    ({playerAverage.GameId}, 
                     '{playerAverage.GameDate:yyyy-MM-dd}', 
                     {(playerAverage.PlayerScored ? 1 : 0)}, 
                     {playerAverage.PlayerID}, 
                     {playerAverage.PositionCode},
                     {playerAverage.AvgGoals}, 
                     {playerAverage.AvgAssists}, 
                     {playerAverage.AvgPoints}, 
                     {playerAverage.AvgPM}, 
                     {playerAverage.AvgPIMS},
                     {playerAverage.AvgTOI}, 
                     {playerAverage.AvgShots}, 
                     {playerAverage.AvgShifts}, 
                     {playerAverage.AvgGiveaways}, 
                     {playerAverage.AvgTakeaways},
                     {playerAverage.AvgTeamGoals}, 
                     {playerAverage.AvgGoalsLast5},
                     {playerAverage.GamePlayedPctg})";

                playerRows.Add(formattedRow.Trim());
            }

            string insertString = $@"
                INSERT INTO PlayerAverage (
                    GameId, GameDate, PlayerScored, playerID, positionCode,
                    GoalsAvg, AssistsAvg, PointsAvg, PlusMinusAvg, PenaltyMinutesAvg,
                    TimeOnIceAvg, ShotsAvg, ShiftsAvg, GiveawaysAvg, TakeawaysAvg,
                    TeamGoalsAvg, Last5GoalsAvg, GPpctg
                )
                VALUES 
                    {string.Join(",", playerRows)};
            ";

            return insertString;
        }

        /// <summary>
        /// Select query for PlayerAverage table, gets all players and their averages
        /// </summary>
        /// <returns> string query </returns>
        public static string GetSelectQuery() { return @"
                SELECT
                    GameId, GameDate, PlayerScored, playerID, positionCode,
                    GoalsAvg, AssistsAvg, PointsAvg, PlusMinusAvg, PenaltyMinutesAvg,
                    TimeOnIceAvg, ShotsAvg, ShiftsAvg, GiveawaysAvg, TakeawaysAvg,
                    TeamGoalsAvg, Last5GoalsAvg, GPpctg
                FROM PlayerAverage;"; }


        /// <summary>
        /// Select query for PlayerAverage table, gets players by ID parameters and their averages
        /// </summary>
        /// <param name="a_playerID"> list of player ID numbers </param>
        /// <returns> string query </returns>
        public static string GetAvgQuery(List<int> a_playerID)
        {
            //List of player IDs for SQL query
            string idList = string.Join(", ", a_playerID);
            
            /* A common table expression is created with the WITH statement, gets each players game logs */
            /* the temporary result set is then used by the SELECT query to get last 40 game player averages */
            return $@"
                 WITH RankedPlayerLogs AS (
                    SELECT *,
                           ROW_NUMBER() OVER (PARTITION BY playerID ORDER BY GameDate DESC) AS rn
                    FROM PlayerLog
                    WHERE GameDate <= @GameDate
                      AND playerID IN ({idList})
                )

                SELECT
                    playerID,
                    positionCode,
                    AVG(CAST(Goals AS FLOAT)) AS AvgGoals,
                    AVG(CAST(Assists AS FLOAT)) AS AvgAssists,
                    AVG(CAST(Points AS FLOAT)) AS AvgPoints,
                    AVG(CAST(PlusMinus AS FLOAT)) AS AvgPM,
                    AVG(CAST(PenaltyMinutes AS FLOAT)) AS AvgPIMS,
                    AVG(CAST(TimeOnIce AS FLOAT)) AS AvgTOI,
                    AVG(CAST(Shots AS FLOAT)) AS AvgShots,
                    AVG(CAST(Shifts AS FLOAT)) AS AvgShifts,
                    AVG(CAST(Giveaways AS FLOAT)) AS AvgGiveaways,
                    AVG(CAST(Takeaways AS FLOAT)) AS AvgTakeaways,
                    AVG(CAST(TeamGoals AS FLOAT)) AS AvgTeamGoals,
                    (CAST(COUNT(*) AS FLOAT) / 40.0) AS GPpctg,

                    (
                        SELECT AVG(CAST(Goals AS FLOAT))
                        FROM (
                            SELECT TOP (5) Goals
                            FROM PlayerLog pl
                            WHERE pl.GameDate <= @GameDate
                              AND pl.playerID = rpl.playerID
                            ORDER BY pl.GameDate DESC
                        ) AS Last5Games
                    ) AS AvgGoalsLast5

                FROM RankedPlayerLogs rpl
                WHERE rn <= 40
                GROUP BY positionCode, playerID;";
        }

        /// <summary>
        /// Reads from SQL data reader and creates a PlayerAverageRow object
        /// Only gets averages + position code
        /// </summary>
        /// <param name="a_reader"> SQL query return data </param>
        /// <param name="a_gameID"> Game ID number </param>
        /// <param name="a_gameDate"> Game Date </param>
        /// <param name="a_players"> list of players from a game </param>
        public PlayerAverageRow(SqlDataReader a_reader,int a_gameID, DateOnly a_gameDate, List<PlayerDataRow> a_players)
        {
            GameId = a_gameID;
            GameDate = a_gameDate;
            PlayerID = a_reader.IsDBNull(0) ? 0 : a_reader.GetInt32(0);
            PositionCode = a_reader.IsDBNull(1) ? 0f :(float)a_reader.GetInt32(1);
            AvgGoals = a_reader.IsDBNull(2) ? 0f : (float)a_reader.GetDouble(2);
            AvgAssists = a_reader.IsDBNull(3) ? 0f : (float)a_reader.GetDouble(3);
            AvgPoints = a_reader.IsDBNull(4) ? 0f : (float)a_reader.GetDouble(4);
            AvgPM = a_reader.IsDBNull(5) ? 0f : (float)a_reader.GetDouble(5);
            AvgPIMS = a_reader.IsDBNull(6) ? 0f : (float)a_reader.GetDouble(6);
            AvgTOI = a_reader.IsDBNull(7) ? 0f : (float)a_reader.GetDouble(7);
            AvgShots = a_reader.IsDBNull(8) ? 0f : (float)a_reader.GetDouble(8);
            AvgShifts = a_reader.IsDBNull(9) ? 0f : (float)a_reader.GetDouble(9);
            AvgGiveaways = a_reader.IsDBNull(10) ? 0f : (float)a_reader.GetDouble(10);
            AvgTakeaways = a_reader.IsDBNull(11) ? 0f : (float)a_reader.GetDouble(11);
            AvgTeamGoals = a_reader.IsDBNull(12) ? 0f : (float)a_reader.GetDouble(12);
            GamePlayedPctg = a_reader.IsDBNull(13) ? 0f : (float)a_reader.GetDouble(13);
            AvgGoalsLast5 = a_reader.IsDBNull(14) ? 0f : (float)a_reader.GetDouble(14);
            PlayerDataRow? p = a_players.Find(p => p.Id == PlayerID);
            PlayerScored = p != null && (p.Goals > 0);
        }

        /// <summary>
        /// Reads from SQL data reader and creates a PlayerAverageRow object
        /// Gets all data from the PlayerAverage table
        /// </summary>
        /// <param name="a_reader"> SQL data return </param>
        public PlayerAverageRow(SqlDataReader a_reader)
        {
            GameId = a_reader.GetInt32(0);
            GameDate = DateOnly.FromDateTime(a_reader.GetDateTime(1));
            PlayerScored = a_reader.GetBoolean(2);
            PlayerID = a_reader.GetInt32(3);
            PositionCode = (float)a_reader.GetDouble(4);
            AvgGoals = (float)a_reader.GetDouble(5);
            AvgAssists = (float)a_reader.GetDouble(6);
            AvgPoints = (float)a_reader.GetDouble(7);
            AvgPM = (float)a_reader.GetDouble(8);
            AvgPIMS = (float)a_reader.GetDouble(9);
            AvgTOI = (float)a_reader.GetDouble(10);
            AvgShots = (float)a_reader.GetDouble(11);
            AvgShifts = (float)a_reader.GetDouble(12);
            AvgGiveaways = (float)a_reader.GetDouble(13);
            AvgTakeaways = (float)a_reader.GetDouble(14);
            AvgTeamGoals = (float)a_reader.GetDouble(15);
            AvgGoalsLast5 = (float)a_reader.GetDouble(16);
            GamePlayedPctg = (float)a_reader.GetDouble(17);

        }

        /// <summary>
        /// Reads from SQL data reader and creates a PlayerAverageRow object
        /// Only gets averages + position code
        /// Game ID not included
        /// </summary>
        /// <param name="a_reader"> SQL data return </param>
        /// <param name="a_gameDate"> date of a game </param>
        public PlayerAverageRow(SqlDataReader a_reader, DateOnly a_gameDate)
        {

            GameId = 0;
            GameDate = a_gameDate;
            PlayerID = a_reader.GetInt32(0);
            PositionCode = (float)a_reader.GetInt32(1);
            AvgGoals = (float)a_reader.GetDouble(2);
            AvgAssists = (float)a_reader.GetDouble(3);
            AvgPoints = (float)a_reader.GetDouble(4);
            AvgPM = (float)a_reader.GetDouble(5);
            AvgPIMS = (float)a_reader.GetDouble(6);
            AvgTOI = (float)a_reader.GetDouble(7);
            AvgShots = (float)a_reader.GetDouble(8);
            AvgShifts = (float)a_reader.GetDouble(9);
            AvgGiveaways = (float)a_reader.GetDouble(10);
            AvgTakeaways = (float)a_reader.GetDouble(11);
            AvgTeamGoals = (float)a_reader.GetDouble(12);
            GamePlayedPctg = (float)a_reader.GetDouble(13);
            AvgGoalsLast5 = (float)a_reader.GetDouble(14);

        }

        public PlayerAverageRow() { }
    }
}
