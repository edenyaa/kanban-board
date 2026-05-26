using System;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer;
using log4net;

namespace IntroSE.Kanban.Backend.ServiceLayer
{

    public class ServiceFactory
    {
        private static readonly ILog Logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);

        public BoardService BS { get; set; }
        public TaskService TS { get; set; }
        public UserService US { get; set; }

        public ServiceFactory()
        {
            var userFacade = new UserFacade();
            var boardFacade = new BoardFacade(userFacade);

            BS = new BoardService(boardFacade);
            TS = new TaskService(boardFacade);
            US = new UserService(userFacade);
        }
        /// <summary>
        /// Loads data for users and boards.
        /// </summary>
        /// <returns>A JSON serialized string representing the operation's success or failure, wrapped in a Response object.</returns>
        public string LoadData()
        {
            try
            {
                // Load data for users and boards
                US.LoadData(); // Assuming US and BS are instances or references to UserBL and BoardBL classes respectively
                BS.LoadData(); // Adjust according to your actual implementation

                // Return success response
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                // Log and return error message in case of exception
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }
        /// <summary>
        /// Deletes all persisted data for users and boards.
        /// </summary>
        /// <returns>A JSON serialized string representing the operation's success or failure, wrapped in a Response object.</returns>
        public string DeleteData()
        {
            try
            {
                // Delete all persisted data for users and boards
                US.DeleteData(); // Assuming US and BS are instances or references to UserBL and BoardBL classes respectively
                BS.DeleteData(); // Adjust according to your actual implementation

                // Log success and return success response
                Logger.Info($"Deleted all persisted data.");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                // Log error and return error message in case of exception
                Logger.Error($"Failed to delete all data. Error: {e.Message}");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }

    }
}