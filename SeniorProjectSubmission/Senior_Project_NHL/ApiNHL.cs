using System.Globalization;
using Senior_Project_NHL.APIClasses.Standings;
using Senior_Project_NHL.APIClasses.Teams.SeasonSchedule;
using Senior_Project_NHL.APIClasses.SkaterInfo;
using Senior_Project_NHL.APIClasses.GoalieInfo;
using Senior_Project_NHL.APIClasses.Seasons;
using Senior_Project_NHL.APIClasses.League.Schedule;
using Senior_Project_NHL.APIClasses.Odds;
using Senior_Project_NHL.APIClasses.RightRail;
using Senior_Project_NHL.APIClasses.GamePxP;
using Senior_Project_NHL.APIClasses.Boxscore;
using Senior_Project_NHL.APIClasses.Teams;
using Senior_Project_NHL.APIClasses.Teams.SeasonGameStats;

namespace Senior_Project_NHL
{

    /// <summary>
    /// Class ApiNHL:
    /// This class will handle interactions with the NHL API.
    /// Functions defined in the class will either return 
    /// that will be used to train a
    /// Machine Learning model and report NHL information to users
    /// </summary>
    public class ApiNHL
    {
        private const int POWERPLAYPCTG = 3;
        private const int PIMS = 4;
        private const int HITS = 5;
        private const int BLOCKS = 6;
        private const int GIVEAWAYS = 7;
        private const int TAKEAWAYS = 8;

        private const int REGULARSEASON = 2;
        private const int PLAYOFFS = 3;

        private const string NO_GAME = "NONE";

        public ApiNHL() {}

        /// <summary>
        /// Gets current season string like "20242025"
        /// </summary>
        /// <returns> string: current season </returns>
        /// <exception cref="Exception"> thrown when API call fails</exception>
        private static async Task<string> GetCurrentSeasonString()
        {
            AllSeasonsInfo? allSeasonsInfo = await AllSeasonsInfo.GetAllSeasonsInfoAsync() ?? throw new Exception("Failed to retrieve all seasons information.");
            return allSeasonsInfo.Seasons[allSeasonsInfo.Seasons.Count - 1].Id.ToString();
        }


        /* NAME
         * ApiNHL::GetTeamDisplayStats(int a_teamID)
         * SYNOPSIS
         *      async Task<TeamDisplayStats> GetTeamDisplayStats(int a_teamID);
         *              a_teamID -> int identifier for a team
         * DESCRIPTION
         * 
         *      Function is an async task because it makes a calls to the NHL API
         * 
         *      This function grabs a teams data. First, it gets data on a teams forwards and defencemen,
         *      then the team's goalies. Next, a team's overall season data will be retrieved.
         *      Lastly, a team's game logs for the current will be retrieved.
         * 
         * RETURNS
         *      TeamDisplayStats, which holds data on teams players, overall season stats, and season game logs
         */
        public async Task<TeamDisplayStats> GetTeamDisplayStats(int a_teamID)
        {
            string seasonString = await GetCurrentSeasonString();

            string teamAbbrev = await GetTeamAbbrevByID(a_teamID);

            /* API calls for team data */
            TeamPlayerRoot? teamPlayerRoot = await TeamPlayerRoot.GetTeamsDataAsync(teamAbbrev, int.Parse(seasonString), REGULARSEASON) ?? throw new Exception($"GetTeamsDataAsync: Failed to retrieve team data for team ID {a_teamID}.");
            CurrentStandings? currentStandings = await CurrentStandings.GetCurrentStandingsAsync() ?? throw new Exception($"GetCurrentStandingsAsync: Failed to retrieve team data for team ID {a_teamID}.");
            TeamSeasonSchedule? teamSeasonSchedule = await TeamSeasonSchedule.GetTeamsScheduleAsync(teamAbbrev, int.Parse(seasonString)) ?? throw new Exception($"GetTeamsScheduleAsync: Failed to retrieve team data for team ID {a_teamID}.");

            /* Find the team standing in the current standings by name */
            List<APIClasses.Standings.Standing> standingsList = currentStandings.Standings;
            APIClasses.Standings.Standing? teamStanding = standingsList.FirstOrDefault(s => s.TeamAbbrev.Default == teamAbbrev) ?? throw new Exception($"Team standing not found for team abbreviation {teamAbbrev}.");

            return new TeamDisplayStats(teamPlayerRoot, teamStanding, teamSeasonSchedule);
        }

