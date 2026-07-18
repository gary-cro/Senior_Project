using Microsoft.Data.SqlClient;
using Microsoft.ML.Data;
namespace Senior_Project_NHL
{
    /// <summary>
    /// This class is used to store the game data for a game.
    /// This class is use by the ML.NET model to predict the outcome of a game.
    /// </summary>
    public class GameData
    {
        [LoadColumn(0), NoColumn] public int GameId { get; set; }
        [LoadColumn(1)] public bool HomeWin { get; set; }
        [LoadColumn(2)] public float HomeAvgGoals { get; set; }
        [LoadColumn(3)] public float HomeAvgSog { get; set; }
        [LoadColumn(4)] public float HomeGiveawaysAvg {  get; set; }
        [LoadColumn(5)] public float HomeTakeawaysAvg {  get; set; }
        [LoadColumn(6)] public float HomePowerPlayPctg { get; set; }
        [LoadColumn(7)] public float HomePimsAvg { get; set; }
        [LoadColumn(8)] public float HomeHitsAvg { get; set; }
        [LoadColumn(9)] public float HomeBlocksAvg { get; set; }
        [LoadColumn(10)] public float HomeGAAvg { get; set; }
        [LoadColumn(11)] public float HomeSVPctg { get; set; }
        [LoadColumn(12)] public float HomeFaceoffPctg { get; set; }
        [LoadColumn(13)] public float HomeHDSFA { get; set; }
        [LoadColumn(14)] public float HomeMDSFA { get; set; }
        [LoadColumn(15)] public float HomeLRSFA { get; set; }
        [LoadColumn(16)] public float HomeLDSFA { get; set; }
        [LoadColumn(17)] public float HomeHDGFA { get; set; }
        [LoadColumn(18)] public float HomeMDGFA { get; set; }
        [LoadColumn(19)] public float HomeLRGFA { get; set; }
        [LoadColumn(20)] public float HomeLDGFA { get; set; }
        [LoadColumn(21)] public float HomeHDSAA { get; set; }
        [LoadColumn(22)] public float HomeMDSAA { get; set; }
        [LoadColumn(23)] public float HomeLRSAA { get; set; }
        [LoadColumn(24)] public float HomeLDSAA { get; set; }
        [LoadColumn(25)] public float HomeHDGAA { get; set; }
        [LoadColumn(26)] public float HomeMDGAA { get; set; }
        [LoadColumn(27)] public float HomeLRGAA { get; set; }
        [LoadColumn(28)] public float HomeLDGAA { get; set; }
        [LoadColumn(29)] public float HomeWinPctg { get; set; }
        [LoadColumn(30)] public float HomeL10WinPctg { get; set; }

        [LoadColumn(31)] public float AwayAvgGoals { get; set; }
        [LoadColumn(32)] public float AwayAvgSog { get; set; }
        [LoadColumn(33)] public float AwayGiveawaysAvg { get; set; }
        [LoadColumn(34)] public float AwayTakeawaysAvg { get; set; }
        [LoadColumn(35)] public float AwayPowerPlayPctg { get; set; }
        [LoadColumn(36)] public float AwayPimsAvg { get; set; }
        [LoadColumn(37)] public float AwayHitsAvg { get; set; }
        [LoadColumn(38)] public float AwayBlocksAvg { get; set; }
        [LoadColumn(39)] public float AwayGAAvg { get; set; }
        [LoadColumn(40)] public float AwaySVPctg { get; set; }
        [LoadColumn(41)] public float AwayFaceoffPctg { get; set; }
        [LoadColumn(42)] public float AwayHDSFA { get; set; }
        [LoadColumn(43)] public float AwayMDSFA { get; set; }
        [LoadColumn(44)] public float AwayLRSFA { get; set; }
        [LoadColumn(45)] public float AwayLDSFA { get; set; }
        [LoadColumn(46)] public float AwayHDGFA { get; set; }
        [LoadColumn(47)] public float AwayMDGFA { get; set; }
        [LoadColumn(48)] public float AwayLRGFA { get; set; }
        [LoadColumn(49)] public float AwayLDGFA { get; set; }
        [LoadColumn(50)] public float AwayHDSAA { get; set; }
        [LoadColumn(51)] public float AwayMDSAA { get; set; }
        [LoadColumn(52)] public float AwayLRSAA { get; set; }
        [LoadColumn(53)] public float AwayLDSAA { get; set; }
        [LoadColumn(54)] public float AwayHDGAA { get; set; }
        [LoadColumn(55)] public float AwayMDGAA { get; set; }
        [LoadColumn(56)] public float AwayLRGAA { get; set; }
        [LoadColumn(57)] public float AwayLDGAA { get; set; }
        [LoadColumn(58)] public float AwayWinPctg { get; set; }
        [LoadColumn(59)] public float AwayL10WinPctg { get; set; }
        [LoadColumn(60)] public float HomeAsHomeWPctg { get; set; }
        [LoadColumn(61)] public float AwayAsAwayWPctg { get; set; }
        [LoadColumn(62)] public float HomePPGAvg { get; set; }
        [LoadColumn(63)] public float AwayPPGAvg { get; set; }
        [LoadColumn(64)] public float HomeSHGAvg { get; set; }
        [LoadColumn(65)] public float AwaySHGAvg { get; set; }
        [LoadColumn(66)] public float HomePKAvg { get; set; }
        [LoadColumn(67)] public float AwayPKAvg { get; set; }

        [LoadColumn(68)] public float HomeScore {  get; set; }
        [LoadColumn(69)] public float AwayScore { get; set; }

        [LoadColumn(70)] public float HomeWinFeature { get; set; }
        [LoadColumn(71)] public float AwayWinFeature { get; set; }

        [LoadColumn(72), NoColumn] public DateOnly GameDate {  get; set; } = new DateOnly();

