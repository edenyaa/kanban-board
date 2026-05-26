using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataLayer.Objects;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class TaskBL
    {
        private int Taskid;
        public int TaskId
        {
            get => Taskid;
        }
        private string title;
        public string Title
        {
            get => title;
            set
            {
                title = value;
                taskDao.Title = value;
                
            }
        }
        
        internal string description;
        public string Description
        {
            get => description;
            set
            {
                description = value;
                taskDao.Description= value;


            }
        }

        internal DateTime dueDate;
        public DateTime DueDate
        {
            get => dueDate;
            set
            {
                dueDate = value;
                taskDao.DueDate = value;

            }
        }
        internal DateTime creationTime;

        private string emailAssignee;
        public string EmailAssignee
        {
            get => emailAssignee;
            set
            {
                emailAssignee = value;
                taskDao.EmailAssignee = value;

            }
        }

        internal TaskDao taskDao;
        private static readonly ILog Logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        internal TaskBL(int id, string email, string title, string description, DateTime dueDate,int boardId,string taskColumn)
        {
            emailAssignee="";
            //get board id and only email Assignee
            taskDao= new TaskDao(id,boardId, title, description, dueDate, emailAssignee,taskColumn);
            Taskid = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            EmailAssignee = emailAssignee;
            taskDao.Persist(taskDao);
        }
        internal TaskBL(TaskDao taskDao)
        {
            this.taskDao=taskDao;
            Taskid = taskDao.TaskID;
            Title = taskDao.Title;
            Description = taskDao.Description;
            DueDate = taskDao.DueDate;
            EmailAssignee = taskDao.EmailAssignee;
            this.creationTime = taskDao.creationTime;
            this.taskDao = taskDao;
            
        }
        
        internal TaskDao GetTaskDao() { return taskDao; }
       
        /// <summary>
        /// Edits the task details if the email matches the creator's email.
        /// </summary>
        /// <param name="actorEmail">The email of the person attempting to edit the task.</param>
        /// <param name="description">The new description of the task.</param>
        /// <param name="title">The new title of the task.</param>
        /// <param name="dueDate">The new due date of the task.</param>
        /// <exception cref="Exception">Thrown when the provided email does not match the creator's email.</exception>
        internal void EditTask(string actorEmail, string description, string title, DateTime dueDate)
        {
            if (actorEmail != this.emailAssignee)
            {
                Logger.Error($"User {actorEmail} is not the Assigned of the task");
                throw new Exception("You are not the creator of the task");
            }
            this.title = title;
            this.dueDate = dueDate;
            this.description = description;
        }
        /// <summary>
        /// Edits the description of the task if the user is the creator.
        /// </summary>
        /// <param name="actorEmail">The email address of the user attempting to edit the task.</param>
        /// <param name="description">The new description for the task.</param>
        /// <exception cref="Exception">Thrown when the user is not the creator of the task or if the update fails.</exception>
        internal void EditTaskDescription(string actorEmail, string description)
        {
            // Check if the user is the creator of the task
            if (actorEmail != this.emailAssignee)
            {
                Logger.Error($"User {actorEmail} is not the creator of the task");
                throw new Exception("You are not the creator of the task");
            }

            // Attempt to update the task description in the database
            bool isUpdated = this.taskDao.EditTaskDescription(this.TaskId, description);

            // If update is successful, update the description field and log the change
            if (isUpdated)
            {
                this.description = description;
                Logger.Info("Task description successfully updated");
            }
            else
            {
                // If update fails, log an error and throw an exception
                Logger.Error("Task description was not updated");
                throw new Exception("Failed to update the task description");
            }
        }

        /// <summary>
        /// Edits the title of the task if the user is the creator.
        /// </summary>
        /// <param name="actorEmail">The email address of the user attempting to edit the task.</param>
        /// <param name="title">The new title for the task.</param>
        /// <exception cref="Exception">Thrown when the user is not the creator of the task or if the update fails.</exception>
        internal void EditTaskTitle(string actorEmail, string title)
        {
            // Check if the user is the creator of the task
            if (actorEmail != this.emailAssignee)
            {
                Logger.Error($"User {actorEmail} is not the creator of the task");
                throw new Exception("You are not the creator of the task");
            }

            // Attempt to update the task title in the database
            bool isUpdated = this.taskDao.EditTaskTitle(this.TaskId, title);

            // If update is successful, update the title field and log the change
            if (isUpdated)
            {
                this.title = title;
                Logger.Info("Task title successfully updated");
            }
            else
            {
                // If update fails, log an error and throw an exception
                Logger.Error("Task title was not updated");
                throw new Exception("Failed to update the task title");
            }
        }
        /// <summary>
        /// Edits the due date of the task if the user is the assignee.
        /// </summary>
        /// <param name="actorEmail">The email address of the user attempting to edit the task.</param>
        /// <param name="dueDate">The new due date for the task.</param>
        /// <exception cref="Exception">Thrown when the user is not the assignee of the task or if the update fails.</exception>
        internal void EditTaskDueDate(string actorEmail, DateTime dueDate)
        {
            // Check if the user is the assignee of the task
            if (actorEmail != this.emailAssignee)
            {
                Logger.Error($"User {actorEmail} is not the assignee of the task");
                throw new Exception("You are not the assignee of the task");
            }

            // Attempt to update the due date in the database
            bool isUpdated = this.taskDao.EditTaskDueDate(dueDate);

            // If update is successful, update the dueDate field and log the change
            if (isUpdated)
            {
                this.dueDate = dueDate;
                Logger.Info("Task due date successfully updated");
            }
            else
            {
                // If update fails, log an error and throw an exception
                Logger.Error("Task due date was not updated");
                throw new Exception("Failed to update the task due date");
            }
        }
        /// <summary>
        /// Reassigns the task from one user to another.
        /// </summary>
        /// <param name="oldAssignee">The email address of the current assignee (creator) of the task.</param>
        /// <param name="newAssignee">The email address of the new assignee for the task.</param>
        /// <exception cref="Exception">Thrown if the current assignee is not the creator of the task.</exception>
        internal void AssignTask(string oldAssignee, string newAssignee)
        {
            // Check if the current assignee is the creator of the task
            if (!(oldAssignee == this.emailAssignee) && !(this.emailAssignee == ""))
            {
                Logger.Error($"User {oldAssignee} is not the creator of the task");
                throw new Exception("You are not the creator of the task");
            }

            // Update the task assignment in the database
            this.taskDao.AssignTask(oldAssignee, newAssignee);

            // Update the emailAssignee field to the new assignee
            this.emailAssignee = newAssignee;

            // Log the task assignment change
            Logger.Info($"User {newAssignee} is now assigned to the task");
        }
        /// <summary>
        /// Clears the assignee of the task if the current assignee is the creator.
        /// </summary>
        /// <exception cref="Exception">Thrown when the current assignee is not the creator of the task or if the update fails.</exception>
        internal void ClearAssignee()
        {
            this.emailAssignee = "";
        }
    }
}