        /// <summary>
        /// Returns a team's roster by name abbreviation and game
        /// </summary>
        /// <param name="a_teamAbbrev"> Team's name abbreviation </param>
        /// <param name="a_gameID"> game ID number </param>
        /// <returns> TeamRoster: contains lists of a team's forwards, defensemen, and goalies </returns>
        /// <exception cref="Exception"> thrown when API call fails </exception>
        public async Task<APIClasses.Roster.TeamRoster> GetTeamRoster(string a_teamAbbrev, int a_gameID)
        {
            int seasonStartYear = (int)a_gameID / 1000000;
            int seasonID = (seasonStartYear * 10000) + (seasonStartYear + 1);
            
            APIClasses.Roster.TeamRoster? teamRoster = await APIClasses.Roster.TeamRoster.GetTeamsDataAsync(a_teamAbbrev, seasonID) ?? throw new Exception($"Failed to retrieve team roster for team abbreviation {a_teamAbbrev}.");
            
            return teamRoster;
        }

        /// <summary>
        /// Returns a team's name abbreviation by teamID
        /// </summary>
        /// <param name="a_teamID"> int: ID number for a team </param>
        /// <returns> string: team name abbreviation </returns>
        /// <exception cref="Exception"> thrown when API call fails </exception>
        private async Task<string> GetTeamAbbrevByID(int a_teamID)
        {
            Teams? teams = await Teams.GetTeamsDataAsync() ?? throw new Exception("Failed to retrieve teams data.");
            
            foreach (TeamData team in teams.Data)
            {
                /* Search for the team Abbreviation by ID */
                if (team.Id == a_teamID)
                {
                    return team.RawTricode;
                }
            }

            throw new Exception($"Team with ID {a_teamID} not found.");
        }

        /// <summary>
        /// Returns SKATER data for a single player by playerID
        /// </summary>
        /// <param name="a_playerID"> int: ID number for a player </param>
        /// <returns> SkaterInformation: contains basic info and performance stats on a skater </returns>
        /// <exception cref="Exception"> thrown when API call fails </exception>
        public async Task<SkaterInformation> GetSkaterStats(int a_playerID)
        {
            SkaterInformation? skaterProfile = await SkaterInformation.GetSkaterInformationAsync(a_playerID) ?? throw new Exception("SkaterInformation was null");

            return skaterProfile;
            
        }

        /// <summary>
        /// Returns GOALIE data for a single player by playerID
        /// </summary>
        /// <param name="a_playerID"> int: ID number for a player </param>
        /// <returns> GoalieInformation: contains basic info and performance stats on the goalie </returns>
        /// <exception cref="Exception"> thrown when API call fails </exception>
        public async Task<GoalieInformation> GetGoalieStats(int a_playerID)
        {
            GoalieInformation? goalieData = await GoalieInformation.GetGoalieInformationAsync(a_playerID) ?? throw new Exception("GoalieInformation was null");

            return goalieData;
        }

        /// <summary>
        /// Returns a dictionary of teams that are listed in the current standings
        /// </summary>
        /// <returns> Dictionary<int, string>: contains team IDs and team names</returns>
        /// <exception cref="Exception"> thrown when API calls fail </exception>
        public async Task<Dictionary<int, string>> GetActiveTeams()
        {
            Dictionary<int, string> activeTeams = [];
            
            CurrentStandings? currentStandings = await CurrentStandings.GetCurrentStandingsAsync() ?? throw new Exception("Failed to get Current Standings.");
            Teams? teams = await Teams.GetTeamsDataAsync() ?? throw new Exception("Failed to get Team");

            foreach (APIClasses.Standings.Standing teamStanding in currentStandings.Standings)
            {
                foreach (TeamData team in teams.Data)
                {
                    if (team.TriCode == teamStanding.TeamAbbrev.Default)
                    {
                        /* Add the team to the dictionary, add the team ID and team name */
                        activeTeams.Add(team.Id, team.FullName);
                    }
                }
            }

            return activeTeams;
        }

