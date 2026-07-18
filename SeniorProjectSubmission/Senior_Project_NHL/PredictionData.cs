using Microsoft.Data.SqlClient;

namespace Senior_Project_NHL
{

    /// <summary>
    /// Used to Store and Retrieve predictions in the database
    /// </summary>
    public class PredictionData
    {
        public int GameId {  get; set; }

        public DateTime GameDate { get; set; }

        public bool HomeWinPrediction { get; set; }

        public float HomeWinProbability { get; set; }

        public float HomeWinScore { get; set; }

        public PredictionData() { }

        /// <summary>
        /// Constructor for creating a new PredictionData object
        /// reads data from the SqlDataReader
        /// </summary>
        /// <param name="a_reader"> SQL data return </param>
        public PredictionData(SqlDataReader a_reader)
        {
            GameId = a_reader.GetInt32(0);
            HomeWinPrediction = a_reader.GetBoolean(1);
            HomeWinProbability = (float)a_reader.GetDouble(2);
            HomeWinScore = (float)a_reader.GetDouble(3);
        }

        /// <summary>
        /// Creates the SQL table PredictionData if it does not exist
        /// </summary>
        /// <returns> string query </returns>
        public static string GetCreationQuery(){ return @"
            IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'PredictionData')
            CREATE TABLE PredictionData (

                GameID INT PRIMARY KEY,
                GameDate DATE,
                HomeWinPrediction BIT,
                HomeWinProbability FLOAT,
                HomeWinScore FLOAT
                        
            );"; }

        /// <summary>
        /// Inserts data into the PredictionData table
        /// </summary>
        /// <returns> string query </returns>
        public static string GetInsertQuery() { return @"
            INSERT INTO PredictionData(
                GameID,
                GameDate,
                HomeWinPrediction,
                HomeWinProbability,
                HomeWinScore
            ) VALUES (
                @GameID,
                @GameDate,
                @HomeWinPrediction,
                @HomeWinProbability,
                @HomeWinScore
            );"; }

        /// <summary>
        /// Selects data from the PredictionData table
        /// </summary>
        /// <returns> string query </returns>
        public static string GetSelectQuery() { return @"
            SELECT 
                GameID,
                HomeWinPrediction,
                HomeWinProbability,
                HomeWinScore
            FROM PredictionData
            WHERE GameDate = @GameDate;"; }

    }
}
