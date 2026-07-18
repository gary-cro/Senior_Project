using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Senior_Project_NHL.APIClasses.Boxscore;

namespace Senior_Project_NHL
{
    /// <summary>
    /// Helper class to get the connection string from Azure Key Vault.
    /// </summary>
    public class DBHelper
    {
        private string M_ConnString = string.Empty;
        public DBHelper()
        {
            string keyVaultUrl = "https://KEYNHL2.vault.azure.net/";
            SecretClient client = new SecretClient(new Uri(keyVaultUrl), new DefaultAzureCredential());
            Azure.Response<KeyVaultSecret> secret = client.GetSecret("connString");
            /* Connection string retrieved from Azure Key Vault */
            M_ConnString = secret.Value.Value;
        }
        public string GetConnString()
        {
            return M_ConnString;
        }
    }

    /// <summary>
    /// Database Class:
    /// Handles interactions with the SQL database, Used by the ML Model and storing predictions and passwords
    /// 
    /// https://learn.microsoft.com/en-us/sql/connect/ado-net/introduction-microsoft-data-sqlclient-namespace?view=sql-server-ver16
    /// https://learn.microsoft.com/en-us/sql/t-sql/language-reference?view=sql-server-ver16
    /// </summary>
    public class Database
    {

        private readonly ApiNHL m_Api = new ApiNHL();
        private readonly DBHelper m_DBHelper = new DBHelper();
        private static DateTime m_LastGameTime = DateTime.MinValue;

        private const string NO_GAME = "NONE";
        private const int START_YEAR = 2005;

        /// <summary>
        /// This function connects with the SQL database to create the tables needed.
        /// </summary>
        /// <exception cref="Exception"> Failure to check or create tables </exception>
        private void SetTables()
        {

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                try
                {
                    conn.Open();

                    /* Game Data table */
                    string createTableQuery = $@"
                    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'GameData')
                    CREATE TABLE GameData (
                        {GameData.TableCreationColumns()}
                    );";
                    CheckTable(conn, createTableQuery);

                    /* Evaluation Data table */
                    createTableQuery = $@"
                    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'EvalData')
                    CREATE TABLE EvalData (
                        {GameData.TableCreationColumns()}
                    );";
                    CheckTable(conn, createTableQuery);

                    /* Team Boxscore table */
                    CheckTable(conn, TeamStats.GetCreationQuery());

                    /* Create Prediction data table */
                    CheckTable(conn, PredictionData.GetCreationQuery());

                    /* Create AdminLogin data table */
                    CheckTable(conn, PasswordDB.getTableCreation());

                    /* PlayerLog table */
                    CheckTable(conn, PlayerDataRow.GetCreationQuery());

