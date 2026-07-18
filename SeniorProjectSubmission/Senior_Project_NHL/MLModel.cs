using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers.FastTree;

namespace Senior_Project_NHL
{

    /// <summary>
    /// This class is used to train the ML predictor models using the Microsoft ML.NET library.
    /// <br/>
    /// Models: Win-Loss, Deserved to Win, Home Score, Away Score, Expected Goals for Home and Away teams, Player scoring prediction
    /// <br/>
    /// https://learn.microsoft.com/en-us/dotnet/api/microsoft.ml?view=ml-dotnet-preview
    /// </summary>
    public class MLModel
    {
        private readonly MLContext m_MlContext;
        private readonly Database m_Db;
        private readonly string m_WLModelPath = "MLModels/nhl_model.zip";
        private readonly string m_DTWModelPath = "MLModels/DTW_nhl_model.zip";

        private readonly string m_HomeModelPath = "MLModels/home_nhl_model.zip";
        private readonly string m_AwayModelPath = "MLModels/away_nhl_model.zip";

        private readonly string m_HGFxModelPath = "MLModels/HGFx_nhl_model.zip";
        private readonly string m_AGFxModelPath = "MLModels/AGFx_nhl_model.zip";

        private readonly string m_PlayerGoalModelPath = "MLModels/Player_Goal_Model.zip";

        /* Establishes connection with database and starts a new ML model */
        public MLModel(Database a_db)
        {
            m_MlContext = new MLContext(seed: 120);
            this.m_Db = a_db;
        }

        /// <summary>
        /// Excludes FullBoxscoreData rows from all but one season
        /// </summary>
        /// <param name="a_game"> Boxscore data on a game </param>
        /// <returns> true if game belongs to 2023 season, false other wise</returns>
        private static bool DataExceptions(FullBoxscoreData a_game)
        {
            return ((int)(a_game.GameId / 1000000)) >= 2024 && ((int)(a_game.GameId / 1000000)) < 2023;
        }

        /// <summary>
        /// Trains the Win-Loss model, which predicts if the home team will win a game based on the data from the database
        /// </summary>
        public void TrainWLModel()
        {
            /* Load data from the database */
            List<GameData> games = m_Db.LoadGameData(a_EvalData: false);

            if (games.Count == 0)
            {
                return;
            }

            /* Convert List<GameData> to IDataView */
            IDataView dataView = m_MlContext.Data.LoadFromEnumerable(games);

            /* Hyperparameters: can adjust how the model reacts to features */ 
            FastTreeBinaryTrainer.Options options = new FastTreeBinaryTrainer.Options
            {
                LabelColumnName = "HomeWin",
                FeatureColumnName = "Features",

                /* Over-Learning/underfit prevention */
                NumberOfTrees = 1150,

                LearningRate = 0.05,

                MinimumExampleCountPerLeaf = 75,


                /* options that help with overfit */
                Shrinkage = 0.45,

                FeatureReusePenalty = 1
            };

            /*
             * Define the training pipeline
             * Concatenate Features, variables used to make predictions
             * Process data with NormalizeMinMax, normalizing based on observed minimum and maximum of data
             * Train model with FastTree
            */
            var pipeline = m_MlContext.Transforms.CopyColumns("Label", "HomeWin")
                .Append(m_MlContext.Transforms.Concatenate("Features",
                "HomeAvgGoals", "HomeAvgSog", "HomeGiveawaysAvg", "HomeTakeawaysAvg",
                "HomePimsAvg", "HomeHitsAvg", "HomeBlocksAvg", "HomeGAAvg", "HomeSVPctg", "HomeFaceoffPctg",
                "HomeHDSFA", "HomeMDSFA", "HomeLRSFA", "HomeLDSFA", "HomeHDGFA", "HomeMDGFA", "HomeLRGFA",
                "HomeLDGFA", "HomeHDSAA", "HomeMDSAA", "HomeLRSAA", "HomeLDSAA", "HomeHDGAA", "HomeMDGAA",
                "HomeLRGAA", "HomeLDGAA", "HomeWinPctg", "HomeL10WinPctg", "HomeAsHomeWPctg",
                "AwayAvgGoals", "AwayAvgSog", "AwayGiveawaysAvg", "AwayTakeawaysAvg",
                "AwayPimsAvg", "AwayHitsAvg", "AwayBlocksAvg", "AwayGAAvg", "AwaySVPctg", "AwayFaceoffPctg",
                "AwayHDSFA", "AwayMDSFA", "AwayLRSFA", "AwayLDSFA", "AwayHDGFA", "AwayMDGFA", "AwayLRGFA",
                "AwayLDGFA", "AwayHDSAA", "AwayMDSAA", "AwayLRSAA", "AwayLDSAA", "AwayHDGAA", "AwayMDGAA",
                "AwayLRGAA", "AwayLDGAA", "AwayWinPctg", "AwayL10WinPctg", "AwayAsAwayWPctg",
                "HomePPGAvg", "AwayPPGAvg",
                "HomeSHGAvg", "AwaySHGAvg",
                "HomePKAvg", "AwayPKAvg"))
                .Append(m_MlContext.Transforms.NormalizeMinMax("Features"))
                .Append(m_MlContext.BinaryClassification.Trainers.FastTree(options));


            /* Train the model */
            var model = pipeline.Fit(dataView);

            EnsureModelDirectoryExists(m_WLModelPath);

            /* Save the trained model */
            m_MlContext.Model.Save(model, dataView.Schema, m_WLModelPath);

        }

