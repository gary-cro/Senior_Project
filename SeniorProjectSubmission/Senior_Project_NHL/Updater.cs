namespace Senior_Project_NHL
{

    /// <summary>
    /// Updater: Updates the database and retrains the models every 2 hours, calls for new game predictions to be made and stored in the database
    /// <br/>Ref: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-9.0&tabs=net-cli
    /// </summary>
    /// <param name="m_db"> Database object, used to make calls for updates </param>
    public class Updater(Database m_db) : BackgroundService
    {
        private static bool m_Updating = false;
        private Predictor? m_loadPredictorData;
        private readonly MLModel m_model = new MLModel(m_db);

        /*Called on startup*/
        public override async Task StartAsync(CancellationToken cancellationToken)
        {

            /* These models only get loaded once */
            m_model.TrainDTWModel();
            m_model.TrainGFxModel();

            /* These models will be re-trained if new data is found in the database */
            m_model.TrainWLModel();
            await m_model.TrainPlayerGoalModel();
            m_model.TrainScoreModel();

            /* Load the models for predictions */
            m_loadPredictorData = new();

            await base.StartAsync(cancellationToken);
        }

        /// <summary>
        /// 
        /// Background service that runs every 2 hours,
        /// Checks if new data is available in the database
        /// W-L model, PlayerGoal model and Score model are re-trained if new data is found
        /// New predictions for todays games are stored in the database if they were not already made
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {                

                /*Try to look for new data and update the database*/
                if (await m_db.Update())
                {
                    /*If update resulted in rows added, model needs to be retrained*/

                    /* Make models unavailable for predictions */
                    m_Updating = true;

                    /*Models that need to be (re-)trained*/
                    m_model.TrainWLModel();
                    await m_model.TrainPlayerGoalModel();
                    m_model.TrainScoreModel();

                    /*reload models for predictions*/
                    m_loadPredictorData = new();
                    m_loadPredictorData.LoadModels();

                    /* Make models available again */
                    m_Updating = false;

                }

                /*Store the predictions in the database*/
                await m_db.StorePredictions();

                /*Sleep for 2 hours*/
                await Task.Delay(TimeSpan.FromHours(2), token);
            }
        }

        /// <summary>
        /// Check if the models are being updated
        /// </summary>
        /// <returns>True while models update, false while models are updating</returns>
        public static bool IsUpdating()
        {
            return m_Updating;
        }

        /*Called on shutdown*/
        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            await base.StopAsync(cancellationToken);
        }
    }
}