        /// <summary>
        /// Returns the SQL create table statement for the game data
        /// </summary>
        /// <returns> string query </returns>
        public static string TableCreationColumns()
        {
            return @"GameId INT PRIMARY KEY, HomeWin BIT, HomeScore DECIMAL(5,2), AwayScore DECIMAL(5,2),
                        
                        HomeTeamAbbrev NVARCHAR(10) NOT NULL, AwayTeamAbbrev NVARCHAR(10) NOT NULL,

                        HomeGFA DECIMAL(5,2),
                        HomeSOGA DECIMAL(5,2),
                        HomeGiveawaysA DECIMAL (5,2),
                        HomeTakeawaysA DECIMAL (5,2),
                        HomePowerPlayPctgA DECIMAL(5,2),
                        HomePimsAvg DECIMAL(5,2),
                        HomeHitsAvg DECIMAL(5,2),
                        HomeBlocksAvg DECIMAL(5,2),
                        HomeGAA DECIMAL(5,2),
                        HomeSVPctg DECIMAL (5,2),
                        HomeFaceoffPctg DECIMAL(5,2),
                        HomeHDSFA DECIMAL(5,2), HomeMDSFA DECIMAL(5,2), HomeLRSFA DECIMAL(5,2), HomeLDSFA DECIMAL(5,2),
                        HomeHDGFA DECIMAL(5,2), HomeMDGFA DECIMAL(5,2), HomeLRGFA DECIMAL(5,2), HomeLDGFA DECIMAL(5,2),
                        HomeHDSAA DECIMAL(5,2), HomeMDSAA DECIMAL(5,2), HomeLRSAA DECIMAL(5,2), HomeLDSAA DECIMAL(5,2),
                        HomeHDGAA DECIMAL(5,2), HomeMDGAA DECIMAL(5,2), HomeLRGAA DECIMAL(5,2), HomeLDGAA DECIMAL(5,2),
                        HomeWinPctg DECIMAL(5,2), HomeL10WinPctg DECIMAL(5,2), HomeAsHomeWPctg DECIMAL(5,2),

                        AwayGFA DECIMAL(5,2),
                        AwaySOGA DECIMAL(5,2),
                        AwayGiveawaysA DECIMAL (5,2),
                        AwayTakeawaysA DECIMAL (5,2),
                        AwayPowerPlayPctgA DECIMAL(5,2),
                        AwayPimsAvg DECIMAL(5,2),
                        AwayHitsAvg DECIMAL(5,2),
                        AwayBlocksAvg DECIMAL(5,2),
                        AwayGAA DECIMAL(5,2),
                        AwaySVPctg DECIMAL (5,2),
                        AwayFaceoffPctg DECIMAL(5,2),
                        AwayHDSFA DECIMAL(5,2), AwayMDSFA DECIMAL(5,2), AwayLRSFA DECIMAL(5,2), AwayLDSFA DECIMAL(5,2),
                        AwayHDGFA DECIMAL(5,2), AwayMDGFA DECIMAL(5,2), AwayLRGFA DECIMAL(5,2), AwayLDGFA DECIMAL(5,2),
                        AwayHDSAA DECIMAL(5,2), AwayMDSAA DECIMAL(5,2), AwayLRSAA DECIMAL(5,2), AwayLDSAA DECIMAL(5,2),
                        AwayHDGAA DECIMAL(5,2), AwayMDGAA DECIMAL(5,2), AwayLRGAA DECIMAL(5,2), AwayLDGAA DECIMAL(5,2),
                        AwayWinPctg DECIMAL(5,2), AwayL10WinPctg DECIMAL(5,2), AwayAsAwayWPctg DECIMAL(5,2),

                        HomePPGAvg DECIMAL(5,2),
                        AwayPPGAvg DECIMAL(5,2),

                        HomeSHGAvg DECIMAL(5,2),
                        AwaySHGAvg DECIMAL(5,2),

                        HomePKAvg DECIMAL(5,2),
                        AwayPKAvg DECIMAL(5,2),
                        GameDate DATE";
        }

        /// <summary>
        /// Returns the list of columns for the game data table
        /// </summary>
        /// <returns> string columns </returns>
        public static string TableColumnsList()
        {
            return @"HomeGFA, HomeSOGA, HomeGiveawaysA, HomeTakeawaysA, HomePowerPlayPctgA,
                HomePimsAvg, HomeHitsAvg, HomeBlocksAvg, HomeGAA,
                HomeSVPctg, HomeFaceoffPctg,
                HomeHDSFA, HomeMDSFA, HomeLRSFA, HomeLDSFA,
                HomeHDGFA, HomeMDGFA, HomeLRGFA, HomeLDGFA,
                HomeHDSAA, HomeMDSAA, HomeLRSAA, HomeLDSAA,
                HomeHDGAA, HomeMDGAA, HomeLRGAA, HomeLDGAA, 
                HomeWinPctg, HomeL10WinPctg, HomeAsHomeWPctg,

                AwayGFA, AwaySOGA, AwayGiveawaysA, AwayTakeawaysA, AwayPowerPlayPctgA,
                AwayPimsAvg, AwayHitsAvg, AwayBlocksAvg, AwayGAA,
                AwaySVPctg, AwayFaceoffPctg,
                AwayHDSFA, AwayMDSFA, AwayLRSFA, AwayLDSFA,
                AwayHDGFA, AwayMDGFA, AwayLRGFA, AwayLDGFA, 
                AwayHDSAA, AwayMDSAA, AwayLRSAA, AwayLDSAA,
                AwayHDGAA, AwayMDGAA, AwayLRGAA, AwayLDGAA,
                AwayWinPctg, AwayL10WinPctg, AwayAsAwayWPctg,

                HomePPGAvg, AwayPPGAvg,
                HomeSHGAvg, AwaySHGAvg,
                HomePKAvg, AwayPKAvg, GameDate";
        }

        /// <summary>
        /// Returns the SQL insert statement for the game data
        /// </summary>
        /// <returns> string query </returns>
        public static string GetTableInsertBody() { return @$"
                GameId, HomeWin,
                HomeTeamAbbrev, AwayTeamAbbrev,
                HomeScore, AwayScore,

                {TableColumnsList()}
            ) VALUES (
                @GameId, @HomeWin,
                @HomeTeamAbbrev, @AwayTeamAbbrev,
                @HomeScore, @AwayScore,

                @HomeGFA, @HomeSOGA, @HomeGiveawaysA, @HomeTakeawaysA, @HomePowerPlayPctgA,
                @HomePimsAvg, @HomeHitsAvg, @HomeBlocksAvg, @HomeGAA,
                @HomeSVPctg, @HomeFaceoffPctg,
                @HomeHDSFA, @HomeMDSFA, @HomeLRSFA, @HomeLDSFA,
                @HomeHDGFA, @HomeMDGFA, @HomeLRGFA, @HomeLDGFA,
                @HomeHDSAA, @HomeMDSAA, @HomeLRSAA, @HomeLDSAA,
                @HomeHDGAA, @HomeMDGAA, @HomeLRGAA, @HomeLDGAA, 
                @HomeWinPctg, @HomeL10WinPctg, @HomeAsHomeWPctg,

                @AwayGFA, @AwaySOGA, @AwayGiveawaysA, @AwayTakeawaysA, @AwayPowerPlayPctgA,
                @AwayPimsAvg, @AwayHitsAvg, @AwayBlocksAvg, @AwayGAA,
                @AwaySVPctg, @AwayFaceoffPctg,
                @AwayHDSFA, @AwayMDSFA, @AwayLRSFA, @AwayLDSFA,
                @AwayHDGFA, @AwayMDGFA, @AwayLRGFA, @AwayLDGFA, 
                @AwayHDSAA, @AwayMDSAA, @AwayLRSAA, @AwayLDSAA,
                @AwayHDGAA, @AwayMDGAA, @AwayLRGAA, @AwayLDGAA,
                @AwayWinPctg, @AwayL10WinPctg, @AwayAsAwayWPctg,

                @HomePPGAvg, @AwayPPGAvg,
                @HomeSHGAvg, @AwaySHGAvg,
                @HomePKAvg, @AwayPKAvg, @GameDate
            );"; }

