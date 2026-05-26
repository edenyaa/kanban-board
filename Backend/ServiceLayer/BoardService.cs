
using IntroSE.Kanban.Backend.BusinessLayer;
using log4net;
using System.Text.Json;
using System;
using System.Collections.Generic;
using log4net.Config;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Xml.Linq;

namespace IntroSE.Kanban.Backend.ServiceLayer
{



    public class BoardService
    {
        internal BoardFacade Bf { get; set; }

        private static readonly ILog Logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);
        internal BoardService(BoardFacade bf)
        {
            Bf = bf;
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));

        }

        /// <summary>
        /// Deletes an existing board with the provided board name.
        /// </summary>
        /// <param name="boardName">The name of the board to be deleted.</param>
        /// <param name="emailOwner">The email of the user who owns the board.</param>
        ///  <param name="actorEmail">The email of the user who try to delete the board.</param>
        /// <returns> A string indicating the result of the board deletion. 
        /// The response indicates success if the board is successfully deleted, otherwise it indicates failure.</returns>
        public string DeleteBoard(string boardName,string email,string actorEmail)
        {
            try
            {

                Bf.DeleteBoard(boardName,email,actorEmail);

                Logger.Info($"Board named : {boardName} deleted successfully.");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to delete board named : {boardName}. Error: {e.Message}");
                return JsonSerializer.Serialize(new Response(e.Message));
            }
        }
        public string GetBoardMembers(int boardId)
        {
            try
            {
                string[] members = Bf.GetBoardMembers(boardId).ToArray();
                Logger.Info($"success GetBoardMembers to: {boardId}");
                return JsonSerializer.Serialize(new Response(null, members));
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to get board members. Error: {e.Message}");
                return null;
            }
        }
        /// <summary>
        /// Join to an existing Board by providing board name,owner name and user email.
        /// </summary>
        /// <param name="boardName">The name of the board to be Joined.</param>
        /// <param name="ownerEmail">The email of the user who owns the board.</param>
        ///  <param name="actorEmail">The email of the user who want to join the board.</param>  
        /// <returns> A string indicating the result of try to join the board. 
        /// The response indicates success if the user is successfully Joined, otherwise error message.</returns>
        public string JoinBoard(int boardId, string actorEmail)
        {
            try
            {
                Bf.JoinBoard(boardId, actorEmail);
                Logger.Info($"User with email: {actorEmail} joined board with id : {boardId} successfully.");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to join board id : {boardId}. Error: {e.Message}");
                return JsonSerializer.Serialize(new Response(e.Message));
            }
         
        }
        /// <summary>
        /// Leave to an existing Board by providing board name,owner name and user email.
        /// </summary>
        /// <param name="boardName">The name of the board to be Joined.</param>
        /// <param name="ownerEmail">The email of the user who owns the board.</param>
        ///  <param name="actorEmail">The email of the user who want to Leave the board.</param>  
        /// <returns> A string indicating the result of try to Leave the board. 
        /// The response indicates success if the user is successfully Left, otherwise error message.</returns>
        public string LeaveBoard(string email, int boardID)
        {
          
            try 
            {
                Bf.LeaveBoard(email,boardID);
                Logger.Info($"User with email: {email} left board number : {boardID} successfully.");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to leave board number : {boardID}. Error: {e.Message}");
                return JsonSerializer.Serialize(new Response(e.Message));

            }
        }

        /// <summary>
        /// transfer ownership of an existing Board by providing board name,owner name and user email to another user.
        /// </summary>
        /// <param name="boardName">The name of the board to be transfer.</param>
        /// <param name="ownerEmail">The email of the user who owns the board.</param>
        ///  <param name="newOwner">The email of the user who want to be the new owner of the board.</param>  
        /// <returns> A string indicating the result oft the transfer. 
        /// The response indicates success if the user is successfully own the board, otherwise error message.</returns>
        public string TransferOwnerShip(string boardName, string ownerEmail, string newOwner)
        {
            try
            {
                Bf.TransferOwnership(boardName, ownerEmail, newOwner);
                Logger.Info($"User with email: {ownerEmail} Transfer ownership of board named : {boardName} to {newOwner} successfully.");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to transfer ownership of board named : {boardName}. Error: {e.Message}");
                return JsonSerializer.Serialize(new Response(e.Message));
            }
            
        }
        /// <summary>
        /// Load all the data from the data base regarding to board task and colum.
        /// </summary>
        /// <returns>A string indicating the result of the board creation. 
        /// The response indicates success if the board is successfully created,  otherwise it indicates failure.</returns>
        public string LoadData()
        {
            try
            {
                Bf.LoadData();
                Logger.Info($"Data loaded successfully.");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to load data. Error: {e.Message}");
                return JsonSerializer.Serialize(new Response(e.Message));
            }

         
        }






        /// <summary>
        /// Creates a new board with the provided name.
        /// </summary>
        /// <param name="boardName">The name of the board to be created.</param>
        /// <param name="email">The email of the user who owns the board.</param>
        /// <returns>A string indicating the result of the board creation. 
        /// The response indicates success if the board is successfully created,  otherwise it indicates failure.</returns>
        public string CreateBoard(string boardName, string email)
        {

            try
            {
                Bf.CreateBoard(boardName, email);
                Logger.Info($"Board named : {boardName} created successfully.");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to create board named : {boardName}. Error: {e.Message}");
                return JsonSerializer.Serialize(new Response(e.Message));

            }


        }
        /// <summary>
        /// Changes the name of an existing board with the provided board name.
        /// </summary>
        /// <param name="newBoardName">The new name for the board.</param>
        /// <param name="oldBoardName">The current name of the board.</param>
        /// <param name="email">The email of the user who owns the board.</param>
        /// <returns>A string indicating the result of the board name change.
        /// The response indicates success if the board name is successfully changed, otherwise it indicates failure.</returns>
        public string GetBoardName(int boardId)
        {
            try
            {
                string name=Bf.GetBoardNameByID(boardId);


                Logger.Info($"get board Name :{name}");
                return JsonSerializer.Serialize(new Response(null,name));
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to get board name Error: {e.Message}");
                return JsonSerializer.Serialize(new Response(e.Message));
            }
        }
        /// <summary>
        /// Edits the name of a board for a specified user.
        /// </summary>
        /// <param name="newBoardName">The new name to assign to the board.</param>
        /// <param name="oldBoardName">The current name of the board to be changed.</param>
        /// <param name="email">The email of the user making the request.</param>
        /// <returns>A JSON string representation of the response.</returns>
        public string EditBoardName(string newBoardName, string oldBoardName, string email)
        {
            try
            {
                Bf.EditBoardName(newBoardName, oldBoardName, email);

                Logger.Info($"Board name changed to : {newBoardName} successfully.");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to change board named to : {newBoardName}. Error: {e.Message}");
                return JsonSerializer.Serialize(new Response(e.Message));
            }
        }
        /// <summary>
        /// Retrieves the column limit for the specified column in a board.
        /// </summary>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="email">The email of the user requesting the column limit.</param>
        /// <param name="columnOrdinal">The ordinal (index) of the column.</param>
        /// <returns>A JSON serialized string representing the column limit or an error message.</returns>
        public string GetColumnLimit(string boardName, string email, int columnOrdinal)
        {

            try
            {

                int limit = Bf.GetColumnLimit(boardName, email, columnOrdinal);
                Logger.Info($"Column limit of column {columnOrdinal} in board {boardName} is {limit}.");
                return JsonSerializer.Serialize(new Response(limit));

            }
            catch (Exception e)
            {
                Logger.Error($"Failed to get column limit of column {columnOrdinal} in board {boardName}. Error: {e.Message}");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));

            }
        }
        /// <summary>
        /// Sets the column limit for the specified column in a board.
        /// </summary>
        /// <param name="email">The email of the user performing the action.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal (index) of the column.</param>
        /// <param name="limit">The new limit to set for the column.</param>
        /// <returns>A JSON serialized string representing a success response or an error message.</returns>
        public string LimitColumn(string email, string boardName, int columnOrdinal, int limit)
        {

            try
            {
                Bf.LimitColumn(email, boardName, columnOrdinal, limit);
                Logger.Info($"success LimitColumn to: {limit}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to set column limit {limit} of column {columnOrdinal} in board {boardName}. Error: {e.Message}");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }
        /// <summary>
        /// Retrieves the name of the specified column in a board.
        /// </summary>
        /// <param name="email">The email of the user requesting the column name.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal (index) of the column.</param>
        /// <returns>A JSON serialized string representing the column name or an error message.</returns>
        public string GetColumnName(string email, string boardName, int columnOrdinal)
        {

            try
            {
                string columnName = Bf.GetColumnName(email, boardName, columnOrdinal);
                Logger.Info($"success GetColumnName to: {columnOrdinal}");
                return JsonSerializer.Serialize(new Response( null,columnName));
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to get column name of column {columnOrdinal} in board {boardName}. Error: {e.Message}");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }
        /// <summary>
        /// Retrieves the specified column in a board.
        /// </summary>
        /// <param name="email">The email of the user requesting the column.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal (index) of the column.</param>
        /// <returns>A JSON serialized string representing the column object or an error message.</returns>
        public string GetColumn(string email, string boardName, int columnOrdinal)
        {
            try
            {
                Column column = Bf.GetColumn(email, boardName, columnOrdinal);

                Logger.Info($"success GetColumn to: {columnOrdinal}");
                return JsonSerializer.Serialize(new Response(ConvertColumnToTaskSlArray(column._tasks)));
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to get column {columnOrdinal} in board {boardName}. Error: {e.Message}");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }

        /// <summary>
        /// Retrieves tasks from a specific column of a board.
        /// </summary>
        /// <param name="email">The email of the user.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The index of the column.</param>
        /// <returns>A list of tasks in the specified column.</returns>
        public List<TaskSl> GetColumnTasks(string email, string boardName, int columnOrdinal)
        {
            try
            {
                var column = Bf.GetColumn(email, boardName, columnOrdinal);
                if (column == null)
                {
                    throw new Exception("Column not found");
                }

                List<TaskSl> taskSlList = column.GetTasks().Select(t => new TaskSl(t)).ToList();
                return taskSlList;
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to retrieve tasks from board '{boardName}', column '{columnOrdinal}': {ex.Message}");
                return new List<TaskSl>(); // Return an empty list if an error occurs
            }
        }
        /// <summary>
        /// Deletes all data related to boards using the board factory.
        /// </summary>
        public void DeleteData()
        {
            Bf.DeleteData();
        }


        /// <summary>
        /// Converts a list of TaskBL objects to an array of TaskSl objects.
        /// </summary>
        /// <param name="arrTaskBl">The list of TaskBL objects to convert.</param>
        /// <returns>An array of TaskSl objects.</returns>
        private TaskSl[] ConvertColumnToTaskSlArray(List<TaskBL> arrTaskBl)
        {
            var arrTaskSl = new TaskSl[arrTaskBl.Count];
            for (int i = 0; i < arrTaskBl.Count; i++)
            {
                arrTaskSl[i] = new TaskSl(arrTaskBl[i]);
            }
            return arrTaskSl;
        }
        /// <summary>
        /// Retrieves in-progress tasks for the specified email.
        /// </summary>
        /// <param name="email">The email of the user whose in-progress tasks are to be retrieved.</param>
        /// <returns>A JSON serialized string representing a list of in-progress tasks or an error message.</returns>

        public string InProgressTasks(string email)
        {
            try
            {
                List<TaskBL> listTasks = Bf.InProgressTasks(email);
                Logger.Info($"success InProgressTasks to: {email}");
                return JsonSerializer.Serialize(new Response(null,ConvertColumnToTaskSlArray(listTasks) ));
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to get in progress tasks. Error: {e.Message}");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }

        }
        public string GetBoardOwner(int boardId)
        {
            try
            {
                string owner = Bf.GetBoardOwner(boardId);
                Logger.Info($"success GetBoardOwner to: {boardId}");
                return JsonSerializer.Serialize(new Response(null, owner));
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to get board owner. Error: {e.Message}");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }

        /// <summary>
        /// Retrieves a list of board IDs that the user is associated with.
        /// </summary>
        /// <param name="email">The email of the user.</param>
        /// <returns>A JSON serialized string containing the list of board IDs, wrapped in a Response object.</returns>
        public string GetUserBoards(string email)
        {
            try
            {
                // Retrieve the list of board IDs associated with the user's email
                List<int> listBoards = Bf.GetAllUserBoardsId(email);

                // Log successful retrieval of user boards
                Logger.Info($"Successfully retrieved boards for user: {email}");

                // Return JSON serialized response with the list of board IDs
                return JsonSerializer.Serialize(new Response(null, listBoards));
            }
            catch (Exception e)
            {
                // Log error if failed to retrieve user boards
                Logger.Error($"Failed to get user boards. Error: {e.Message}");

                // Return JSON serialized response with the error message
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }
    }
}