        /// <summary>
        /// Training for the Deserved to Win model, decides if the home team deserved to win based on the boxscore data
        /// </summary>
        public void TrainDTWModel()
        {
            List<FullBoxscoreData> fullBoxscoreDatas = m_Db.LoadFullBoxscoreData();

            /* Focus on a single season (2023) */
            fullBoxscoreDatas.RemoveAll(DataExceptions);

            /* Convert List<FullBoxscoreData> to IDataView */
            IDataView dataView = m_MlContext.Data.LoadFromEnumerable(fullBoxscoreDatas);

            /* Hyperparameters: can adjust how the model reacts to features */
            FastTreeBinaryTrainer.Options options = new FastTreeBinaryTrainer.Options
            {
                LabelColumnName = "HomeWin",
                FeatureColumnName = "Features",

                /* help with underfit */
                NumberOfTrees = 600,

                LearningRate = 0.15,

                MinimumExampleCountPerLeaf = 50,

                /* options that help with overfit */

                FeatureReusePenalty = 0.2,
            };

            /* Define the training pipeline */
            var pipeline = m_MlContext.Transforms.Concatenate("Features",
                "H_SOG", "H_Giveaways", "H_Takeaways", "H_Pims",
                "H_Hits", "H_Blocks", "H_FOWinPctg", "H_HighDangerSF", "H_MediumDangerSF",
                "A_SOG", "A_Giveaways", "A_Takeaways", "A_Pims",
                "A_Hits", "A_Blocks", "A_FOWinPctg", "A_HighDangerSF", "A_MediumDangerSF")
                .Append(m_MlContext.Transforms.NormalizeMinMax("Features"))
                .Append(m_MlContext.BinaryClassification.Trainers.FastTree(options));

            /* Train the model */
            var model = pipeline.Fit(dataView);

            EnsureModelDirectoryExists(m_DTWModelPath);

            /* Save the trained model */
            m_MlContext.Model.Save(model, dataView.Schema, m_DTWModelPath);
        }