        /// <summary>
        /// Attaches the parameters to the command for the insert statement
        /// </summary>
        /// <param name="a_cmd"> SQL command </param>
        /// <param name="a_Home"> Home team last 41 game stats </param>
        /// <param name="a_Away"> Away team last 41 game stats </param>
        /// <param name="a_GameId"> Game ID number </param>
        /// <param name="a_HomeAbbrev"> Home team name abbreviation </param>
        /// <param name="a_AwayAbbrev"> Away team name abbreviation </param>
        /// <param name="a_homeGoals"> home team goals </param>
        /// <param name="a_awayGoals"> away team goals </param>
        /// <param name="a_GameDate"> date of a game </param>
        public static void AttachInsertParameters(SqlCommand a_cmd, TeamStats a_Home, TeamStats a_Away, int a_GameId, string a_HomeAbbrev, string a_AwayAbbrev, int a_homeGoals, int a_awayGoals, DateOnly a_GameDate)
        {
            a_cmd.Parameters.AddWithValue("@GameId", a_GameId);
            a_cmd.Parameters.AddWithValue("@HomeWin", a_homeGoals > a_awayGoals);
            a_cmd.Parameters.AddWithValue("@HomeTeamAbbrev", a_HomeAbbrev);
            a_cmd.Parameters.AddWithValue("@AwayTeamAbbrev", a_AwayAbbrev);
            a_cmd.Parameters.AddWithValue("@HomeScore", a_homeGoals);
            a_cmd.Parameters.AddWithValue("@AwayScore", a_awayGoals);

            a_cmd.Parameters.AddWithValue("@HomeGFA", a_Home.AvgGoals);
            a_cmd.Parameters.AddWithValue("@HomeSOGA", a_Home.AvgSog);
            a_cmd.Parameters.AddWithValue("@HomeGiveawaysA", a_Home.AvgGiveaways);
            a_cmd.Parameters.AddWithValue("@HomeTakeawaysA", a_Home.AvgTakeaways);
            a_cmd.Parameters.AddWithValue("@HomePowerPlayPctgA", a_Home.AvgPowerPlayPctg);
            a_cmd.Parameters.AddWithValue("@HomePimsAvg", a_Home.AvgPims);
            a_cmd.Parameters.AddWithValue("@HomeHitsAvg", a_Home.AvgHits);
            a_cmd.Parameters.AddWithValue("@HomeBlocksAvg", a_Home.AvgBlocks);
            a_cmd.Parameters.AddWithValue("@HomeGAA", a_Home.AvgGA);
            a_cmd.Parameters.AddWithValue("@HomeSVPctg", a_Home.SVPctg);
            a_cmd.Parameters.AddWithValue("@HomeFaceoffPctg", a_Home.FaceoffPctg);
            a_cmd.Parameters.AddWithValue("@HomeHDSFA", a_Home.HDSFA);
            a_cmd.Parameters.AddWithValue("@HomeMDSFA", a_Home.MDSFA);
            a_cmd.Parameters.AddWithValue("@HomeLRSFA", a_Home.LRSFA);
            a_cmd.Parameters.AddWithValue("@HomeLDSFA", a_Home.LDSFA);
            a_cmd.Parameters.AddWithValue("@HomeHDGFA", a_Home.HDGFA);
            a_cmd.Parameters.AddWithValue("@HomeMDGFA", a_Home.MDGFA);
            a_cmd.Parameters.AddWithValue("@HomeLRGFA", a_Home.LRGFA);
            a_cmd.Parameters.AddWithValue("@HomeLDGFA", a_Home.LDGFA);
            a_cmd.Parameters.AddWithValue("@HomeHDSAA", a_Home.HDSAA);
            a_cmd.Parameters.AddWithValue("@HomeMDSAA", a_Home.MDSAA);
            a_cmd.Parameters.AddWithValue("@HomeLRSAA", a_Home.LRSAA);
            a_cmd.Parameters.AddWithValue("@HomeLDSAA", a_Home.LDSAA);
            a_cmd.Parameters.AddWithValue("@HomeHDGAA", a_Home.HDGAA);
            a_cmd.Parameters.AddWithValue("@HomeMDGAA", a_Home.MDGAA);
            a_cmd.Parameters.AddWithValue("@HomeLRGAA", a_Home.LRGAA);
            a_cmd.Parameters.AddWithValue("@HomeLDGAA", a_Home.LDGAA);
            a_cmd.Parameters.AddWithValue("@HomeWinPctg", a_Home.WinPercentage);
            a_cmd.Parameters.AddWithValue("@HomeL10WinPctg", a_Home.L10WinPctg);
            a_cmd.Parameters.AddWithValue("@HomeAsHomeWPctg", a_Home.WPctgAsType);

            a_cmd.Parameters.AddWithValue("@AwayGFA", a_Away.AvgGoals);
            a_cmd.Parameters.AddWithValue("@AwaySOGA", a_Away.AvgSog);
            a_cmd.Parameters.AddWithValue("@AwayGiveawaysA", a_Away.AvgGiveaways);
            a_cmd.Parameters.AddWithValue("@AwayTakeawaysA", a_Away.AvgTakeaways);
            a_cmd.Parameters.AddWithValue("@AwayPowerPlayPctgA", a_Away.AvgPowerPlayPctg);
            a_cmd.Parameters.AddWithValue("@AwayPimsAvg", a_Away.AvgPims);
            a_cmd.Parameters.AddWithValue("@AwayHitsAvg", a_Away.AvgHits);
            a_cmd.Parameters.AddWithValue("@AwayBlocksAvg", a_Away.AvgBlocks);
            a_cmd.Parameters.AddWithValue("@AwayGAA", a_Away.AvgGA);
            a_cmd.Parameters.AddWithValue("@AwaySVPctg", a_Away.SVPctg);
            a_cmd.Parameters.AddWithValue("@AwayFaceoffPctg", a_Away.FaceoffPctg);
            a_cmd.Parameters.AddWithValue("@AwayHDSFA", a_Away.HDSFA);
            a_cmd.Parameters.AddWithValue("@AwayMDSFA", a_Away.MDSFA);
            a_cmd.Parameters.AddWithValue("@AwayLRSFA", a_Away.LRSFA);
            a_cmd.Parameters.AddWithValue("@AwayLDSFA", a_Away.LDSFA);
            a_cmd.Parameters.AddWithValue("@AwayHDGFA", a_Away.HDGFA);
            a_cmd.Parameters.AddWithValue("@AwayMDGFA", a_Away.MDGFA);
            a_cmd.Parameters.AddWithValue("@AwayLRGFA", a_Away.LRGFA);
            a_cmd.Parameters.AddWithValue("@AwayLDGFA", a_Away.LDGFA);
            a_cmd.Parameters.AddWithValue("@AwayHDSAA", a_Away.HDSAA);
            a_cmd.Parameters.AddWithValue("@AwayMDSAA", a_Away.MDSAA);
            a_cmd.Parameters.AddWithValue("@AwayLRSAA", a_Away.LRSAA);
            a_cmd.Parameters.AddWithValue("@AwayLDSAA", a_Away.LDSAA);
            a_cmd.Parameters.AddWithValue("@AwayHDGAA", a_Away.HDGAA);
            a_cmd.Parameters.AddWithValue("@AwayMDGAA", a_Away.MDGAA);
            a_cmd.Parameters.AddWithValue("@AwayLRGAA", a_Away.LRGAA);
            a_cmd.Parameters.AddWithValue("@AwayLDGAA", a_Away.LDGAA);
            a_cmd.Parameters.AddWithValue("@AwayWinPctg", a_Away.WinPercentage);
            a_cmd.Parameters.AddWithValue("@AwayL10WinPctg", a_Away.L10WinPctg);
            a_cmd.Parameters.AddWithValue("@AwayAsAwayWPctg", a_Away.WPctgAsType);

            a_cmd.Parameters.AddWithValue("@HomePPGAvg", a_Home.AvgPPG);
            a_cmd.Parameters.AddWithValue("@AwayPPGAvg", a_Away.AvgPPG);
            a_cmd.Parameters.AddWithValue("@HomeSHGAvg", a_Home.AvgSHG);
            a_cmd.Parameters.AddWithValue("@AwaySHGAvg", a_Away.AvgSHG);
            a_cmd.Parameters.AddWithValue("@HomePKAvg", a_Home.PKAvg);
            a_cmd.Parameters.AddWithValue("@AwayPKAvg", a_Away.PKAvg);
            a_cmd.Parameters.AddWithValue("@GameDate", a_GameDate);

        }
        public GameData(){}