                    /* PlayerAverage table */
                    CheckTable(conn, PlayerAverageRow.GetCreationQuery());
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to connect to SQL server: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Checks if a table exists, and creates it if it does not.
        /// </summary>
        /// <param name="a_conn"> SQL connection </param>
        /// <param name="a_CreationQuery"> Table Creation Query </param>
        private static void CheckTable(SqlConnection a_conn, string a_CreationQuery)
        {
            using (SqlCommand cmd = new SqlCommand(a_CreationQuery, a_conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        /* NAME
         * Database::Update()
         * SYNOPSIS
         * async Task<bool> Update();
         * 
         * DESCRIPTION
         * 
         *      This is a async Task function because it makes calls to the api.
         *      
         *      This function will start looking at data from 2005 to current year unless data already exists in the database.
         *      If a last GameDate exists, it will start looking at games from that date.
         * RETURNS
         *     returns true if rows are added to the database, false if no rows added
         */
        public async Task<bool> Update()
        {

            try
            {
                //On an empty database, we start at 2005, end at current season
                int season = START_YEAR;
                int currentSeason = await m_Api.GetCurrentSeason();
                int count = 0;

                SetTables();

                /* Start with last game entered */
                DateTime? lastDate = GetLastGameDate();

                if (lastDate != null)
                {
                    /* Games already in the database */
                    m_LastGameTime = lastDate.Value;
                    count += await UpdateWithSeason();
                    season = await m_Api.GetSeasonStartYear(m_LastGameTime) + 1;
                }

                /* Used when other seasons of data are available */
                for (int year = season; year <= currentSeason; year++)
                {
                    count += await UpdateWithSeason(year);
                }

                return count > 0;

            } catch
            {
                return false;
            }

        }

        /* NAME
         * Database::UpdateWithSeason()
         * SYNOPSIS
         * async Task<int> UpdateWithSeason(int a_season = 0);
         *      a_season -> indicates what year to start,
         *                if 0, then starts at last time database was updated
         * 
         * DESCRIPTION
         * 
         *      This is a async Task function because it makes calls to the api.
         *      
         *      This function looks at a seasons. It goes through all games, gets the boxscores, inserts
         *      them into a database, however, it will make another insertion into a different table
         *      that has season averages paired with results from games.
         * RETURNS
         *     int = rows inserted into database
         */
        private async Task<int> UpdateWithSeason(int a_season = 0)
        {
            /* Date is date start of game checks */
            DateTime date;

            /* End of season date */
            DateTime seasonEnd;

            /* Season == 0, then database has a last game */
            date = a_season != 0 ? await m_Api.GetSeasonStart(a_season) : m_LastGameTime;
            seasonEnd = await m_Api.GetSeasonEnd( (a_season != 0 ? a_season : date) );


            int count = 0;

            /* Past games, would execute in the case that database hasn't updated in a while or a lot of data was dropped. */
            while (date <= seasonEnd && date < DateTime.Now)
            {
               count += await CheckGamesByDate(date);
               date = date.AddDays(1);
            }

            /*
            * If we are checking for games today
            * Only executes if loop above does not find any games
            * and, if season == 0, meaning database has a last game
            */
            if (count == 0 && a_season == 0)
            {
                DateTime lastGame = m_LastGameTime;

                while (lastGame <= DateTime.Now) {
                    count += await CheckGamesByDate(lastGame);
                    lastGame = lastGame.AddDays(1);
                }

            }
            return count;
        }

        /* NAME
         * Database::CheckGamesByDate()
         * SYNOPSIS
         * 
         * async Task<int> CheckGamesByDate(DateTime a_date);
         *      a_date -> date to check for games
         * 
         * DESCRIPTION
         * 
         *      This is a async Task function because it makes calls to the api.
         *      
         *      This function makes calls to the api for games on a specific date.
         *      It will retrieve the game IDs, and then check if the game is finished.
         *      Then it will check if the game is already in the database.
         *      If the game is finished and not in the database, it will get the boxscore,
         *      and player data, and insert the game data into the database.
         * RETURNS
         *     int = rows inserted into database
         */
        private async Task<int> CheckGamesByDate(DateTime a_date)
        {
            int count = 0;

            /* schedule for a date */
            List<int> gameIDs = await m_Api.GetGameIDsByDate(a_date);

            foreach (int currentGameID in gameIDs)
            {

                /* Get FullBoxScore - This gives us the advanced counting stats from the game */
                FullBoxScore gameFullBoxScore = await m_Api.GetGameBoxscore(currentGameID);

                if (gameFullBoxScore.GameState == NO_GAME) { return 0; }

                /* Game has to be finished and not in the database */
                if ((gameFullBoxScore.GameState == "FINAL" || gameFullBoxScore.GameState == "OFF") && !GameIdExists(currentGameID))
                {
                    /* We can add this game */


                    DateTime gameDate = gameFullBoxScore.GameDate;
                    DateOnly gameDateOnly = new DateOnly(gameDate.Year, gameDate.Month, gameDate.Day);
                    bool homeWin = gameFullBoxScore.Home.Goals > gameFullBoxScore.Away.Goals;
                    int homeGoals = gameFullBoxScore.Home.Goals;
                    int awayGoals = gameFullBoxScore.Away.Goals;

                    /* Only used when season is after 2022, stores player data from game to database */
                    await StorePlayerData(currentGameID, gameFullBoxScore, gameDateOnly);

                    /* Insert home team boxscore -------------------------------------------------------- */
                    if (!InsertBoxscore(gameFullBoxScore.Home, gameDate, currentGameID, true, homeWin)) { return 0; }

                    TeamStats? teamStats = await GetTeamStats(gameFullBoxScore.Home.Name, a_IsHome: true, currentGameID, a_evaluating: false, gameDateOnly);
                    if (teamStats == null) { return 0; }

                    TeamStats homeStats = teamStats;
                    /* Home stats collected */

                    /* Insert away team boxscore ------------------------------------------------------------ */
                    if (!InsertBoxscore(gameFullBoxScore.Away, gameDate, currentGameID, false, !homeWin)) { return 0; }

                    teamStats = await GetTeamStats(gameFullBoxScore.Away.Name, a_IsHome: false, currentGameID, a_evaluating: false, gameDateOnly);
                    if (teamStats == null) { return 0; }

                    TeamStats awayStats = teamStats;
                    /* away stats collected  */

                    /* Putting the matchup in gameData table */
                    if (!InsertGameData(homeStats, awayStats, currentGameID, gameFullBoxScore.Home.Name, gameFullBoxScore.Away.Name, homeGoals, awayGoals, gameDateOnly)){
                        return 0;
                    }

                    /* Insert into pre game data table */
                    await UpdateEvalData(gameFullBoxScore, currentGameID);

                    count++;
                }
            }
            return count;
        }

        /* NAME
         * Database::StorePlayerData(int a_gameID, FullBoxScore a_game, DateOnly a_gameDate)
         * SYNOPSIS
         * async Task StorePlayerData(int a_gameID, FullBoxScore a_game, DateOnly a_gameDate);
         *      a_gameID -> game ID number
         *      FullBoxScore a_game -> FullBoxScore object with all the game data
         *      DateOnly a_gameDate -> Date of the game
         * DESCRIPTION
         * 
         *      This is a async Task function because it queries the database.
         *      
         *      This function collects all the skater data from a game and puts it though a pipeline
         *      to insert it into the PlayerLog table and then calculates the averages for each player
         *      by the a_gameDate.
         *      
         * RETURNS
         *     Task, no return
         */
        private async Task StorePlayerData(int a_gameID, FullBoxScore a_game, DateOnly a_gameDate)
        {
            if (a_gameDate.Year < 2023)
            {
                return;
            }

            /* All skaters, no goalies from a game */
            List<Forward> homeForwards = a_game.Home.Skaters;
            List<Forward> awayForwards = a_game.Away.Skaters;
            List<Defense> homeDefense = a_game.Home.Defensemen;
            List<Defense> awayDefense = a_game.Away.Defensemen;
            List<PlayerDataRow> playerData = [];

            /* Putting all the players from a game into a single list */
            foreach (Forward homeForward in homeForwards)
            {
                playerData.Add(new PlayerDataRow(a_gameID, a_gameDate, homeForward, a_game.Home.Goals));
            }

            foreach (Forward awayForward in awayForwards)
            {
                playerData.Add(new PlayerDataRow(a_gameID, a_gameDate, awayForward, a_game.Away.Goals));
            }

            foreach (Defense homeDefender in homeDefense)
            {
                playerData.Add(new PlayerDataRow(a_gameID, a_gameDate, homeDefender, a_game.Home.Goals));
            }

            foreach (Defense awayDefender in awayDefense)
            {
                playerData.Add(new PlayerDataRow(a_gameID, a_gameDate, awayDefender, a_game.Away.Goals));
            }

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();
                try
                {
                    /* Insert the player data from game into the database */
                    InsertPlayerLogs(playerData, conn);
                    /* Retrieve new player season averages from the database */
                    List<PlayerAverageRow> playerAverageRows = await SelectPlayerAverage(playerData, conn, a_gameDate, a_gameID);
                    /* Insert the new player averages into the database */
                    InsertPlayerAverage(playerAverageRows, conn);
                }
                catch
                {
                    conn.Close();
                    return;
                }
            }

        }

        /// <summary>
        /// Inserts a list of PlayerAverageRows into the database, this list comes from a single game
        /// </summary>
        /// <param name="playerAverageRows"> all players from a game, and their last 40 game averages </param>
        /// <param name="conn"> SQL connection </param>
        private void InsertPlayerAverage(List<PlayerAverageRow> a_playerAverageRows, SqlConnection a_conn)
        {
            
            using (SqlCommand cmd = new SqlCommand(PlayerAverageRow.GetInsertQuery(a_playerAverageRows), a_conn))
            {
                int rowsAffected = cmd.ExecuteNonQuery();
            }
            
        }

        /// <summary>
        /// This function will get the averages for each player in a game using an SQL query from PlayerDataRow
        /// </summary>
        /// <param name="a_players"> Players from a game, and their stats from a game </param>
        /// <param name="conn"> SQL connection </param>
        /// <param name="a_gameDate"> Date a game took place </param>
        /// <param name="a_gameID"> Game ID number </param>
        /// <returns></returns>
        private async Task<List<PlayerAverageRow>> SelectPlayerAverage(List<PlayerDataRow> a_players, SqlConnection a_conn, DateOnly a_gameDate, int a_gameID = 0)
        {
            List<PlayerAverageRow> playerAverageRows = [];
            using (SqlCommand cmd = new SqlCommand(PlayerDataRow.GetAvgQuery(a_players), a_conn))
            {
                /* Add the game Date to the SQL command */
                cmd.Parameters.AddWithValue("@GameDate", a_gameDate);

                /* Add all the player IDs to the SQL command */
                for (int i = 0; i < a_players.Count; i++)
                {
                    cmd.Parameters.AddWithValue($"@id{i}", a_players[i].Id);
                }
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        /* Create a new PlayerAverageRow object from the reader, add to list of PlayerAverageRows */
                        playerAverageRows.Add(new PlayerAverageRow(reader, a_gameID, a_gameDate, a_players));

                    }
                }
            }
            
            return playerAverageRows;
        }