        /// <summary>
        /// Training for the score models, predicts the scores of the home and away team for a game
        /// </summary>
        public void TrainScoreModel()
        {
            /* Load data from the database */
            List<GameData> games = m_Db.LoadGameData();

            /* Do not train if there are no games from the database */
            if (games.Count == 0)
            {
                return;
            }

            /* Convert List<GameData> to IDataView */
            IDataView dataView = m_MlContext.Data.LoadFromEnumerable(games);


            /*
             * Hyperparameters for training the home and away models
             * No tuning needed for these models
             */
            FastTreeRegressionTrainer.Options homeOptions = new FastTreeRegressionTrainer.Options()
            {
                FeatureColumnName = "Features",
                LabelColumnName = "HomeScore",

            };

            FastTreeRegressionTrainer.Options awayOptions = new FastTreeRegressionTrainer.Options()
            {
                FeatureColumnName = "Features",
                LabelColumnName = "AwayScore",

            };

            /* Features shared by both models */
            List<string> sharedFeatures = ["HomeAvgGoals", "HomeAvgSog", "HomeTakeawaysAvg",
                "HomePimsAvg", "HomeBlocksAvg", "HomeGAAvg", "HomeSVPctg", "HomeFaceoffPctg",
                "HomeHDSFA", "HomeMDSFA", "HomeLRSFA", "HomeLDSFA",
                "HomeHDSAA", "HomeMDSAA", "HomeLRSAA", "HomeLDSAA",
                "HomeWinPctg", "HomeL10WinPctg", "HomeAsHomeWPctg",

                "AwayAvgGoals", "AwayAvgSog", "AwayTakeawaysAvg",
                "AwayPimsAvg", "AwayBlocksAvg", "AwayGAAvg", "AwaySVPctg", "AwayFaceoffPctg",
                "AwayHDSFA", "AwayMDSFA", "AwayLRSFA", "AwayLDSFA",
                "AwayHDSAA", "AwayMDSAA", "AwayLRSAA", "AwayLDSAA",
                "AwayWinPctg", "AwayL10WinPctg", "AwayAsAwayWPctg",

                "HomePPGAvg", "AwayPPGAvg",
                "HomeSHGAvg", "AwaySHGAvg",
                "HomePKAvg", "AwayPKAvg"];

            /* Add the feature for the home model */
            sharedFeatures.Add("HomeWinFeature");
            string[] homeFeatures = [.. sharedFeatures];

            sharedFeatures.Remove("HomeWinFeature");

            /* Add the feature for the away model */
            sharedFeatures.Add("AwayWinFeature");
            string[] awayFeatures = [.. sharedFeatures];


            /* Define the training pipelines*/
            var homePrePipeline = m_MlContext.Transforms.Concatenate("Features", homeFeatures)
            .Append(m_MlContext.Transforms.NormalizeMinMax("Features"));

            var awayPrePipeline = m_MlContext.Transforms.Concatenate("Features", awayFeatures)
            .Append(m_MlContext.Transforms.NormalizeMinMax("Features"));

            /* Append the trainers to the pipelines */
            var homePipeline = homePrePipeline.Append(m_MlContext.Regression.Trainers.FastTree(homeOptions));
            var awayPipeline = awayPrePipeline.Append(m_MlContext.Regression.Trainers.FastTree(awayOptions));

            /* Train the models */
            var homeModel = homePipeline.Fit(dataView);
            var awayModel = awayPipeline.Fit(dataView);

            EnsureModelDirectoryExists(m_HomeModelPath);
            EnsureModelDirectoryExists(m_AwayModelPath);

            /* Save the trained models */
            m_MlContext.Model.Save(homeModel, dataView.Schema, m_HomeModelPath);
            m_MlContext.Model.Save(awayModel, dataView.Schema, m_AwayModelPath);

        }

        /// <summary>
        /// Training for the expected goals models, estimates the expected goals for the home and away team for a game
        /// </summary>
        public void TrainGFxModel()
        {
            List<FullBoxscoreData> fullBoxscoreDatas = m_Db.LoadFullBoxscoreData();

            /* Focus on a single season (2023) */
            fullBoxscoreDatas.RemoveAll(DataExceptions);

            /* Convert List<FullBoxscoreData> to IDataView */
            IDataView dataView = m_MlContext.Data.LoadFromEnumerable(fullBoxscoreDatas);

            /*
             * Hyperparameters for training the home and away models
             * No tuning needed for these models
             */
            FastTreeRegressionTrainer.Options homeOptions = new FastTreeRegressionTrainer.Options
            {
                FeatureColumnName = "Features",
                LabelColumnName = "H_Goals"
            };

            FastTreeRegressionTrainer.Options awayOptions = new FastTreeRegressionTrainer.Options
            {
                FeatureColumnName = "Features",
                LabelColumnName = "A_Goals"
            };

            /* Shared features for both models */
            List<string> sharedFeatures = ["H_SOG", "H_Giveaways", "H_Takeaways", "H_Pims",
                "H_Hits", "H_Blocks", "H_FOWinPctg", "H_HighDangerSF", "H_MediumDangerSF",
                "A_SOG", "A_Giveaways", "A_Takeaways", "A_Pims",
                "A_Hits", "A_Blocks", "A_FOWinPctg", "A_HighDangerSF", "A_MediumDangerSF"];

            /* Home model feature */
            sharedFeatures.Add("A_Goals");
            string[] homeFeatures = [.. sharedFeatures];
            sharedFeatures.Remove("A_Goals");

            /* Away model feature */
            sharedFeatures.Add("H_Goals");
            string[] awayFeatures = [.. sharedFeatures];

            /* Define the training pipelines */
            var homePrePipeline = m_MlContext.Transforms.Concatenate("Features", homeFeatures)
            .Append(m_MlContext.Transforms.NormalizeMinMax("Features"));

            var awayPrePipeline = m_MlContext.Transforms.Concatenate("Features", awayFeatures)
            .Append(m_MlContext.Transforms.NormalizeMinMax("Features"));

            /* Append the trainers to the pipelines */
            var homePipeline = homePrePipeline.Append(m_MlContext.Regression.Trainers.FastTree(homeOptions));
            var awayPipeline = awayPrePipeline.Append(m_MlContext.Regression.Trainers.FastTree(awayOptions));

            /* Train the models */
            var homeModel = homePipeline.Fit(dataView);
            var awayModel = awayPipeline.Fit(dataView);

            EnsureModelDirectoryExists(m_HGFxModelPath);
            EnsureModelDirectoryExists(m_AGFxModelPath);

            /* Save the trained model */
            m_MlContext.Model.Save(homeModel, dataView.Schema, m_HGFxModelPath);
            m_MlContext.Model.Save(awayModel, dataView.Schema, m_AGFxModelPath);
        }