        /// <summary>
        /// Receives a SqlDataReader and reads the data into the class
        /// </summary>
        /// <param name="a_reader"> Data returned from SQL query </param>
        public GameData(SqlDataReader a_reader)
        {

            GameId = a_reader.GetInt32(0);
            HomeWin = a_reader.GetBoolean(1);

            HomeAvgGoals = (float)a_reader.GetDecimal(2);
            HomeAvgSog = (float)a_reader.GetDecimal(3);
            HomeGiveawaysAvg = (float)a_reader.GetDecimal(4);
            HomeTakeawaysAvg = (float)a_reader.GetDecimal(5);
            HomePowerPlayPctg = (float)a_reader.GetDecimal(6);
            HomePimsAvg = (float)a_reader.GetDecimal(7);
            HomeHitsAvg = (float)a_reader.GetDecimal(8);
            HomeBlocksAvg = (float)a_reader.GetDecimal(9);
            HomeGAAvg = (float)a_reader.GetDecimal(10);
            HomeSVPctg = (float)a_reader.GetDecimal(11);
            HomeFaceoffPctg = (float)a_reader.GetDecimal(12);
            HomeHDSFA = (float)a_reader.GetDecimal(13);
            HomeMDSFA = (float)a_reader.GetDecimal(14);
            HomeLRSFA = (float)a_reader.GetDecimal(15);
            HomeLDSFA = (float)a_reader.GetDecimal(16);
            HomeHDGFA = (float)a_reader.GetDecimal(17);
            HomeMDGFA = (float)a_reader.GetDecimal(18);
            HomeLRGFA = (float)a_reader.GetDecimal(19);
            HomeLDGFA = (float)a_reader.GetDecimal(20);
            HomeHDSAA = (float)a_reader.GetDecimal(21);
            HomeMDSAA = (float)a_reader.GetDecimal(22);
            HomeLRSAA = (float)a_reader.GetDecimal(23);
            HomeLDSAA = (float)a_reader.GetDecimal(24);
            HomeHDGAA = (float)a_reader.GetDecimal(25);
            HomeMDGAA = (float)a_reader.GetDecimal(26);
            HomeLRGAA = (float)a_reader.GetDecimal(27);
            HomeLDGAA = (float)a_reader.GetDecimal(28);
            HomeWinPctg = (float)a_reader.GetDecimal(29);
            HomeL10WinPctg = (float)a_reader.GetDecimal(30);
            HomeAsHomeWPctg = (float)a_reader.GetDecimal(31);

            AwayAvgGoals = (float)a_reader.GetDecimal(32);
            AwayAvgSog = (float)a_reader.GetDecimal(33);
            AwayGiveawaysAvg = (float)a_reader.GetDecimal(34);
            AwayTakeawaysAvg = (float)a_reader.GetDecimal(35);
            AwayPowerPlayPctg = (float)a_reader.GetDecimal(36);
            AwayPimsAvg = (float)a_reader.GetDecimal(37);
            AwayHitsAvg = (float)a_reader.GetDecimal(38);
            AwayBlocksAvg = (float)a_reader.GetDecimal(39);
            AwayGAAvg = (float)a_reader.GetDecimal(40);
            AwaySVPctg = (float)a_reader.GetDecimal(41);
            AwayFaceoffPctg = (float)a_reader.GetDecimal(42);
            AwayHDSFA = (float)a_reader.GetDecimal(43);
            AwayMDSFA = (float)a_reader.GetDecimal(44);
            AwayLRSFA = (float)a_reader.GetDecimal(45);
            AwayLDSFA = (float)a_reader.GetDecimal(46);
            AwayHDGFA = (float)a_reader.GetDecimal(47);
            AwayMDGFA = (float)a_reader.GetDecimal(48);
            AwayLRGFA = (float)a_reader.GetDecimal(49);
            AwayLDGFA = (float)a_reader.GetDecimal(50);
            AwayHDSAA = (float)a_reader.GetDecimal(51);
            AwayMDSAA = (float)a_reader.GetDecimal(52);
            AwayLRSAA = (float)a_reader.GetDecimal(53);
            AwayLDSAA = (float)a_reader.GetDecimal(54);
            AwayHDGAA = (float)a_reader.GetDecimal(55);
            AwayMDGAA = (float)a_reader.GetDecimal(56);
            AwayLRGAA = (float)a_reader.GetDecimal(57);
            AwayLDGAA = (float)a_reader.GetDecimal(58);
            AwayWinPctg = (float)a_reader.GetDecimal(59);
            AwayL10WinPctg = (float)a_reader.GetDecimal(60);
            AwayAsAwayWPctg = (float)a_reader.GetDecimal(61);

            HomePPGAvg = (float)a_reader.GetDecimal(62);
            AwayPPGAvg = (float)a_reader.GetDecimal(63);
            HomeSHGAvg = (float)a_reader.GetDecimal(64);
            AwaySHGAvg = (float)a_reader.GetDecimal(65);
            HomePKAvg = (float)a_reader.GetDecimal(66);
            AwayPKAvg = (float)a_reader.GetDecimal(67);
            DateTime temp = a_reader.GetDateTime(68);
            HomeScore = (float)a_reader.GetDecimal(69);
            AwayScore = (float)a_reader.GetDecimal(70);
            HomeWinFeature = HomeScore > AwayScore ? 1.0f : 0.0f;
            AwayWinFeature = AwayScore > HomeScore ? 1.0f : 0.0f;
            
            GameDate = new DateOnly(temp.Year, temp.Month, temp.Day);

        }