        /// <summary>
        /// Inserts a list of PlayerDataRows into the database, this list comes from a single game
        /// </summary>
        /// <param name="a_playerData"> List of players from a game, and their stats from a game </param>
        /// <param name="conn"> SQL connection </param>
        private void InsertPlayerLogs(List<PlayerDataRow> a_playerData, SqlConnection a_conn)
        {
            using (SqlCommand cmd = new SqlCommand(PlayerDataRow.GetInsertQuery(a_playerData), a_conn))
            {
                
                int rowsAffected = cmd.ExecuteNonQuery();

            }
            
        }

        /// <summary>
        /// Retrieves all of the player averages from PlayerAverage table.
        /// Used for ML model training
        /// </summary>
        /// <returns> List of players and their stat averages from the last 40 games they played </returns>
        public async Task<List<PlayerAverageRow>> SelectAllPlayerAverage()
        {
            List<PlayerAverageRow> playerAverageRows = new List<PlayerAverageRow>();
            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(PlayerAverageRow.GetSelectQuery(), conn))
                {
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            /* Create a new PlayerAverageRow object from the reader, add to list of PlayerAverageRows */
                            playerAverageRows.Add(new PlayerAverageRow(reader));
                        }
                    }
                }
            }
            return playerAverageRows;
        }

        /// <summary>
        /// Retrieves a list of player averages from PlayerLog, this is calculated using gameDate and the list of players to get averages for
        /// </summary>
        /// <param name="a_gameDate"> Date a game took place </param>
        /// <param name="a_playerID"> List of player ID numbers, usually from a game </param>
        /// <returns> List of players and their stat averages over the last 40 games </returns>
        public async Task<List<PlayerAverageRow>> SelectPlayerAverage(DateOnly a_gameDate, List<int> a_playerID)
        {
            List<PlayerAverageRow> playerAverageRows = [];
            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(PlayerAverageRow.GetAvgQuery(a_playerID), conn))
                {
                    cmd.Parameters.AddWithValue("@GameDate", a_gameDate);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            /* Create a new PlayerAverageRow object from the reader, add to list of PlayerAverageRows */
                            playerAverageRows.Add(new PlayerAverageRow(reader, a_gameDate));
                        }
                    }
                }
            }
            return playerAverageRows;
        }



        /* NAME
         * Database::StorePredictions()
         * SYNOPSIS
         * async Task< UpdateWithSeason();
         * 
         * DESCRIPTION
         * 
         *      This is a async Task function because it makes calls to the api.
         *      
         *      This function gets all the games for today's date. After that,
         *      it makes predictions for games that are not finished. Using
         *      the games that have not finished and now have predictions,
         *      that information is inserted into the database table PredictionData,
         *      which holds gameID, GameDate, Home win prediction, probability, and confidence score.
         * RETURNS
         *     Task, no return
         */
        public async Task StorePredictions()
        {
            /* To EST */
            DateTime today = DateTime.UtcNow.AddHours(-4);
            

            string dateString = today.Year + "-" + today.Month + "-" + today.Day;
            /* Get the games for today */
            List<Game> gamesForDate = await m_Api.GetScheduleByDate(dateString);

            /* Don't need to predict if there are no games to predict */
            if (gamesForDate == null || gamesForDate.Count <= 0 || PredictionsAlreadyMade(today, gamesForDate.Count))
            {
                return;
            }

            /* Ensure models are prepared for predictions */
            Predictor gamePredictor = new();

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();

                foreach (Game game in gamesForDate)
                {
                    /* Skip games that already exist in the database/already predicted */
                    if (GameIdExists(game.GameID) || DbPredictionExists(game.GameID))
                    {
                        continue;
                    }

                    /* Grab current team stats for the game */
                    GameData gameData = await GetGameDataRow(game.GameID, a_EvalData: true);
                    if(gameData.GameId == -1)
                    {
                        continue;
                    }

                    /* Make the prediction */
                    GamePrediction gamePrediction = gamePredictor.PredictGameOutcome(gameData);

                    /* Execute the prediction insert query */
                    using (SqlCommand cmd = new SqlCommand(PredictionData.GetInsertQuery(), conn))
                    {

                        cmd.Parameters.AddWithValue("@GameID", game.GameID);
                        cmd.Parameters.AddWithValue("@GameDate", game.GameDate);
                        cmd.Parameters.AddWithValue("@HomeWinPrediction", gamePrediction.PredictedWin);
                        cmd.Parameters.AddWithValue("@HomeWinProbability", gamePrediction.Probability);
                        cmd.Parameters.AddWithValue("@HomeWinScore", gamePrediction.Score);

                        int rowsAffected = cmd.ExecuteNonQuery();

                    }
                }
            }
        }

        /* NAME
         * Database::GetPredictionAccuracy()
         * SYNOPSIS
         * Task<double> GetPredictionAccuracy();
         *      
         * DESCRIPTION
         * 
         *      This function performs a select query from GameData table and joins it with PredictionData table to get prediction accuracy.
         *      
         * RETURNS
         *     double, accuracy of predictions
         */
        public async Task<double> GetPredictionAccuracy()
        {
            string query = @"
                SELECT 
                    SUM(CASE WHEN PredictionData.HomeWinPrediction = GameData.HomeWin THEN 1 ELSE 0 END) AS Num_Correct,
                    COUNT(*) AS TotalGuesses
                FROM GameData
                JOIN PredictionData 
                ON PredictionData.GameId = GameData.GameId;
            ";

            int correct = 0;
            int total = 0;

            /* Performs a select-join query between GameData and PredictionData tables */
            /* to get the number of correct predictions and total predictions */
            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            /* total and correct retrieved separately */
                            correct = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                            total = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);

                        }
                    }

                }
            }
            /* Return accuracy in double. 0 total means no predictions were made, accuracy is 0. */
            return total > 0 ? (double)correct / total : 0d;

        }

        /* Password Hashing:
         * Reference: https://stackoverflow.com/questions/3984138/hash-string-in-c-sharp
         * And: https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.sha256?view=net-9.0
         */

        /// <summary>
        /// Hashes a password using SHA256
        /// </summary>
        /// <param name="a_password"> Unhashed password string </param>
        /// <returns> hashed password string </returns>
        private static string HashPassword(string a_password)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(a_password);
            byte[] hash = SHA256.HashData(bytes);
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Compares password hashes
        /// </summary>
        /// <param name="a_password"> Unhashed password string </param>
        /// <returns> true when hashed passwords match, false when they do not match</returns>
        public bool ValidatePassword(string a_password)
        {
            string HashedPassword = HashPassword(a_password);
            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(PasswordDB.ComparePassword(), conn))
                {
                    cmd.Parameters.AddWithValue("@hash", HashedPassword);
                    int count = (int)cmd.ExecuteScalar();
                    /* True when the password is correct */
                    return count > 0;
                }
            }

        }

        /// <summary>
        /// Checks If any passwords are in the AdminLogin table
        /// </summary>
        /// <returns> True is a password is found in the AdminLogin table, false when no password is found </returns>
        public bool CheckIfPasswordStored()
        {
            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(PasswordDB.CheckPasswordCount(), conn))
                {
                    int count = (int)cmd.ExecuteScalar();
                    /* True when there is at least one password */
                    return count > 0;
                }
            }
        }

        /// <summary>
        /// Inserts a new password into AdminLogin table
        /// </summary>
        /// <param name="a_password"> unhashed password string </param>
        /// <returns> True when insertion was successful, false on inserion failure </returns>
        public bool InsertNewPassword(string a_password)
        {
            string hashedPassword = HashPassword(a_password);
            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(PasswordDB.InsertPasswordQuery(), conn))
                {
                    cmd.Parameters.AddWithValue("@hash", hashedPassword);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    /* True when a password was added */
                    return rowsAffected > 0;
                }
            }
        }
        /* NAME
         * Database::GetDatabasePredictions(DateOnly a_date)
         * SYNOPSIS
         *      List<PredictionData> GetDatabasePredictions(DateOnly a_date);
         *      DateOnly a_date -> Used in where clause of SQL query for a date
         * 
         * DESCRIPTION
         * 
         *      This function makes a select query to the SQL database table PredictionData.
         *      It only gets games and prediction info from the parameter date passed in.
         *      
         * RETURNS
         *     List<PredictionData>, list of games from a date with prediction info
         */
        public List<PredictionData> GetDatabasePredictions(DateOnly a_date)
        {
            List<PredictionData> dbPredictions = new List<PredictionData>();

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();

                string query = PredictionData.GetSelectQuery();

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {

                    cmd.Parameters.AddWithValue("@GameDate", a_date);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            /* rows are read into List of PredictionData objects */
                            dbPredictions.Add(new PredictionData(reader));
                        }
                    }
                }
            }

            return dbPredictions;
        }

        /* NAME
         * Database::UpdateEvalData(FullBoxScore a_game, int a_gameId)
         * SYNOPSIS
         *      FullBoxScore a_game -> FullBoxScore object with all the game data
         *      int a_gameId -> game ID number
         * 
         * DESCRIPTION
         * 
         *      This function gets the Home and Away team info from the FullBoxScore object,
         *      then calls GetTeamStats to get the team stats for each team.
         *      Then calls InsertGameData to insert the data into the EvalData table.
         *      
         * RETURNS
         *     Task, no return
         */
        private async Task UpdateEvalData(FullBoxScore a_game, int a_gameId)
        {

            if (a_game == null || a_game.Away == null || a_game.Home == null)
            {
                return;
            }
            
            string homeName = a_game.Home.Name ?? "";
            string awayName = a_game.Away.Name ?? "";
            int homeGoals = a_game.Home.Goals;
            int awayGoals = a_game.Away.Goals;
            DateOnly gameDate = new DateOnly(a_game.GameDate.Year, a_game.GameDate.Month, a_game.GameDate.Day);
            /* Gather game info from a_game, and get the team stats */
            TeamStats? homeStats = await GetTeamStats(homeName, a_IsHome: true, a_gameId, a_evaluating: true, gameDate);
            TeamStats? awayStats = await GetTeamStats(awayName, a_IsHome: false, a_gameId, a_evaluating: true, gameDate);
            if (homeStats == null || awayStats == null)
            {
                return;
            }

            /* Insert Game Data into the EvalData table */
            if (!InsertGameData(homeStats, awayStats, a_gameId, homeName, awayName, homeGoals, awayGoals, gameDate, true))
            {
                return;
            }

        }

        /* NAME
         * Database::InsertGameData()
         * SYNOPSIS
         * bool InsertGameData(TeamStats a_Home, TeamStats a_Away, int a_GameId, string a_HomeAbbrev, string a_AwayAbbrev, bool a_HomeWin);
         *      a_Home -> Home team's averages at the time of game
         *      a_Away -> Away team's averages at the time of game
         *      a_GameId -> game id number
         *      a_HomeAbbrev -> string name abbreviation
         *      a_AwayAbbrev -> string name abbreviation
         *      a_HomeWin -> true if home team won, false otherwise
         *      a_EvalData -> true if we are inserting into EvalData table, false if we are inserting into GameData table
         * 
         * DESCRIPTION
         * 
         *      This function makes the query to the SQL table GameData or EvalData to insert the Home and Away team's season
         *      averages and the result of the game.
         * RETURNS
         *     bool - True if rows were added, false if no rows added
         */
        private bool InsertGameData(TeamStats a_Home, TeamStats a_Away, int a_GameId, string a_HomeAbbrev, string a_AwayAbbrev, int a_homeGoals, int a_awayGoals, DateOnly a_GameDate, bool a_EvalData = false)
        {
            string tableName = a_EvalData ? "EvalData" : "GameData";
            string query = $@"
            INSERT INTO {tableName}(
                {GameData.GetTableInsertBody()}";
            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    GameData.AttachInsertParameters(cmd, a_Home, a_Away, a_GameId, a_HomeAbbrev, a_AwayAbbrev, a_homeGoals, a_awayGoals, a_GameDate);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }

        }
        /// <summary>
        /// Makes an SQL query to get all Full box scores from TeamBoxscore
        /// Used for the ML model
        /// </summary>
        /// <returns>List FullBoxscoreData: all game boxscores in TeamBoxscore table</returns>
        public List<FullBoxscoreData> LoadFullBoxscoreData()
        {
            List<FullBoxscoreData> fullBoxscoreDatas = new List<FullBoxscoreData>();

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(FullBoxscoreData.GetFullBoxscoreQuery(), conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            /* rows are read into List of FullBoxscoreData objects */
                            fullBoxscoreDatas.Add(new FullBoxscoreData(reader));
                        }
                    }
                }
            }
            return fullBoxscoreDatas;

        }

        /* NAME
         * Database::LoadGameData()
         * SYNOPSIS
         * List<GameData> LoadGameData();
         *      a_EvalData = false -> 
         *          When true, only data from 2024 is queried,
         *           otherwise, all data after 2020 is queried.
         *           Also, true when EvalData table is used, 
         *           false when GameData table is used.
         * 
         * DESCRIPTION
         * 
         *      This function makes the query to the SQL table GameData or EvalData to retrieve all rows.
         *      Rows contain each games result, and home and away team's season averages at the time of the game
         * RETURNS
         *     List of all GameData rows
         */
        public List<GameData> LoadGameData(bool a_EvalData = false)
        {
            List<GameData> gameDatas = new List<GameData>();
            string tableName = a_EvalData ? "EvalData" : "GameData";

            /* Prevent too much data being queried */
            string clause = a_EvalData ? "WHERE FLOOR(GameId / 1000000) = 2024" : "WHERE FLOOR(GameId / 1000000) > 2020";

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();

                string query = $@"
                SELECT 
                    GameId, HomeWin,

                    {GameData.TableColumnsList()},
                    HomeScore, AwayScore
                FROM {tableName}
                {clause};";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            /* rows are read into List of GameData objects */
                            gameDatas.Add(new GameData(reader));
                        }
                    }
                }
            }

            return gameDatas;
        }

        /* NAME
         * Database::GetGameDataRow()
         * SYNOPSIS
         * async Task<GameData> GetGameDataRow(int a_GameId, int a_StartYear);
         *      a_GameId -> int identification number for a game
         *      a_StartYear -> start year of season, used for game id matching
         *      a_EvalData -> true if we are retrieving from EvalData, false if we are retrieving from GameData 
         * 
         * DESCRIPTION
         * 
         *      This function makes the query to the SQL table GameData or EvalData to retrieve a single row.
         *      
         *      This function utilizes the game id argument to find a specific game and
         *      each team's season stats at the time of the game.
         *      
         *      If the game id is not found, we get the current averages from each team from GetTeamStats()
         * RETURNS
         *     Single GameData row
         */
        public async Task<GameData> GetGameDataRow(int a_GameId, bool a_EvalData = false)
        {
            string tableName = a_EvalData ? "EvalData" : "GameData";
            string query = $@"
                SELECT 
                    GameId, HomeWin,

                    {GameData.TableColumnsList()},
                    HomeScore, AwayScore
                FROM {tableName}
                WHERE GameId = @GameId;";

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GameId", a_GameId);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new GameData(reader);
                        }
                    }
                    
                }
            }
            return await GetMatchupStats(a_GameId);
        }

        /// <summary>
        /// This is used when a game has not started or finished, so the stats from the gameID are not available
        /// </summary>
        /// <param name="a_GameId"> Game ID number </param>
        /// <returns> GameData object containing two team's averages </returns>
        private async Task<GameData> GetMatchupStats(int a_GameId)
        {
            FullBoxScore? game = await m_Api.GetGameBoxscore(a_GameId);
            
            if (game == null)
            {
                return new GameData
                {
                    GameId = -1
                };
            }

            string homeName = game.Home.Name;
            string awayName = game.Away.Name;

            DateOnly gameDate = new DateOnly(game.GameDate.Year, game.GameDate.Month, game.GameDate.Day);

            /* Pulling current stats for each team */
            TeamStats? homeStats = await GetTeamStats(homeName, a_IsHome: true, a_GameId, a_evaluating: false, gameDate);
            TeamStats? awayStats = await GetTeamStats(awayName, a_IsHome: false, a_GameId, a_evaluating: false, gameDate);

            if (homeStats == null || awayStats == null)
            {
                return new GameData
                {
                    GameId = -1
                };
            }
            return new GameData(a_GameId, homeStats, awayStats, gameDate);
        }

        /* NAME
         * Database::GetTeamStats()
         * SYNOPSIS
         * async Task<TeamStats?> GetTeamStats(string teamAbbrev, int StartYear);
         *      a_teamAbbrev -> string name abbreviation
         *      a_IsHome -> true if this team is the home team, false if away
         *      a_CurrentId -> game id number
         *      a_evaluating -> true if we are including, false if excluding the current game
         *      a_GameDate -> date of the game
         * 
         * DESCRIPTION
         * 
         *      This function makes the query to the SQL table TeamBoxscore to get a team's season averages
         * RETURNS
         *     TeamStats - a team's season averages
         */
        private async Task<TeamStats?> GetTeamStats(string a_teamAbbrev, bool a_IsHome, int a_CurrentId, bool a_evaluating, DateOnly a_GameDate)
        {
            char teamType = a_IsHome ? '1' : '0';
            /* If we are evaluating a game, we don't want to include the current game in the stats */
            string EvalClause = a_evaluating ? $"AND GameId != {a_CurrentId.ToString()}" : "";

            /* Win percentage for last 10 games */
            float L10WinPctg = await GetLast10Stats(a_teamAbbrev, EvalClause, a_GameDate);

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(TeamStats.GetSeasonAvgQuery(teamType, EvalClause), conn))
                {
                    cmd.Parameters.AddWithValue("@TeamAbbrev", a_teamAbbrev);
                    cmd.Parameters.AddWithValue("@GameDate", a_GameDate);
                    
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            /* Create a new TeamStats object from the reader a teams stats from a date is returned */
                            return new TeamStats(reader, L10WinPctg);
                            
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Makes SQL query for a teams Last 10 games stats
        /// </summary>
        /// <param name="a_teamAbbrev"> Team name abbreviation </param>
        /// <param name="a_EvalClause"> determines if we are using the current game </param>
        /// <param name="a_GameDate"> Date of game </param>
        /// <returns> A team's win percentage in their last 10 games. </returns>
        private async Task<float> GetLast10Stats(string a_teamAbbrev, string a_EvalClause, DateOnly a_GameDate)
        {
            string query = $@"
                SELECT 
                    COUNT(*) AS GamesCount, 
                    SUM(CASE WHEN Win = 1 THEN 1 ELSE 0 END) AS Wins
                FROM (
                    SELECT TOP(10) Win
                    FROM TeamBoxscore
                    WHERE TeamAbbrev = @TeamAbbrev
                    AND GameDate < @GameDate
                    {a_EvalClause}
                    ORDER BY GameDate DESC
                ) AS LastGames;";

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                await conn.OpenAsync();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TeamAbbrev", a_teamAbbrev);
                    cmd.Parameters.AddWithValue("@GameDate", a_GameDate);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            int numGames = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                            int numWins = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                            /* Returns the win percentage for the last 10 games, 0 is returned if no games */
                            return numGames > 0 ? (float)numWins / numGames : 0f;
                        }
                    }
                }
            }
            return 0;
        }

        /// <summary>
        /// Returns the last date added into TeamBoxscore table
        /// </summary>
        /// <returns> DateTime? null if no date found, else closest game date to now </returns>
        private DateTime? GetLastGameDate()
        {
            string query = "SELECT MAX(GameDate) FROM TeamBoxscore;";

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();
                    return (result != DBNull.Value) ? (DateTime)result : null;
                }
            }
        }

        /* NAME
         * Database::InsertBoxscore()
         * SYNOPSIS
         * bool InsertBoxscore(Boxscore a_team, int a_GameId, bool a_IsHomeTeam, bool a_Win);
         *      a_team -> a team's stats from a game
         *      a_GameDate -> date of the game
         *      a_GameId -> game id number
         *      a_IsHomeTeam -> tells if this team was the home team in the game
         *      a_Win -> tells if the team won or loss
         * 
         * DESCRIPTION
         * 
         *      This function makes the query to the SQL table TeamBoxscore to insert a team's stats
         *      from a game
         * RETURNS
         *     True if rows were inserted, false otherwise
         */
        private bool InsertBoxscore(Boxscore a_team, DateTime a_GameDate, int a_GameId, bool a_IsHomeTeam, bool a_Win)
        {
            string query = TeamStats.GetInsertQuery();

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    TeamStats.AttachInsertParameters(cmd, a_team, a_GameDate, a_GameId, a_IsHomeTeam, a_Win);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        /// <summary>
        /// Checks if a gameId exists within the database table
        /// </summary>
        /// <param name="a_gameId"> Game ID number </param>
        /// <returns> True id a game is in TeamBoxscore, false if it is not. </returns>
        private bool GameIdExists(int a_gameId)
        {
            string query = "SELECT COUNT(*) FROM TeamBoxscore WHERE GameId = @GameId";

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GameId", a_gameId);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        /// <summary>
        /// Checks if a gameId exists within the database table PredictionData
        /// </summary>
        /// <param name="a_gameId"> Game ID number </param>
        /// <returns> True if game ID exists in the PredictionData table, false if it does not. </returns>
        private bool DbPredictionExists(int a_gameId)
        {
            string query = "SELECT COUNT(*) FROM PredictionData WHERE GameID = @GameId";

            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GameID", a_gameId);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        /// <summary>
        /// Checks if predictions were made for a date
        /// </summary>
        /// <param name="a_dateTime"> Date being checked for predictions </param>
        /// <param name="a_numGames"> Number of games expected on a date </param>
        /// <returns> True if all games for a date were predicted, false otherwise </returns>
        private bool PredictionsAlreadyMade(DateTime a_dateTime, int a_numGames)
        {
            string query = "SELECT COUNT(*) FROM PredictionData WHERE GameDate = @Date;";
            DateOnly dateOnly = new DateOnly(a_dateTime.Year, a_dateTime.Month, a_dateTime.Day);
            using (SqlConnection conn = new SqlConnection(m_DBHelper.GetConnString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Date", dateOnly);
                    int count = (int)cmd.ExecuteScalar();
                    return count == a_numGames;
                }
            }
        }
    }
}