        /// <summary>
        /// Training for the Player goal model, predicts if a player will score a goal in a game
        /// Can also work as a offensive rating for a player
        /// </summary>
        /// <returns> Task, no return </returns>
        public async Task TrainPlayerGoalModel()
        {
            /* Load data from the database. This is a heavy operation, so it will need to be awaited */
            List<PlayerAverageRow> playerAverageRows = await m_Db.SelectAllPlayerAverage();

            /* Remove players who have played less than 10 of 40 games */
            playerAverageRows.RemoveAll(p => p.GamePlayedPctg < 0.25);

            /* Convert List<PlayerAverageRow> to IDataView */
            IDataView dataView = m_MlContext.Data.LoadFromEnumerable(playerAverageRows);

            /*
             * Hyperparameters
             * Tuning needed for this model due to overfitting
             */
            FastTreeBinaryTrainer.Options options = new FastTreeBinaryTrainer.Options
            {
                LabelColumnName = "PlayerScored",
                FeatureColumnName = "Features",
                FeatureReusePenalty = 4, 
                MinimumExampleCountPerLeaf = 20,
                NumberOfTrees = 50,
                LearningRate = 0.1


            };
            /* Define the training pipeline */
            var pipeline = m_MlContext.Transforms.CopyColumns("Label", "PlayerScored")
                .Append(m_MlContext.Transforms.Concatenate("Features", "PositionCode",
                "AvgGoals", "AvgAssists", "AvgPoints", "AvgPM", "AvgPIMS", "AvgTOI",
                "AvgShots", "AvgShifts", "AvgGiveaways", "AvgTakeaways", "AvgTeamGoals", "GamePlayedPctg"))
                .Append(m_MlContext.Transforms.NormalizeMinMax("Features"))
                .Append(m_MlContext.BinaryClassification.Trainers.FastTree(options));

            /* Train the model */
            var model = pipeline.Fit(dataView);

            EnsureModelDirectoryExists(m_PlayerGoalModelPath);

            /* Save the trained model */
            m_MlContext.Model.Save(model, dataView.Schema, m_PlayerGoalModelPath);
        }

        /// <summary>
        /// Checks if the path for a model exists, if not, the directory storing the model is created.
        /// </summary>
        /// <param name="a_modelPath"> path for a model </param>
        private void EnsureModelDirectoryExists(string a_modelPath)
        {
            string fullPath = Path.Combine(Environment.CurrentDirectory, a_modelPath);
            string? directory = Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }


    }


    /// <summary>
    /// This class is used to hold on to a score prediction
    /// </summary>
    public class ScorePrediction
    {
        [ColumnName("Score")] public float Score { get; set; }

    }

    /// <summary>
    /// Used to hold on to the prediction of a game. Home win prediction, probability of winning, and confidence score
    /// </summary>
    public class GamePrediction
    {
        [ColumnName("PredictedLabel")] public bool PredictedWin { get; set; }
        [ColumnName("Probability")] public float Probability { get; set; }
        [ColumnName("Score")] public float Score { get; set; }
    }