        /// <summary>
        /// Parameterized constructor to create a GameData object from the given TeamStats and game date
        /// </summary>
        /// <param name="a_GameId"> game ID number </param>
        /// <param name="a_homeStats"> home team past 41 game stats </param>
        /// <param name="a_awayStats"> away team past 41 game stats </param>
        /// <param name="a_gameDate"> date of a game </param>
        public GameData(int a_GameId, TeamStats a_homeStats, TeamStats a_awayStats, DateOnly a_gameDate)
        {
            GameId = a_GameId;

            HomeAvgGoals = (float)a_homeStats.AvgGoals;
            HomeAvgSog = (float)a_homeStats.AvgSog;
            HomeGiveawaysAvg = (float)a_homeStats.AvgGiveaways;
            HomeTakeawaysAvg = (float)a_homeStats.AvgTakeaways;
            HomePowerPlayPctg = (float)a_homeStats.AvgPowerPlayPctg;
            HomePimsAvg = (float)a_homeStats.AvgPims;
            HomeHitsAvg = (float)a_homeStats.AvgHits;
            HomeBlocksAvg = (float)a_homeStats.AvgBlocks;
            HomeGAAvg = (float)a_homeStats.AvgGA;
            HomeSVPctg = (float)a_homeStats.SVPctg;
            HomeFaceoffPctg = (float)a_homeStats.FaceoffPctg;
            HomeHDSFA = (float)a_homeStats.HDSFA;
            HomeMDSFA = (float)a_homeStats.MDSFA;
            HomeLRSFA = (float)a_homeStats.LRSFA;
            HomeLDSFA = (float)a_homeStats.LDSFA;
            HomeHDGFA = (float)a_homeStats.HDGFA;
            HomeMDGFA = (float)a_homeStats.MDGFA;
            HomeLRGFA = (float)a_homeStats.LRGFA;
            HomeLDGFA = (float)a_homeStats.LDGFA;
            HomeHDSAA = (float)a_homeStats.HDSAA;
            HomeMDSAA = (float)a_homeStats.MDSAA;
            HomeLRSAA = (float)a_homeStats.LRSAA;
            HomeLDSAA = (float)a_homeStats.LDSAA;
            HomeHDGAA = (float)a_homeStats.HDGAA;
            HomeMDGAA = (float)a_homeStats.MDGAA;
            HomeLRGAA = (float)a_homeStats.LRGAA;
            HomeLDGAA = (float)a_homeStats.LDGAA;
            HomeWinPctg = (float)a_homeStats.WinPercentage;
            HomeL10WinPctg = (float)a_homeStats.L10WinPctg;
            HomeAsHomeWPctg = (float)a_homeStats.WPctgAsType;
            HomePPGAvg = (float)a_homeStats.AvgPPG;
            HomeSHGAvg = (float)a_homeStats.AvgSHG;
            HomePKAvg = (float)a_homeStats.PKAvg;

            AwayAvgGoals = (float)a_awayStats.AvgGoals;
            AwayAvgSog = (float)a_awayStats.AvgSog;
            AwayGiveawaysAvg = (float)a_awayStats.AvgGiveaways;
            AwayTakeawaysAvg = (float)a_awayStats.AvgTakeaways;
            AwayPowerPlayPctg = (float)a_awayStats.AvgPowerPlayPctg;
            AwayPimsAvg = (float)a_awayStats.AvgPims;
            AwayHitsAvg = (float)a_awayStats.AvgHits;
            AwayBlocksAvg = (float)a_awayStats.AvgBlocks;
            AwayGAAvg = (float)a_awayStats.AvgGA;
            AwaySVPctg = (float)a_awayStats.SVPctg;
            AwayFaceoffPctg = (float)a_awayStats.FaceoffPctg;
            AwayHDSFA = (float)a_awayStats.HDSFA;
            AwayMDSFA = (float)a_awayStats.MDSFA;
            AwayLRSFA = (float)a_awayStats.LRSFA;
            AwayLDSFA = (float)a_awayStats.LDSFA;
            AwayHDGFA = (float)a_awayStats.HDGFA;
            AwayMDGFA = (float)a_awayStats.MDGFA;
            AwayLRGFA = (float)a_awayStats.LRGFA;
            AwayLDGFA = (float)a_awayStats.LDGFA;
            AwayHDSAA = (float)a_awayStats.HDSAA;
            AwayMDSAA = (float)a_awayStats.MDSAA;
            AwayLRSAA = (float)a_awayStats.LRSAA;
            AwayLDSAA = (float)a_awayStats.LDSAA;
            AwayHDGAA = (float)a_awayStats.HDGAA;
            AwayMDGAA = (float)a_awayStats.MDGAA;
            AwayLRGAA = (float)a_awayStats.LRGAA;
            AwayLDGAA = (float)a_awayStats.LDGAA;
            AwayWinPctg = (float)a_awayStats.WinPercentage;
            AwayL10WinPctg = (float)a_awayStats.L10WinPctg;
            AwayAsAwayWPctg = (float)a_awayStats.WPctgAsType;
            AwayPPGAvg = (float)a_awayStats.AvgPPG;
            AwaySHGAvg = (float)a_awayStats.AvgSHG;
            AwayPKAvg = (float)a_awayStats.PKAvg;
            this.GameDate = a_gameDate;
        }

    }

    /// <summary>
    /// Individual team stats for a 41 game stretch ("half-season")
    /// </summary>
    public class TeamStats
    {
        public int GamesPlayed { get; set; }
        public float AvgGoals { get; set; }
        public float AvgSog { get; set; }
        public float AvgGiveaways { get; set; } 
        public float AvgTakeaways { get; set; }
        public float AvgPowerPlayPctg { get; set; }
        public float PKAvg {  get; set; }
        public float AvgPims { get; set; }
        public float AvgHits { get; set; }
        public float AvgBlocks { get; set; }
        public float AvgGA { get; set; }
        public float SVPctg { get; set; }
        public float FaceoffPctg { get; set; }
        public float AvgPPG { get; set; }
        public float AvgSHG { get; set; }
        public float HDSFA {  get; set; }
        public float MDSFA { get; set; }
        public float LRSFA { get; set; }
        public float LDSFA { get; set; }
        public float HDGFA { get; set; }
        public float MDGFA { get; set; }
        public float LRGFA { get; set; }
        public float LDGFA { get; set; }
        public float HDSAA { get; set; }
        public float MDSAA { get; set; }
        public float LRSAA { get; set; }
        public float LDSAA { get; set; }
        public float HDGAA { get; set; }
        public float MDGAA { get; set; }
        public float LRGAA { get; set; }
        public float LDGAA { get; set; }
        public float WinPercentage { get; set; }
        public float L10WinPctg { get; set; }
        public float WPctgAsType { get; set; }