        /// <summary>
        /// Season start DateTime based on the start given
        /// </summary>
        /// <param name="a_StartYear"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<DateTime> GetSeasonStart(int a_StartYear)
        {
            /* Puts in season id format (ex:20212022) */
            int seasonID = (a_StartYear * 10000) + (a_StartYear + 1);

            AllSeasonsInfo? allSeasonsInfo = await AllSeasonsInfo.GetAllSeasonsInfoAsync() ?? throw new Exception("Failed to retrieve all seasons information.");

            List<APIClasses.Seasons.Season> seasons = allSeasonsInfo.Seasons;

            /* Gets all seasons then iterates through them to find the one that matches the seasonID */
            foreach (APIClasses.Seasons.Season season in seasons)
            {
                if (season.Id == seasonID)
                {
                    /* Parse start date string into DateTime and return */
                    DateTime start = DateTime.ParseExact(season.StandingsStart, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    return start;
                }
            }

            return DateTime.MinValue;

        }
        /// <summary>
        /// Get a season's end date using the season's start year
        /// </summary>
        /// <param name="a_StartYear"> int: start year (like: 2024) </param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<DateTime> GetSeasonEnd(int a_StartYear)
        {
            /* Puts in season id format (ex:20212022) */
            int seasonID = (a_StartYear * 10000) + (a_StartYear + 1);

            AllSeasonsInfo? allSeasonsInfo = await AllSeasonsInfo.GetAllSeasonsInfoAsync() ?? throw new Exception("Failed to retrieve all seasons information.");

            List<APIClasses.Seasons.Season> seasons = allSeasonsInfo.Seasons;
            /* Get all seasons and iterate through them to find the one that matches the seasonID */
            foreach (APIClasses.Seasons.Season season in seasons)
            {
                if (season.Id == seasonID)
                {
                    /* Parse end date string into DateTime and return */
                    DateTime end = DateTime.ParseExact(season.StandingsEnd, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    return end;
                }
            }

            return DateTime.MinValue;
        }

        /// <summary>
        /// Get a season's end date by finding which season a date belongs to
        /// </summary>
        /// <param name="a_date"> DateTime: date </param>
        /// <returns> DateTime: last day of the season </returns>
        /// <exception cref="Exception"> API call fails </exception>
        private async Task<DateTime> GetSeasonEnd(DateTime a_date)
        {

            DateOnly dateOnly = new DateOnly(a_date.Year, a_date.Month, a_date.Day);
            ScheduleWeekByDate? scheduleWeek = await ScheduleWeekByDate.GetScheduleWeekByDateAsync(dateOnly) ?? throw new Exception($"No schedule data found for DateOnly {dateOnly}.");

            string endDateString = scheduleWeek.RegularSeasonEndDate;
            /* Parse end date string into DateTime and return */
            DateTime end = DateTime.ParseExact(endDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);

            return end;
        }

        /// <summary>
        /// Get a season's start date by finding which season a date belongs to
        /// </summary>
        /// <param name="a_date"> DateTime: date </param>
        /// <returns> DateTime: first day of the season </returns>
        /// <exception cref="Exception"> API call fails </exception>
        public async Task<int> GetSeasonStartYear(DateTime a_date)
        {

            DateOnly dateOnly = new DateOnly(a_date.Year, a_date.Month, a_date.Day);
            ScheduleWeekByDate? scheduleWeek = await ScheduleWeekByDate.GetScheduleWeekByDateAsync(dateOnly) ?? throw new Exception($"No schedule data found for DateOnly {dateOnly}.");

            string startDateString = scheduleWeek.RegularSeasonStartDate;
            /* Parse end date string into DateTime and return */
            DateTime start = DateTime.ParseExact(startDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);

            return start.Year;
        }

        /// <summary>
        /// Gets all games for a date, each game's id number is added to a List that is returned
        /// </summary>
        /// <param name="a_date"> DateTime: schedule date for NHL games </param>
        /// <returns> List<int>: list of int Game ID numbers </returns>
        /// <exception cref="Exception"> thrown when API call fails </exception>
        public async Task<List<int>> GetGameIDsByDate(DateTime a_date)
        {
            List<int> gameIDs = new List<int>();
            DateOnly dateOnly = new DateOnly(a_date.Year, a_date.Month, a_date.Day);

            /* API call for Schedule for the week, only one day will be used */
            ScheduleWeekByDate? scheduleWeek = await ScheduleWeekByDate.GetScheduleWeekByDateAsync(dateOnly) ?? throw new Exception($"No schedule data found for DateOnly {dateOnly}.");
             
            /* Only using one day of games */
            GameWeek gameDay = scheduleWeek.GameWeek[0];

            List<APIClasses.League.Schedule.Game> games = gameDay.Games;

            foreach (APIClasses.League.Schedule.Game game in games)
            {
                /* Only allowing regular season and playoff games */
                if (game.GameType == REGULARSEASON || game.GameType == PLAYOFFS)
                {
                    gameIDs.Add(game.Id);
                }

            }

            return gameIDs;

        }


        /// <summary>
        /// Get the current season number from the NHL API.
        /// </summary>
        /// <returns> int: current season number (like: 2024) </returns>
        /// <exception cref="Exception"> thrown when API call fails </exception>
        public async Task<int> GetCurrentSeason()
        {
            AllSeasonsInfo? allSeasonsInfo = await AllSeasonsInfo.GetAllSeasonsInfoAsync() ?? throw new Exception("Failed to retrieve all seasons information.");

            List<APIClasses.Seasons.Season> seasons = allSeasonsInfo.Seasons;

            /* Get this season year from string date */
            string currentSeason = seasons[seasons.Count - 1].StandingsStart.Substring(0, 4);

            int currentSeasonNumber = int.Parse(currentSeason);
            
            return currentSeasonNumber;
        }
        

        /* NAME
         * ApiNHL::GetScheduleByDate()
         * SYNOPSIS
         * async Task<List<Game>> GetScheduleByDate(string a_dateString);
         *      a_dateString -> a date in form of string
         * DESCRIPTION
         * 
         *      Function is an async task because it makes multiple calls to the NHL API
         * 
         *      This function will turn the a_dateString into a DateOnly object, 
         *      which will then be used to get the NHL games schedule for the day.
         *      All teams that are playing on the date will be paired with their 
         *      season statistics on the date which is within a Team object
         *      , then teams will be paired with the team they are playing against in the Game object.
         *      Additional information about the game like if its live or off
         *      and the score will be stored in the game object.
         * 
         * RETURNS
         *      A List of game objects, which represent the games they are/were played on the date inputted
         */
        public async Task<List<Game>> GetScheduleByDate(string a_dateString)
        {
            List<Game> games = new List<Game>();
            DateOnly scheduleDate = StringToDateOnly(a_dateString);
            /* API call for Schedule for the week, only one day will be used */
            ScheduleWeekByDate? leagueSchedule = await ScheduleWeekByDate.GetScheduleWeekByDateAsync(scheduleDate);
            if (leagueSchedule == null || leagueSchedule.GameWeek.Count == 0)
            {
                throw new Exception($"No schedule data found for {scheduleDate}.");
            }

            /* Only using one day of games */
            List<APIClasses.League.Schedule.Game> daySchedule = leagueSchedule.GameWeek[0].Games;

            foreach (APIClasses.League.Schedule.Game game in daySchedule)
            {
                /* Avoiding Preseason games for this */
                if (game.GameType == 1)
                {
                    continue;
                }
                    
                string homeLogo = game.HomeTeam.Logo;
                string awayLogo = game.AwayTeam.Logo;
                string awayName;
                string homeName;

                awayName = game.AwayTeam.PlaceName.Default + " " + game.AwayTeam.CommonName.Default;
                homeName = game.HomeTeam.PlaceName.Default + " " + game.HomeTeam.CommonName.Default; 

                int homeScore = game.HomeTeam.Score;
                int awayScore = game.AwayTeam.Score;

                string gameState = game.GameState;
                /* Add to list of games on a day */
                games.Add(new Game(homeName, awayName, homeLogo, awayLogo, homeScore, awayScore, gameState, game.Id, scheduleDate, game.PeriodDescriptor.Number, game.StartTimeUTC.AddHours(-4)));
                
                
            }

            return games;
        }

        /* NAME
         * ApiNHL::GetCurrentStandings()
         * SYNOPSIS
         * async Task<List<Standing>> GetCurrentStandings();
         * DESCRIPTION
         * 
         *      Function is an async task because it makes a call to the NHL API
         *      
         *      This function uses the current date to make a call to the NHL API
         *      to get the current league standings in the NHL. Each team, paired 
         *      with their season statistics, is retrieved from the API gets stored 
         *      into a Standing object. Standing objects are then stored to the teamsStandings List. 
         * 
         * RETURNS
         *     A list of teams Standings and their season statistics, representing the current NHL standings
         */
        public async Task<List<Standing>> GetCurrentStandings()
        {
            CurrentStandings? standings = await CurrentStandings.GetCurrentStandingsAsync() ?? throw new Exception($"Failed to retrieve current standings.");

            List<Standing> teamsStandings = new List<Standing>();
            List<APIClasses.Standings.Standing> standingsList = standings.Standings;

            /* Iterate through the standings and add each team to the teamsStandings list */
            foreach (APIClasses.Standings.Standing standing in standingsList)
            {
                /* Simplification APIClass Standing class */
                Standing team = new Standing
                {
                    Name = standing.TeamName.Default,
                    Wins = standing.Wins,
                    Losses = standing.Losses,
                    OTL = standing.OtLosses,
                    PointPctg = standing.PointPctg,
                    GF = standing.GoalFor,
                    GA = standing.GoalAgainst,
                    L10W = standing.L10Wins,
                    ImgRef = standing.TeamLogo,
                    Points = standing.Points,
                    Place = standing.LeagueSequence

                };
                teamsStandings.Add(team);
            };

            return teamsStandings;
        }



        /* NAME
         * ApiNHL::GetGameBoxscore()
         * SYNOPSIS
         * async Task<FullBoxScore?> GetGameBoxscore(int a_GameId);
         *      a_GameId -> an integer that identifies an NHL game
         * DESCRIPTION
         * 
         *      Function is an async task because it makes a call to the NHL API
         *      
         *      This function uses the gameID passed as an argument to make a call
         *      to the NHL API to collect data on an NHL game. Two Boxscore objects are created,
         *      each holding each teams stats from the game. Goals, Shots, Faceoff%, PP%, 
         *      Penalty minutes, hits, and blocks are important variables being collected. 
         *      Finally, both Boxscores are combined into a FullBoxScore object which is then returned.
         * RETURNS
         *     A complete Boxscore for an NHL game
         */
        public async Task<FullBoxScore> GetGameBoxscore(int a_GameId)
        {
            /* Retrieves all info about the game */
            RootBoxscore? box;
            RootRightRail? rightRail;
            GamePxPStats gamePxPStats;
            try
            {
                box = await RootBoxscore.GetGameBoxscoreAsync(a_GameId) ?? throw new Exception("Box returned null");
                rightRail = await RootRightRail.GetGameRightRailAsync(a_GameId) ?? throw new Exception("Right rail returned null");
                gamePxPStats = await GetGamePxP(a_GameId);
                /* Invalid game IDs and API call timeouts will return null and then throw an exception */

            }
            catch
            {
                /* If the game ID is invalid, return a FullBoxScore with no game */
                return new FullBoxScore { GameState = NO_GAME };
            }
            

            /*
            * Convert to dateTime
            * To EST, do not use UTC
            */
            DateTime gameDate = box.StartTimeUTC.AddHours(-4);

            /* Grabbing more advanced stats from the game */
            List<TeamGameStat> teamStats = rightRail.TeamGameStats;
            Boxscore home;
            Boxscore away;
            /* 
             * FUT is a Future game, PRE is pregame
             * LIVE is a live game, FINAL is a finished game
             * CRIT is a game that is almost over.
             */
            if (box.GameState != "FUT" && box.GameState != "PRE")
            {
                /* Games that have started or are done */

                /* Combining data collected from the boxscore, right rail, and play by play */
                home = new Boxscore
                {
                    Name = box.HomeTeam.Abbrev,
                    Goals = box.HomeTeam.Score,
                    Sog = box.HomeTeam.Sog,
                    Giveaways = Convert.ToInt32(teamStats[GIVEAWAYS].HomeValue),
                    Takeaways = Convert.ToInt32(teamStats[TAKEAWAYS].HomeValue),
                    PowerPlayPctg = (double)teamStats[POWERPLAYPCTG].HomeValue * 100,
                    Pims = Convert.ToInt32(teamStats[PIMS].HomeValue),
                    Hits = Convert.ToInt32(teamStats[HITS].HomeValue),
                    Blocks = Convert.ToInt32(teamStats[BLOCKS].HomeValue),
                    GoalsAllowed = box.AwayTeam.Score,
                    SogAllowed = box.AwayTeam.Sog,
                    ImgRef = box.HomeTeam.Logo,
                    PxPStats = gamePxPStats.Home,
                    PenaltyKill = 100 - ((double)teamStats[POWERPLAYPCTG].AwayValue * 100),
                    Skaters = box.PlayerByGameStats.HomeTeam.Forwards,
                    Defensemen = box.PlayerByGameStats.HomeTeam.Defense,
                    Goalies = box.PlayerByGameStats.HomeTeam.Goalies

                };

                away = new Boxscore
                {
                    Name = box.AwayTeam.Abbrev,
                    Goals = box.AwayTeam.Score,
                    Sog = box.AwayTeam.Sog,
                    Giveaways = Convert.ToInt32(teamStats[GIVEAWAYS].AwayValue),
                    Takeaways = Convert.ToInt32(teamStats[TAKEAWAYS].AwayValue),
                    PowerPlayPctg = (double)teamStats[POWERPLAYPCTG].AwayValue * 100,
                    Pims = Convert.ToInt32(teamStats[PIMS].AwayValue),
                    Hits = Convert.ToInt32(teamStats[HITS].AwayValue),
                    Blocks = Convert.ToInt32(teamStats[BLOCKS].AwayValue),
                    GoalsAllowed = box.HomeTeam.Score,
                    SogAllowed = box.HomeTeam.Sog,
                    ImgRef = box.AwayTeam.Logo,
                    PxPStats = gamePxPStats.Away,
                    PenaltyKill = 100 - ((double)teamStats[POWERPLAYPCTG].HomeValue * 100),
                    Skaters = box.PlayerByGameStats.AwayTeam.Forwards,
                    Defensemen = box.PlayerByGameStats.AwayTeam.Defense,
                    Goalies = box.PlayerByGameStats.AwayTeam.Goalies
                };
            }
            else 
            /* Below homes and aways are for games that have not started yet */
            {
                home = new Boxscore
                {
                    Name = box.HomeTeam.Abbrev,
                    Goals = box.HomeTeam.Score,
                    Sog = box.HomeTeam.Sog,
                    ImgRef = box.HomeTeam.Logo,
                    Skaters = box.PlayerByGameStats.HomeTeam.Forwards,
                    Defensemen = box.PlayerByGameStats.HomeTeam.Defense,
                    Goalies = box.PlayerByGameStats.HomeTeam.Goalies
                };

                away = new Boxscore
                {
                    Name = box.AwayTeam.Abbrev,
                    Goals = box.AwayTeam.Score,
                    Sog = box.AwayTeam.Sog,
                    ImgRef = box.AwayTeam.Logo,
                    Skaters = box.PlayerByGameStats.AwayTeam.Forwards,
                    Defensemen = box.PlayerByGameStats.AwayTeam.Defense,
                    Goalies = box.PlayerByGameStats.AwayTeam.Goalies
                };
            }
            /* Additional info: video, clock, and period */
            string gameVideoLink = "https://players.brightcove.net/6415718365001/D3UCGynRWU_default/index.html?videoId=" + rightRail.GameVideo.CondensedGame.ToString();
            int period = box.PeriodDescriptor.Number;
            string time = box.Clock.TimeRemaining;

            return new FullBoxScore { Home = home, Away = away, GameDate = gameDate, GameState = box.GameState, GameVideo = gameVideoLink, Period = period, Time = time};
        }

        /// <summary>
        /// Retrieving Game Odds
        /// Odds only available for upcoming games; not for past, or games in the far future
        /// </summary>
        /// <param name="a_gameId"> Game ID number</param>
        /// <returns> GameBettingOdds: contains odds for both teams and what betting odds partner is setting them </returns>
        /// <exception cref="Exception"> Betting odds for a game is unable to be retrieved </exception>
        public async Task<GameBettingOdds> FetchGameOdds(int a_gameId)
        {
            GameBetting? gameBetting = await GameBetting.GetCurrentGameOddsAsync() ?? throw new Exception($"Failed to retrieve game odds for game ID {a_gameId}.");  

            GameBettingOdds gameBettingOdds = new GameBettingOdds { BettingPartner = gameBetting.BettingPartner.Name };

            foreach (APIClasses.Odds.Game game in gameBetting.Games)
            {
                if (game.GameId == a_gameId)
                {
                    /*
                    * Some odds have an underscore in the description, so replace it with an space
                    * Some odds have the same name but different values, so add them to a list under the same key.
                    */

                    /* Home team odds */
                    foreach (Odd homeOdd in game.HomeTeam.Odds)
                    {
                        
                        if (gameBettingOdds.HomeOdds.ContainsKey(homeOdd.Description.Replace("_", " ")))
                        {
                            gameBettingOdds.HomeOdds[homeOdd.Description.Replace("_", " ")].Add((decimal)homeOdd.Value);
                        }
                        else
                        {
                            gameBettingOdds.HomeOdds.Add(homeOdd.Description.Replace("_", " "), new List<decimal> { (decimal)homeOdd.Value });
                        }
                    }

                    /* Away team odds */
                    foreach (Odd awayOdd in game.AwayTeam.Odds)
                    {
                        if (gameBettingOdds.AwayOdds.ContainsKey(awayOdd.Description.Replace("_", " ")))
                        {
                            gameBettingOdds.AwayOdds[awayOdd.Description.Replace("_", " ")].Add((decimal)awayOdd.Value);
                        }
                        else
                        {
                            gameBettingOdds.AwayOdds.Add(awayOdd.Description.Replace("_", " "), new List<decimal> { (decimal)awayOdd.Value });
                        }
                    }
                }
            }
            
            return gameBettingOdds;

        }



        /* NAME
         * ApiNHL::GetGamePxP()
         * SYNOPSIS
         * async Task<GamePxPStats> GetGamePxP(int a_GameID);
         *      a_GameID -> an integer that identifies an NHL game
         * DESCRIPTION
         * 
         *      Function is an async task because it makes a call to the NHL API
         *      
         *      This function uses the gameID passed as an argument to make a call
         *      to the NHL API to collect data about a games play by play events. It collects 
         *      data about each team's faceoff wins, powerplay and shorthanded goals, and the quality
         *      of each teams shots and categorizing them.
         * RETURNS
         *     A play by play stats for an NHL game
         */
        private async Task<GamePxPStats> GetGamePxP(int a_GameID)
        {
            GamePxP? gamePxP = await GamePxP.GetGamePxPAsync(a_GameID);
            if (gamePxP == null)
            {
                throw new Exception($"Failed to retrieve game play by play data for game ID {a_GameID}.");
            }

            List<Play> plays = gamePxP.Plays;

            int homeID = gamePxP.HomeTeam.Id;
            int awayID = gamePxP.AwayTeam.Id;

            int totalFaceOffs = 0;
            TeamPxPStats HomeTeam = new();
            TeamPxPStats AwayTeam = new();

            /* Net location and mid blue line coordinates */
            int[] netLocation = { 92, 0 };
            int[] midBlueLine = { 25, 0 };

            for (int i = 0; i < plays.Count; i++)
            {
                /* 
                Plays that are null or have no details or situation code get skipped
                this is to avoid null reference exceptions and unimportant plays 
                */
                if (plays[i] == null || plays[i].Details == null || plays[i].SituationCode == null || plays[i].SituationCode.Length != 4)
                {
                    continue;
                }
                string play = plays[i].TypeDescKey;

                string code = plays[i].SituationCode;

                int teamID = plays[i].Details.EventOwnerTeamId;

                /*         Faceoff win count and total count        */
                /****************************************************/
                totalFaceOffs += play == "faceoff" ? 1 : 0;
                HomeTeam.FaceOffWins += play == "faceoff" && teamID == homeID ? 1 : 0;
                AwayTeam.FaceOffWins += play == "faceoff" && teamID == awayID ? 1 : 0;
                /****************************************************/

                /*              Powerplay Goal Count                */
                /****************************************************/
                
                
                /* 
                Parse the situation code to get player counts
                
                The situation code is a 4 digit string, shows the number of players on each team
                format: ABCD, A = away goalie, B = away skaters, C = home skaters, D = home goalie 
                */
                int[] intCode = { int.Parse(code[0].ToString()), int.Parse(code[1].ToString()), int.Parse(code[2].ToString()), int.Parse(code[3].ToString()) };
                int awayPlayers = intCode[0] + intCode[1];
                int homePlayers = intCode[2] + intCode[3];

                /* If one team has more players than the other, it is a powerplay
                 If play contains "goal", it is either a powerplay goal or a shorthanded goal */
                if (awayPlayers > homePlayers)
                {
                    if (teamID == awayID && play == "goal")
                    {
                        AwayTeam.PPGs++;
                    }
                    else if (teamID == homeID && play == "goal")
                    {
                        HomeTeam.SHGs++;
                    }
                }
                else if (homePlayers > awayPlayers)
                {
                    if (teamID == homeID && play == "goal")
                    {
                        HomeTeam.PPGs++;
                    }
                    else if (teamID == awayID && play == "goal")
                    {
                        AwayTeam.SHGs++;
                    }
                }
                /*****************************************************/

                /*          Fenwick Quality and Count - Fenwick is all shots that are not blocked                            */
                /*************************************************************************************************************/
                if (play.Contains("shot") && !play.Contains("blocked") || play.Contains("goal"))
                {
                    /* Coordinates for the shot */
                    int XCoord = Math.Abs((int)plays[i].Details.XCoord);
                    int YCoord = (int)plays[i].Details.YCoord;
                    int[] shotCoord = { XCoord, YCoord };
                    string zoneCode = plays[i].Details.ZoneCode;

                    /* Process the shot, calculate the quality */
                    ProcessShot(teamID == homeID ? HomeTeam : AwayTeam, shotCoord, zoneCode, netLocation, midBlueLine, play);
                }
                /*************************************************************************************************************/

            }
            HomeTeam.TotalFaceOffs = totalFaceOffs;
            AwayTeam.TotalFaceOffs = totalFaceOffs;

            /* Getting Goals Allowed, Shots allowed from other team */
            HomeTeam.GetOpponentStats(AwayTeam);
            AwayTeam.GetOpponentStats(HomeTeam);
            GamePxPStats gamePxPStats = new GamePxPStats
            {
                Home = HomeTeam,
                Away = AwayTeam
            };
            return gamePxPStats;
        }

        /* NAME
         * ApiNHL::ProcessShot()
         * SYNOPSIS
         *void ProcessShot(TeamPxPStats a_Team, int[] a_shotCoord, string a_zoneCode, int[] a_netLocation, int[] a_midBlueLine, string a_play);
         *      a_Team -> a team's play by play stats to be added to
         *      a_shotCoord -> (x,y) coordinate for a shot
         *      a_zoneCode -> "O"|"D"|"N", Indicates which zone a shot came from
         *      a_netLocation -> (x,y) coordinate for the net
         *      a_midBlueLine -> (x, y) coordinate for the middle of the blueline
         *      a_play -> the name of the play
         * DESCRIPTION
         * 
         *      This function will take a shot, and then classify the shot by its angle and distance from the net.
         *      For example, a close shot in front of the net will be classified as a HDSF (High Danger Shot For)
         *      and a shot taken from a wide angle of the net (>50) will be classified as a LDSF (Low Danger Shot For).
         *      These shot classificatons will be identified and added to the team's count for the game
         * RETURNS
         *     void
         */
        private void ProcessShot(TeamPxPStats a_Team, int[] a_shotCoord, string a_zoneCode, int[] a_netLocation, int[] a_midBlueLine, string a_play)
        {
            double ShotDistance = GetDistance(a_netLocation, a_shotCoord);
            double ShotAngle = GetShotAngle(a_netLocation, a_midBlueLine, a_shotCoord);

            /* Shot in the offensive zone and not behind the net */
            if (a_zoneCode == "O" && !(a_shotCoord[0] > 90))
            {
                /* Close shot within 50 degrees */
                if (ShotDistance <= 22 && ShotAngle <= 50)
                {
                    a_Team.HDSF++;
                    a_Team.HDGF += a_play.Contains("goal") && !a_play.Contains("shot") ? 1 : 0;
                }
                /* Shot is far, but in the acceptable angle */
                else if (ShotDistance <= 42 && ShotAngle <= 50)
                {
                    a_Team.MDSF++;
                    a_Team.MDGF += a_play.Contains("goal") && !a_play.Contains("shot") ? 1 : 0;
                }
                /* Shot is far, but in the acceptable angle */
                else if (ShotDistance <= 66 && ShotAngle <= 50)
                {
                    a_Team.LRSF++;
                    a_Team.LRGF += a_play.Contains("goal") && !a_play.Contains("shot") ? 1 : 0;
                }
                /* Shot is either too far, or out of the acceptable angle */
                else
                {
                    a_Team.LDSF++;
                    a_Team.LDGF += a_play.Contains("goal") && !a_play.Contains("shot") ? 1 : 0;
                }
            }
            /* Shot out of offensive zone or behind the net */
            else
            {
                a_Team.LDSF++;
                a_Team.LDGF += a_play.Contains("goal") && !a_play.Contains("shot") ? 1 : 0;
            }
        }

        /// <summary>
        /// Uses law of cosines to get a shot angle
        /// </summary>
        /// <param name="a_netLocation"> (x, y) coordinate of the net </param>
        /// <param name="a_midBlueLine"> (x, y) coordinate of the middle of the blueline </param>
        /// <param name="a_shotCoord"> (x, y) coordinate of where a shot was taken from </param>
        /// <returns> double: shot angle in degrees </returns>
        private double GetShotAngle(int[] a_netLocation, int[] a_midBlueLine, int[] a_shotCoord)
        {
            /* Law of Cosines */
            double a = GetDistance(a_netLocation, a_midBlueLine);
            double b = GetDistance(a_netLocation, a_shotCoord);
            double c = GetDistance(a_midBlueLine, a_shotCoord);

            double numerator = (a * a) + (b * b) - (c * c);
            double denominator = 2 * a * b;
            double fraction = numerator / denominator;

            /* Return the angle in degrees*/
            return Math.Acos(fraction) * (180 / Math.PI);
        }

        /// <summary>
        /// This function calculates the distance between two points.
        /// </summary>
        /// <param name="a_pointA"> first (x, y) pair </param>
        /// <param name="a_pointB"> second (x, y) pair </param>
        /// <returns> Distance between point a and b as double </returns>
        private double GetDistance(int[] a_pointA, int[] a_pointB)
        {
            return Math.Sqrt(Math.Pow(a_pointA[0] - a_pointB[0], 2) + Math.Pow(a_pointA[1] - a_pointB[1], 2));
        }

        /// <summary>
        /// This function parses a string form of a date into a DateOnly object.
        /// </summary>
        /// <param name="a_dateString"> date as a string</param>
        /// <returns> DateOnly version of date string </returns>
        /// <exception cref="ArgumentException"> when string is not formatted correctly </exception>
        private static DateOnly StringToDateOnly(string a_dateString)
        {
            if (DateOnly.TryParse(a_dateString, out DateOnly date))
            {
                return date;
            }

            throw new ArgumentException($"Invalid date format: {a_dateString}");
        }

        /// <summary>
        /// Calls different GetSeasonEnd functions based on the type of value passed
        /// </summary>
        /// <param name="a_value"> object deciding which function is called. </param>
        /// <returns>DateTime: Season end date</returns>
        /// <exception cref="Exception"> type other than DateTime or int passed in </exception>
        public async Task<DateTime> GetSeasonEnd(object a_value)
        {
            switch (a_value)
            {
                case int intVal:
                    return await GetSeasonEnd(intVal);

                case DateTime dateVal:
                    return await GetSeasonEnd(dateVal);

                default:
                    throw new Exception("Unsupported type passed to GetSeasonEnd");
            }
        }

    }
}