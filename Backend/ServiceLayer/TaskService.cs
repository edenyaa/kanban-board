using IntroSE.Kanban.Backend.BusinessLayer;
using Microsoft.VisualBasic;
using log4net;
using System.Text.Json;
using System;
using log4net.Config;
using System.IO;
using System.Reflection;


namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class TaskService
    {
        private static readonly ILog logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);
        private BoardFacade bf;
        /* TASkBL
         string taskId;
          string title;
          string body;
          string boardName;
          DateAndTime creationTime;
          DateAndTime duoDate;
  */


        public TaskService() { }

        internal TaskService(BoardFacade bf)
        {
            this.bf = bf;
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));
        }

        /// <summary> Creates a new task in the specified board with the provided title, body, and due date. </summary>
        /// <param name="title">The title of the task to be created.</param>
        /// <param name="description">The body or description of the task to be created.</param>
        /// <param name="dueDate">The due date and time for the task.</param>
        /// <param name="boardName">The name of the board where the task will be created.</param>
        /// <param name="ownerEmail">The email of the board owner the task will be in is board.</param>
        /// <param name="emailAssign">The email of the user that will be  where the task will be created.</param>
        ///
        /// 
        /// <returns>A string indicating the result of the task creation. The response indicates success if the task is successfully created, otherwise it indicates failure.</returns>
        public string AddTask(string ownerEmail, string title, string description, DateTime dueDate, string boardName)
        {
            try
            {
                //(string email, string title, string description, DateTime dueDate, string boardName)
                var taskBl = bf.AddTask(ownerEmail, title, description, dueDate,boardName);
                var tasSl = new TaskSl(taskBl);
                logger.Info("Task with title: " + title + " created");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                logger.Error("Task with title: " + title + " failed to create");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }

        /// <summary>
        /// Changes the status of a task identified by its ID within a specified board, associated with the provided email.
        /// only assigned user can change the status of the task.
        /// </summary>
        /// <param name="taskId">The ID of the task whose status is to be changed.</param>
        /// <param name="ownerEmail">The email address associated with the user performing the status change.</param>
        /// <param name="boardName">The name of the board where the task resides.</param>
        /// <param name="columnOrdinal">The ordinal (index) of the column containing the task.</param>
        /// <param name="actorEmail">The email address associated with the user performing the status change.</param>
        /// <returns>A string indicating the result of the status change.
        /// The response indicates success if the status is successfully changed, otherwise it indicates failure.</returns>
        public string ChangeStatus(string email, string boardName, int columnOrdinal, int taskId)
        {
            try
            {
                var task = bf.ChangeStatus(email,  boardName, columnOrdinal,taskId);
                logger.Info("Task with id: " + taskId + " status changed");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                logger.Error("Task with id: " + taskId + " failed to change status");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
           
        }
        /// <summary>
        /// Updates the description of a task identified by TaskId in the specified column of a board
        /// only assigned user can change the description of the task.
        /// </summary>
        /// <param name="actorEmail">The email of the user performing the update.</param>
        /// <param name="boardName">The name of the board containing the task.</param>
        /// <param name="columnOrdinal">The ordinal (index) of the column containing the task.</param>
        /// <param name="taskId">The unique identifier of the task to update.</param>
        /// <param name="description">The new description to assign to the task.</param>
        /// <param name="ownerEmail">The email of the user that own the board.</param>
        /// 
        /// <returns>A JSON serialized string representing the response of the update operation.</returns>
        public string UpdateTaskDescription(string actorEmail, string boardName, int columnOrdinal, int taskId, string description)
        {
            try
            {
                var task = bf.UpdateTaskDescription(actorEmail, boardName, columnOrdinal, taskId, description);
                logger.Info("Task with id: " + taskId + " description updated");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                logger.Error("Task with id: " + taskId + " failed to update description");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }
        /// <summary>
        /// Updates the title of a task identified by TaskId in the specified column of a board.
        /// only assigned user can change the title of the task.
        /// </summary>
        /// <param name="ownerEmail">The email of the user who owns the board.</param>
        /// <param name="actorEmail">The email of the user performing the update.</param>
        /// <param name="boardName">The name of the board containing the task.</param>
        /// <param name="columnOrdinal">The ordinal (index) of the column containing the task.</param>
        /// <param name="taskId">The unique identifier of the task to update.</param>
        /// <param name="title">The new title to assign to the task.</param>
        /// <returns>A JSON serialized string representing the response of the update operation.</returns>
        public string UpdateTaskTitle(string actorEmail, string boardName, int columnOrdinal, int taskId, string title)
        {
            try
            {
                var task = bf.UpdateTaskTitle(actorEmail, boardName, columnOrdinal, taskId, title);

                logger.Info("Task with id: " + taskId + " description updated");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                logger.Error("Task with id: " + taskId + " failed to update description");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }
        /// <summary>
        /// Updates the due date of a task identified by taskId in the specified column of a board.
        /// only assigned user can change the dueDate of the task.
        /// 
        /// </summary>
        /// <param name="ownerEmail">The email of the user who owns the board.</param>
        /// <param name="actorEmail">The email of the user performing the update.</param>
        /// <param name="boardName">The name of the board containing the task.</param>
        /// <param name="columnOrdinal">The ordinal (index) of the column containing the task.</param>
        /// <param name="taskId">The unique identifier of the task to update.</param>
        /// <param name="dueDate">The new due date to assign to the task.</param>
        /// <returns>A JSON serialized string representing the response of the update operation.</returns>

        public string UpdateTaskDueDate(string actorEmail, string boardName, int columnOrdinal, int taskId, DateTime dueDate)
        {
            try
            {
                var task = bf.UpdateTaskDueDate(actorEmail, boardName, columnOrdinal, taskId, dueDate);
                logger.Info("Task with id: " + taskId + " due date updated");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                logger.Error("Task with id: " + taskId + " failed to update due date");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }

        /// <summary>
        /// Assigns a task to a specified assignee within a board.
        /// </summary>
        /// <param name="ownerEmail">The email of the owner performing the assignment.</param>
        /// <param name="boardName">The name of the board where the task exists.</param>
        /// <param name="columnOrdinal">The ordinal of the column where the task is located.</param>
        /// <param name="taskID">The ID of the task to assign.</param>
        /// <param name="emailAssignee">The email of the assignee to whom the task is assigned.</param>
        /// <returns>A JSON serialized string representing the operation's success or failure, wrapped in a Response object.</returns>
        public string AssignTask(string ownerEmail, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            try
            {
                // Attempt to assign the task
                var task = bf.AssignTask(ownerEmail, boardName, columnOrdinal, taskID, emailAssignee);
                logger.Info("Task with id: " + taskID + " assigned");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                // Log failure to assign the task and return error message
                logger.Error("Task with id: " + taskID + " failed to assign");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }
    }
}