        /// <summary>
        /// SQL query to get the last 41 game average stats for a team
        /// </summary>
        /// <param name="a_teamType"> indicates if team is home or away </param>
        /// <param name="a_evalClause"> If it is not empty, it excludes the current game </param>
        /// <returns> string query </returns>
        public static string GetSeasonAvgQuery(char a_teamType, string a_evalClause) { return $@"
                     SELECT 
                        COUNT(*) AS Games_Played, 
                        COALESCE(CAST(SUM(CASE WHEN Win = 1 THEN 1 ELSE 0 END) AS FLOAT) / NULLIF(COUNT(*), 0), 0) AS WinPctg,
                        AVG(Goals) AS AvgGoals, 
                        AVG(Sog) AS AvgSog,
                        AVG(Giveaways) AS AvgGiveaways,
                        AVG(Takeaways) AS AvgTakeaways,                    
                        AVG(PowerPlayPctg) AS AvgPowerPlayPctg, 
                        AVG(Pims) AS AvgPims, 
                        AVG(Hits) AS AvgHits, 
                        AVG(Blocks) AS AvgBlocks, 
                        AVG(GA) AS AvgGA,
                        COALESCE(CAST((SUM(SogA) - SUM(GA)) AS FLOAT) / NULLIF(SUM(SogA), 0), 0) AS SavePctg,
                        COALESCE(CAST(SUM(FaceoffWins) AS FLOAT) / NULLIF(SUM(FaceoffTotal), 0), 0) AS FaceoffWinPctg,
                        AVG(PPGs) AS AvgPPGs, AVG(SHGs) AS AvgSHGs, 
                        AVG(HDSF) AS AvgHDSF, AVG(MDSF) AS AvgMDSF, AVG(LRSF) AS AvgLRSF, AVG(LDSF) AS AvgLDSF,
                        AVG(HDGF) AS AvgHDGF, AVG(MDGF) AS AvgMDGF, AVG(LRGF) AS AvgLRGF, AVG(LDGF) AS AvgLDGF,
                        AVG(HDSA) AS AvgHDSA, AVG(MDSA) AS AvgMDSA, AVG(LRSA) AS AvgLRSA, AVG(LDSA) AS AvgLDSA,
                        AVG(HDGA) AS AvgHDGA, AVG(MDGA) AS AvgMDGA, AVG(LRGA) AS AvgLRGA, AVG(LDGA) AS AvgLDGA,
                        COALESCE(CAST(SUM(CASE WHEN Win = 1 AND IsHomeTeam = {a_teamType} THEN 1 ELSE 0 END) AS FLOAT) 
                            / NULLIF(SUM(CASE WHEN IsHomeTeam = {a_teamType} THEN 1 ELSE 0 END), 0), 0) AS TypeWinPctg,
                        AVG(PKPctg) AS AvgPKPctg
                    FROM (
                        SELECT TOP (41) *
                        FROM TeamBoxscore
                        WHERE TeamAbbrev = @TeamAbbrev
                          AND GameDate <= @GameDate
                          {a_evalClause}
                        ORDER BY GameDate DESC
                    ) AS Last41Games;"; }

        /// <summary>
        /// Creates the SQL query to insert a new TeamBoxscore record into the database
        /// </summary>
        /// <returns> string query </returns>
        public static string GetInsertQuery() { return @"
                INSERT INTO TeamBoxscore (
                    GameId, GameDate,
                        
                    IsHomeTeam, Win, TeamAbbrev,
                        
                    Goals, Sog, Giveaways, Takeaways, PowerPlayPctg, Pims,
                    Hits, Blocks, GA, SogA, FaceoffWins, FaceoffTotal,
                    PPGs, SHGs,
                        
                    HDSF, MDSF, LRSF, LDSF,
                    HDGF, MDGF, LRGF, LDGF,

                    HDSA, MDSA, LRSA, LDSA,
                    HDGA, MDGA, LRGA, LDGA,
                    PKPctg
                )
                VALUES (
                    @GameId, @GameDate,
                        
                    @IsHomeTeam, @Win, @TeamAbbrev,
                        
                    @Goals, @Sog, @Giveaways, @Takeaways, @PowerPlayPctg, @Pims,
                    @Hits, @Blocks, @GA, @SogA, @FaceoffWins, @FaceoffTotal,
                    @PPGs, @SHGs,
                        
                    @HDSF, @MDSF, @LRSF, @LDSF,
                    @HDGF, @MDGF, @LRGF, @LDGF,

                    @HDSA, @MDSA, @LRSA, @LDSA,
                    @HDGA, @MDGA, @LRGA, @LDGA,
                    @PKPctg
                );"; }

        /// <summary>
        /// Creates the SQL query to create the TeamBoxscore table if it does not exist
        /// </summary>
        /// <returns> string query </returns>
        public static string GetCreationQuery() { return @" 
                    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'TeamBoxscore')
                    CREATE TABLE TeamBoxscore (

                        id INT IDENTITY(1,1) PRIMARY KEY, GameId INT, GameDate DATE,
                        
                        IsHomeTeam BIT, Win BIT, TeamAbbrev NVARCHAR(10) NOT NULL,
                        
                        Goals DECIMAL(5,2),
                        Sog DECIMAL(5,2),
                        Giveaways DECIMAL(5,2),
                        Takeaways DECIMAL(5,2),
                        PowerPlayPctg DECIMAL(5,2),
                        Pims DECIMAL(5,2),
                        Hits DECIMAL(5,2),
                        Blocks DECIMAL(5,2),
                        GA DECIMAL(5,2),
                        SogA DECIMAL(5,2),
                        FaceoffWins DECIMAL(5,2),
                        FaceoffTotal DECIMAL(5,2),
                        PPGs DECIMAL(5,2),
                        SHGs DECIMAL(5,2),
                        
                        HDSF DECIMAL(5,2), MDSF DECIMAL(5,2), LRSF DECIMAL(5,2), LDSF DECIMAL(5,2),
                        HDGF DECIMAL(5,2), MDGF DECIMAL(5,2), LRGF DECIMAL(5,2), LDGF DECIMAL(5,2),

                        HDSA DECIMAL(5,2), MDSA DECIMAL(5,2), LRSA DECIMAL(5,2), LDSA DECIMAL(5,2),
                        HDGA DECIMAL(5,2), MDGA DECIMAL(5,2), LRGA DECIMAL(5,2), LDGA DECIMAL(5,2),

                        PKPctg DECIMAL(5,2)
                        
                    );"; }

        /// <summary>
        /// Attaches the parameters to the command for the insert statement
        /// </summary>
        /// <param name="a_cmd"> SQL query </param>
        /// <param name="a_team"> team boxscore stats </param>
        /// <param name="a_GameDate"> date of a game </param>
        /// <param name="a_GameId"> game ID number </param>
        /// <param name="a_IsHomeTeam"> home team indicator </param>
        /// <param name="a_Win"> winner indicator </param>
        public static void AttachInsertParameters(SqlCommand a_cmd, Boxscore a_team, DateTime a_GameDate, int a_GameId, bool a_IsHomeTeam, bool a_Win)
        {
            a_cmd.Parameters.AddWithValue("@GameId", a_GameId);
            a_cmd.Parameters.AddWithValue("@GameDate", a_GameDate);
            a_cmd.Parameters.AddWithValue("@IsHomeTeam", a_IsHomeTeam);
            a_cmd.Parameters.AddWithValue("@Win", a_Win);
            a_cmd.Parameters.AddWithValue("@TeamAbbrev", a_team.Name);
            a_cmd.Parameters.AddWithValue("@Goals", a_team.Goals);
            a_cmd.Parameters.AddWithValue("@Sog", a_team.Sog);
            a_cmd.Parameters.AddWithValue("@Giveaways", a_team.Giveaways);
            a_cmd.Parameters.AddWithValue("@Takeaways", a_team.Takeaways);
            a_cmd.Parameters.AddWithValue("@PowerPlayPctg", a_team.PowerPlayPctg);
            a_cmd.Parameters.AddWithValue("@Pims", a_team.Pims);
            a_cmd.Parameters.AddWithValue("@Hits", a_team.Hits);
            a_cmd.Parameters.AddWithValue("@Blocks", a_team.Blocks);
            a_cmd.Parameters.AddWithValue("@GA", a_team.GoalsAllowed);
            a_cmd.Parameters.AddWithValue("@SogA", a_team.SogAllowed);
            a_cmd.Parameters.AddWithValue("@FaceoffWins", a_team.PxPStats.FaceOffWins);
            a_cmd.Parameters.AddWithValue("@FaceoffTotal", a_team.PxPStats.TotalFaceOffs);
            a_cmd.Parameters.AddWithValue("@PPGs", a_team.PxPStats.PPGs);
            a_cmd.Parameters.AddWithValue("@SHGs", a_team.PxPStats.SHGs);
            a_cmd.Parameters.AddWithValue("@HDSF", a_team.PxPStats.HDSF);
            a_cmd.Parameters.AddWithValue("@MDSF", a_team.PxPStats.MDSF);
            a_cmd.Parameters.AddWithValue("@LRSF", a_team.PxPStats.LRSF);
            a_cmd.Parameters.AddWithValue("@LDSF", a_team.PxPStats.LDSF);
            a_cmd.Parameters.AddWithValue("@HDGF", a_team.PxPStats.HDGF);
            a_cmd.Parameters.AddWithValue("@MDGF", a_team.PxPStats.MDGF);
            a_cmd.Parameters.AddWithValue("@LRGF", a_team.PxPStats.LRGF);
            a_cmd.Parameters.AddWithValue("@LDGF", a_team.PxPStats.LDGF);
            a_cmd.Parameters.AddWithValue("@HDSA", a_team.PxPStats.HDSA);
            a_cmd.Parameters.AddWithValue("@MDSA", a_team.PxPStats.MDSA);
            a_cmd.Parameters.AddWithValue("@LRSA", a_team.PxPStats.LRSA);
            a_cmd.Parameters.AddWithValue("@LDSA", a_team.PxPStats.LDSA);
            a_cmd.Parameters.AddWithValue("@HDGA", a_team.PxPStats.HDGA);
            a_cmd.Parameters.AddWithValue("@MDGA", a_team.PxPStats.MDGA);
            a_cmd.Parameters.AddWithValue("@LRGA", a_team.PxPStats.LRGA);
            a_cmd.Parameters.AddWithValue("@LDGA", a_team.PxPStats.LDGA);
            a_cmd.Parameters.AddWithValue("@PKPctg", a_team.PenaltyKill);

        }

        /// <summary>
        /// Reads the data from the SqlDataReader and assigns it to the properties of the class
        /// </summary>
        /// <param name="a_reader"></param>
        /// <param name="a_L10WinPctg"></param>
        public TeamStats(SqlDataReader a_reader, float a_L10WinPctg)
        {
            GamesPlayed = a_reader.IsDBNull(0) ? 0 : a_reader.GetInt32(0);
            WinPercentage = a_reader.IsDBNull(1) ? 0f : (float)a_reader.GetDouble(1);
            AvgGoals = a_reader.IsDBNull(2) ? 0f : (float)a_reader.GetDecimal(2);
            AvgSog = a_reader.IsDBNull(3) ? 0f : (float)a_reader.GetDecimal(3);
            AvgGiveaways = a_reader.IsDBNull(4) ? 0f : (float)a_reader.GetDecimal(4);
            AvgTakeaways = a_reader.IsDBNull(5) ? 0f : (float)a_reader.GetDecimal(5);
            AvgPowerPlayPctg = a_reader.IsDBNull(6) ? 0f : (float)a_reader.GetDecimal(6);
            AvgPims = a_reader.IsDBNull(7) ? 0f : (float)a_reader.GetDecimal(7);
            AvgHits = a_reader.IsDBNull(8) ? 0f : (float)a_reader.GetDecimal(8);
            AvgBlocks = a_reader.IsDBNull(9) ? 0f : (float)a_reader.GetDecimal(9);
            AvgGA = a_reader.IsDBNull(10) ? 0f : (float)a_reader.GetDecimal(10);
            SVPctg = a_reader.IsDBNull(11) ? 0f : (float)a_reader.GetDouble(11);
            FaceoffPctg = a_reader.IsDBNull(12) ? 0f : (float)a_reader.GetDouble(12);
            AvgPPG = a_reader.IsDBNull(13) ? 0f : (float)a_reader.GetDecimal(13);
            AvgSHG = a_reader.IsDBNull(14) ? 0f : (float)a_reader.GetDecimal(14);
            HDSFA = a_reader.IsDBNull(15) ? 0f : (float)a_reader.GetDecimal(15);
            MDSFA = a_reader.IsDBNull(16) ? 0f : (float)a_reader.GetDecimal(16);
            LRSFA = a_reader.IsDBNull(17) ? 0f : (float)a_reader.GetDecimal(17);
            LDSFA = a_reader.IsDBNull(18) ? 0f : (float)a_reader.GetDecimal(18);
            HDGFA = a_reader.IsDBNull(19) ? 0f : (float)a_reader.GetDecimal(19);
            MDGFA = a_reader.IsDBNull(20) ? 0f : (float)a_reader.GetDecimal(20);
            LRGFA = a_reader.IsDBNull(21) ? 0f : (float)a_reader.GetDecimal(21);
            LDGFA = a_reader.IsDBNull(22) ? 0f : (float)a_reader.GetDecimal(22);
            HDSAA = a_reader.IsDBNull(23) ? 0f : (float)a_reader.GetDecimal(23);
            MDSAA = a_reader.IsDBNull(24) ? 0f : (float)a_reader.GetDecimal(24);
            LRSAA = a_reader.IsDBNull(25) ? 0f : (float)a_reader.GetDecimal(25);
            LDSAA = a_reader.IsDBNull(26) ? 0f : (float)a_reader.GetDecimal(26);
            HDGAA = a_reader.IsDBNull(27) ? 0f : (float)a_reader.GetDecimal(27);
            MDGAA = a_reader.IsDBNull(28) ? 0f : (float)a_reader.GetDecimal(28);
            LRGAA = a_reader.IsDBNull(29) ? 0f : (float)a_reader.GetDecimal(29);
            LDGAA = a_reader.IsDBNull(30) ? 0f : (float)a_reader.GetDecimal(30);
            this.L10WinPctg = a_L10WinPctg;
            WPctgAsType = a_reader.IsDBNull(31) ? 0f : (float)a_reader.GetDouble(31);
            PKAvg = a_reader.IsDBNull(32) ? 0f : (float)a_reader.GetDecimal(32);
        }

        public TeamStats(){}
    }


    /// <summary>
    /// Full Boxscore for a game - For home and away - Used by view pages and DTW and GFx models
    /// </summary>
    public class FullBoxscoreData
    {
        [LoadColumn(0), NoColumn]
        public float GameId { get; set; }

        [LoadColumn(1)]
        public bool HomeWin { get; set; }

        [LoadColumn(2)]
        public float H_SOG { get; set; }

        [LoadColumn(3)]
        public float H_Giveaways { get; set; }

        [LoadColumn(4)]
        public float H_Takeaways { get; set; }

        [LoadColumn(5)]
        public float H_Pims { get; set; }

        [LoadColumn(6)]
        public float H_Hits { get; set; }

        [LoadColumn(7)]
        public float H_Blocks { get; set; }

        [LoadColumn(8)]
        public float H_FOWinPctg { get; set; }

        [LoadColumn(9)]
        public float H_HighDangerSF { get; set; }

        [LoadColumn(10)]
        public float H_MediumDangerSF { get; set; }

        [LoadColumn(11)]
        public float A_SOG { get; set; }

        [LoadColumn(12)]
        public float A_Giveaways { get; set; }

        [LoadColumn(13)]
        public float A_Takeaways { get; set; }

        [LoadColumn(14)]
        public float A_Pims { get; set; }

        [LoadColumn(15)]
        public float A_Hits { get; set; }

        [LoadColumn(16)]
        public float A_Blocks { get; set; }

        [LoadColumn(17)]
        public float A_FOWinPctg { get; set; }

        [LoadColumn(18)]
        public float A_HighDangerSF { get; set; }

        [LoadColumn(19)]
        public float A_MediumDangerSF { get; set; }

        [LoadColumn(20)]
        public float H_Goals { get; set; }

        [LoadColumn(21)]
        public float A_Goals { get; set; }

        [LoadColumn(22)]
        public float H_Win {  get; set; }

        [LoadColumn(23)]
        public float A_Win {  get; set; }
        public FullBoxscoreData() { }

        /// <summary>
        /// Reads the data from the SqlDataReader and assigns it to the properties of the class
        /// </summary>
        /// <param name="reader"> SQL reader containing the data returned from an SQL query </param>
        public FullBoxscoreData(SqlDataReader a_reader)
        {
            GameId = a_reader.GetInt32(0);
            HomeWin = a_reader.GetInt32(1) == 1;
            H_SOG = (float)a_reader.GetDecimal(2);
            A_SOG = (float)a_reader.GetDecimal(3);
            H_Giveaways = (float)a_reader.GetDecimal(4);
            A_Giveaways = (float)a_reader.GetDecimal(5);
            H_Takeaways = (float)a_reader.GetDecimal(6);
            A_Takeaways = (float)a_reader.GetDecimal(7);
            H_Pims = (float)a_reader.GetDecimal(8);
            A_Pims = (float)a_reader.GetDecimal(9);
            H_Hits = (float)a_reader.GetDecimal(10);
            A_Hits = (float)a_reader.GetDecimal(11);
            H_Blocks = (float)a_reader.GetDecimal(12);
            A_Blocks = (float)a_reader.GetDecimal(13);
            H_FOWinPctg = (float)a_reader.GetDecimal(14);
            A_FOWinPctg = (float)a_reader.GetDecimal(15);
            H_HighDangerSF = (float)a_reader.GetDecimal(16);
            A_HighDangerSF = (float)a_reader.GetDecimal(17);
            H_MediumDangerSF = (float)a_reader.GetDecimal(18);
            A_MediumDangerSF = (float)a_reader.GetDecimal(19);

            H_Goals = (float)a_reader.GetDecimal(20);
            A_Goals = (float)a_reader.GetDecimal(21);

            H_Win = H_Goals > A_Goals ? 1.0f : 0.0f;
            A_Win = A_Goals > H_Goals ? 1.0f : 0.0f;
        }


        /// <summary>
        /// Reads the data from the SqlDataReader and assigns it to the properties of the class
        /// </summary>
        /// <param name="a_box"> Full boxscore for a game</param>
        /// <param name="a_gameID"> game ID number </param>
        public FullBoxscoreData(FullBoxScore a_box, int a_gameID)
        {
            
            int homeGoals = a_box.Home.Goals;
            int awayGoals = a_box.Away.Goals;
            
            this.GameId = a_gameID;
            HomeWin = homeGoals > awayGoals;
            H_SOG = a_box.Home.Sog;
            H_Giveaways = a_box.Home.Giveaways;
            H_Takeaways = a_box.Home.Takeaways;
            H_Pims = a_box.Home.Pims;
            H_Hits = a_box.Home.Hits;
            H_Blocks = a_box.Home.Blocks;
            H_FOWinPctg = (float)a_box.Home.PxPStats.FaceOffWins / a_box.Home.PxPStats.TotalFaceOffs;
            H_HighDangerSF = a_box.Home.PxPStats.HDSF;
            H_MediumDangerSF = a_box.Home.PxPStats.MDSF;

            A_SOG = a_box.Away.Sog;
            A_Giveaways = a_box.Away.Giveaways;
            A_Takeaways = a_box.Away.Takeaways;
            A_Pims = a_box.Away.Pims;
            A_Hits = a_box.Away.Hits;
            A_Blocks = a_box.Away.Blocks;
            A_FOWinPctg = (float)a_box.Away.PxPStats.FaceOffWins / a_box.Away.PxPStats.TotalFaceOffs;
            A_HighDangerSF = a_box.Away.PxPStats.HDSF;
            A_MediumDangerSF = a_box.Away.PxPStats.MDSF;
            
            H_Goals = a_box.Home.Goals;
            A_Goals = a_box.Away.Goals;

            H_Win = H_Goals > A_Goals ? 1.0f : 0.0f;
            A_Win = A_Goals > H_Goals ? 1.0f : 0.0f;
        }


        /// <summary>
        /// SQL query to get the full boxscore data for all games
        /// </summary>
        /// <returns> string query </returns>
        public static string GetFullBoxscoreQuery()
        {
            return @"
                SELECT 
                    GameId,
    
                    MAX(CASE WHEN IsHomeTeam = 1 THEN CAST(Win AS INT) END) AS HomeWin,

                    SUM(CASE WHEN IsHomeTeam = 1 THEN Sog ELSE 0 END) AS HomeSog,
                    SUM(CASE WHEN IsHomeTeam = 0 THEN Sog ELSE 0 END) AS AwaySog,

                    SUM(CASE WHEN IsHomeTeam = 1 THEN Giveaways ELSE 0 END) AS HomeGiveaways,
                    SUM(CASE WHEN IsHomeTeam = 0 THEN Giveaways ELSE 0 END) AS AwayGiveaways,

                    SUM(CASE WHEN IsHomeTeam = 1 THEN Takeaways ELSE 0 END) AS HomeTakeaways,
                    SUM(CASE WHEN IsHomeTeam = 0 THEN Takeaways ELSE 0 END) AS AwayTakeaways,

                    SUM(CASE WHEN IsHomeTeam = 1 THEN Pims ELSE 0 END) AS HomePims,
                    SUM(CASE WHEN IsHomeTeam = 0 THEN Pims ELSE 0 END) AS AwayPims,

                    SUM(CASE WHEN IsHomeTeam = 1 THEN Hits ELSE 0 END) AS HomeHits,
                    SUM(CASE WHEN IsHomeTeam = 0 THEN Hits ELSE 0 END) AS AwayHits,

                    SUM(CASE WHEN IsHomeTeam = 1 THEN Blocks ELSE 0 END) AS HomeBlocks,
                    SUM(CASE WHEN IsHomeTeam = 0 THEN Blocks ELSE 0 END) AS AwayBlocks,

                    COALESCE(SUM(CASE WHEN IsHomeTeam = 1 THEN FaceOffWins ELSE 0 END) * 100.0 / 
                             NULLIF(SUM(CASE WHEN IsHomeTeam = 1 THEN FaceoffTotal ELSE 0 END), 0), 0) AS HomeFOWpctg,

                    COALESCE(SUM(CASE WHEN IsHomeTeam = 0 THEN FaceOffWins ELSE 0 END) * 100.0 / 
                             NULLIF(SUM(CASE WHEN IsHomeTeam = 0 THEN FaceoffTotal ELSE 0 END), 0), 0) AS AwayFOWpctg,

                    SUM(CASE WHEN IsHomeTeam = 1 THEN HDSF ELSE 0 END) AS HomeHDSF,
                    SUM(CASE WHEN IsHomeTeam = 0 THEN HDSF ELSE 0 END) AS AwayHDSF,

                    SUM(CASE WHEN IsHomeTeam = 1 THEN MDSF ELSE 0 END) AS HomeMDSF,
                    SUM(CASE WHEN IsHomeTeam = 0 THEN MDSF ELSE 0 END) AS AwayMDSF,

	                SUM(CASE WHEN IsHomeTeam = 1 THEN Goals ELSE 0 END) AS HomeGoals,
	                SUM(CASE WHEN IsHomeTeam = 0 THEN Goals ELSE 0 END) AS AwayGoals

                FROM TeamBoxscore 
                GROUP BY GameId;";
        }


    }

}