    /// <summary>
    /// Used to hold on to the prediction of a player scoring a goal. Predicted goal, probability of scoring, confidence score, and the player's ID number
    /// </summary>
    public class PlayerGoalPrediction
    {
        [ColumnName("Probability")] public float Probability { get; set; }
        public int PlayerId { get; set; } = 0;
    }


    /// <summary>
    /// This class is used to make predictions using the trained models
    /// </summary>
    public class Predictor
    {
        private static readonly MLContext m_MlContext = new MLContext(seed: 120); 
        private static readonly string m_WLModelPath = "MLModels/nhl_model.zip";  
        private static readonly string m_DTWModelPath = "MLModels/DTW_nhl_model.zip";
        private static readonly string m_HomeModelPath = "MLModels/home_nhl_model.zip";
        private static readonly string m_AwayModelPath = "MLModels/away_nhl_model.zip";
        private static readonly string m_HGFxModelPath = "MLModels/HGFx_nhl_model.zip";
        private static readonly string m_AGFxModelPath = "MLModels/AGFx_nhl_model.zip";
        private static readonly string m_PlayerGoalModelPath = "MLModels/Player_Goal_Model.zip";

        private static ITransformer? m_WLModel;
        private static ITransformer? m_DTWModel;
        private static ITransformer? m_HomeModel;
        private static ITransformer? m_AwayModel;
        private static ITransformer? m_HomeGFxModel;
        private static ITransformer? m_AwayGFxModel;
        private static ITransformer? m_PlayerGoalModel;

        private static DateTime m_WLLastLoadedTime;
        private static DateTime m_DTWLastLoadedTime;
        private static DateTime m_HomeLastLoadedTime;
        private static DateTime m_AwayLastLoadedTime;
        private static DateTime m_HomeGFxLastLoadedTime;
        private static DateTime m_AwayGFxLastLoadedTime;
        private static DateTime m_PlayerGoalLastLoadedTime;

        /// <summary>
        /// Constructor - loads the models if they are not already loaded
        /// </summary>
        public Predictor()
        {
            if (m_WLModel == null || m_DTWModel == null || m_HomeModel == null || m_AwayModel == null || m_HomeGFxModel == null || m_AwayGFxModel == null || m_PlayerGoalModel == null) {
                LoadModels();
            }
        }

        /// <summary>
        /// Model gets loaded if there is no model in this class
        /// Model gets reloaded if it has been updated
        /// </summary>
        public void LoadModels()
        {
            LoadModelIfNeeded(m_WLModelPath, ref m_WLModel, ref m_WLLastLoadedTime);
            LoadModelIfNeeded(m_DTWModelPath, ref m_DTWModel, ref m_DTWLastLoadedTime);
            LoadModelIfNeeded(m_HomeModelPath, ref m_HomeModel, ref m_HomeLastLoadedTime);
            LoadModelIfNeeded(m_AwayModelPath, ref m_AwayModel, ref m_AwayLastLoadedTime);
            LoadModelIfNeeded(m_HGFxModelPath, ref m_HomeGFxModel, ref m_HomeGFxLastLoadedTime);
            LoadModelIfNeeded(m_AGFxModelPath, ref m_AwayGFxModel, ref m_AwayGFxLastLoadedTime);
            LoadModelIfNeeded(m_PlayerGoalModelPath, ref m_PlayerGoalModel, ref m_PlayerGoalLastLoadedTime);
        }

        /// <summary>
        /// Loads the model if it is not already loaded or if the model has been updated
        /// </summary>
        /// <param name="a_modelPath"> string location of model </param>
        /// <param name="a_model"> reference of the model </param>
        /// <param name="a_lastLoadedTime"> reference of the models last load time </param>
        private void LoadModelIfNeeded(string a_modelPath, ref ITransformer? a_model, ref DateTime a_lastLoadedTime)
        {
            DateTime lastModified = File.GetLastWriteTime(a_modelPath);
            if (a_model == null || lastModified > a_lastLoadedTime)
            {
                DataViewSchema dataView;
                a_model = m_MlContext.Model.Load(a_modelPath, out dataView);
                a_lastLoadedTime = lastModified;
            }
        }


        /// <summary>
        /// Predicts the outcome of a game based on the data from the database
        /// </summary>
        /// <param name="a_game"> Data on teams going into a game </param>
        /// <returns> Prediction for the game, probability, and confidence score </returns>
        public GamePrediction PredictGameOutcome(GameData a_game)
        {
            PredictionEngine<GameData, GamePrediction> predictionEngine = m_MlContext.Model.CreatePredictionEngine<GameData, GamePrediction>(m_WLModel);
            GamePrediction prediction = predictionEngine.Predict(a_game);
            return prediction;
        }

        /// <summary>
        /// Predicts who should have won a game based on the boxscore data
        /// </summary>
        /// <param name="a_fullBoxscoreData"> Boxscore from a game </param>
        /// <returns> Prediction of who should have won the game, probability, and confidence score </returns>
        public GamePrediction GetDeservedToWin(FullBoxscoreData a_fullBoxscoreData)
        {
            PredictionEngine<FullBoxscoreData, GamePrediction> predictionEngine = m_MlContext.Model.CreatePredictionEngine<FullBoxscoreData, GamePrediction>(m_DTWModel);
            GamePrediction prediction = predictionEngine.Predict(a_fullBoxscoreData);
            return prediction;
        }

        /// <summary>
        /// score prediction for the home team based on the data from the database
        /// </summary>
        /// <param name="a_game"> Data on teams going into a game </param>
        /// <returns> Score prediction for the home team </returns>
        public ScorePrediction GetHomeScore(GameData a_game)
        {
            PredictionEngine<GameData, ScorePrediction> predictionEngine = m_MlContext.Model.CreatePredictionEngine<GameData, ScorePrediction>(m_HomeModel);
            ScorePrediction prediction = predictionEngine.Predict(a_game);
            return prediction;
        }

        /// <summary>
        /// Returns the score prediction for the away team based on the data from the database
        /// </summary>
        /// <param name="a_game"> Data on teams going into a game </param>
        /// <returns> Score prediction for the away team </returns>
        public ScorePrediction GetAwayScore(GameData a_game)
        {
            PredictionEngine<GameData, ScorePrediction> predictionEngine = m_MlContext.Model.CreatePredictionEngine<GameData, ScorePrediction>(m_AwayModel);
            ScorePrediction prediction = predictionEngine.Predict(a_game);
            return prediction;
        }

        /// <summary>
        /// Predicts the expected goals for the home team based on the boxscore data
        /// </summary>
        /// <param name="a_fullBoxscoreData"> boxscore from a game </param>
        /// <returns> the predicted expected goals for the home team </returns>
        public ScorePrediction GetHomeGFx(FullBoxscoreData a_fullBoxscoreData)
        {
            PredictionEngine<FullBoxscoreData, ScorePrediction> predictionEngine = m_MlContext.Model.CreatePredictionEngine<FullBoxscoreData, ScorePrediction>(m_HomeGFxModel);
            ScorePrediction prediction = predictionEngine.Predict(a_fullBoxscoreData);
            return prediction;
        }

        /// <summary>
        /// Predicts the expected goals for the away team based on the boxscore data
        /// </summary>
        /// <param name="a_fullBoxscoreData"> boxscore from a game </param>
        /// <returns> the predicted expected goals for the away team </returns>
        public ScorePrediction GetAwayGFx(FullBoxscoreData a_fullBoxscoreData)
        {
            PredictionEngine<FullBoxscoreData, ScorePrediction> predictionEngine = m_MlContext.Model.CreatePredictionEngine<FullBoxscoreData, ScorePrediction>(m_AwayGFxModel);
            ScorePrediction prediction = predictionEngine.Predict(a_fullBoxscoreData);
            return prediction;
        }

        /// <summary>
        /// Predicts if players in a game will score a goal based on the data from the database
        /// </summary>
        /// <param name="a_player"> list of players and their stats in their last 40 games </param>
        /// <returns> Goal scoring predictions for players, probabilities, and confidence scores </returns>
        public List<PlayerGoalPrediction> PredictPlayerGoal(List<PlayerAverageRow> a_player)
        {
            PredictionEngine<PlayerAverageRow, PlayerGoalPrediction> predictionEngine = m_MlContext.Model.CreatePredictionEngine<PlayerAverageRow, PlayerGoalPrediction>(m_PlayerGoalModel);
            List<PlayerGoalPrediction> predictions = new List<PlayerGoalPrediction>();
            foreach (PlayerAverageRow playerRow in a_player)
            {
                PlayerGoalPrediction prediction = predictionEngine.Predict(playerRow);
                prediction.PlayerId = playerRow.PlayerID;
                predictions.Add(prediction);
            }
            return predictions;
        }
    }
}
