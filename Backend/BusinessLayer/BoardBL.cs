using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using IntroSE.Kanban.Backend.DataLayer.Controllers;
using IntroSE.Kanban.Backend.DataLayer.Objects;
using IntroSE.Kanban.Backend.ServiceLayer;
using log4net;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class BoardBL
    {
        private const int NumOfColumn = 3;
        private const int InsertColumn = 0;
        private static readonly ILog Logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);
        
        internal int BoardId; 
        internal BoardDao BoardDao;

        
        private const string  OwnerStatus= "Owner";
        private const string MemberStatus = "Member";
    
        private const string ColumnZero = "backlog";
        private const string ColumnOne = "in progress";
        private const string ColumnTwo = "done";
        private readonly string[] ColumnOrd = {ColumnZero, ColumnOne, ColumnTwo };
        private string boardName;
        internal string BoardName
        {
            get => boardName;
            set
            {
              
                BoardDao.BoardName = value;
                boardName = value;
               

            }
        }
        private string boardOwner;
        internal string BoardOwner
        {
            get=> boardOwner;
            set
            {
                //if the owner of the board is changed the status of the previous owner should be changed to member
                if (boardOwner != value &boardOwner!=null)
                {
                    boardUserStatusDao.Status = MemberStatus;
                   
                }
                boardOwner = value;
                //update the new owner status to owner
                boardUserStatusDao = new BoardUserStatusDao(boardOwner, BoardId, OwnerStatus);
                BoardDao.BoardOwner = value;
            }
        }

        private int taskCounter;
        





       // need to change design document Maybe better for expand

        //0-Backlog 1-InProgress 2-Done
        internal Dictionary<int, Column> collums;
        internal List<string> BoardUsers;
        internal BoardUserStatusDao boardUserStatusDao;
        internal BoardBL(string boardName, string boardOwner, int id)
        {
           
            this.BoardDao = new BoardDao(id, boardName, boardOwner);
            boardUserStatusDao = new BoardUserStatusDao(boardOwner, id, OwnerStatus);
            this.BoardUsers = new List<string> { boardOwner };
            this.BoardName = boardName;
            this.BoardId = id;
            this.BoardOwner = boardOwner;
            collums = new Dictionary<int, Column>
            {
                { 0, new Column(ColumnZero,BoardId) },
                { 1, new Column(ColumnOne, BoardId) },
                { 2, new Column(ColumnTwo, BoardId) }
            };
            taskCounter=0;
            boardUserStatusDao.Persist(boardUserStatusDao);
            BoardDao.Persist(BoardDao);
        }

        internal BoardBL(BoardDao boardDao)
        {
            this.BoardDao = boardDao;
            this.BoardId = boardDao.boardId;
            this.BoardName = boardDao.BoardName;
            this.BoardOwner = boardDao.BoardOwner;
            this.BoardUsers = new List<string> { boardDao.BoardOwner };
            collums = new Dictionary<int, Column>();
            LoadData();
        }
        ////////////////////////////////////////////Task Methods////////////////////////////////////////////
        /// <summary>
        /// Adds a new task to the first column of the board.
        /// </summary>
        /// <param name="email">The email of the person creating the task.</param>
        /// <param name="title">The title of the task.</param>
        /// <param name="body">The body/description of the task.</param>
        /// <param name="dueDate">The due date of the task.</param>
        /// <param name="emailAssignee">The email of the person to whom the task is assigned.</param>
        /// <returns>The added task.</returns>
        internal TaskBL AddTask( string email, string title, string body, DateTime dueDate)
        {
            // Add the task to the first column of the board
            taskCounter++;
            return this.collums[InsertColumn].AddTask(taskCounter-1, email, title, body, dueDate);

        }

        /// <summary>
        /// Edits the name of the board.
        /// </summary>
        /// <param name="newName">The new name for the board.</param>
        internal void EditBoard(string newName)
        {
            Logger.Info("Changed Board Name");
            BoardDao.BoardName = newName;

        }
        
        /// <summary>
        /// Finds a task by its ID within the columns of the board.
        /// </summary>
        /// <param name="taskId">The ID of the task to find.</param>
        /// <returns>The task with the specified ID, or null if not found.</returns>
        internal TaskBL FindTask(int taskId)
        {
            foreach (Column column in collums.Values)
            {
                TaskBL task = column.FindTask(taskId);
                if(task!= null)
                {
                    return task;
                }
            }
            return null; // if the task does not exist
        }
        /// <summary>
        /// Moves the specified task to the next column if possible.
        /// Throws an exception if the column ordinal is invalid, the task is already in the last column,
        /// or the user is not the assignee of the task.
        /// </summary>
        /// <param name="email">The email of the user requesting the status change.</param>
        /// <param name="columnOrdinal">The current column ordinal of the task.</param>
        /// <param name="taskId">The ID of the task to change its status.</param>
        /// <returns>True if the task status was successfully changed; otherwise, false.</returns>
        internal bool ChangeTaskStatus(string email, int columnOrdinal, int taskId)
        {
            // Validate column ordinal
            if (columnOrdinal < 0 || columnOrdinal >= NumOfColumn)
            {
                Logger.Error("Column ordinal is out of range");
                throw new ArgumentOutOfRangeException(nameof(columnOrdinal), "Column ordinal is out of range");
            }

            // Check if the task is already in the last column
            if (columnOrdinal == NumOfColumn - 1)
            {
                Logger.Error("The task is already in the last column");
                throw new InvalidOperationException("The task is already in the last column");
            }

            // Find the task
            TaskBL task = FindTask(taskId);
            if (task == null)
            {
                Logger.Error("The task does not exist");
                throw new ArgumentException("The task does not exist", nameof(taskId));
            }

            // Check if the user is the assignee of the task
            if (task.EmailAssignee != email && task.EmailAssignee!="")
            {
                Logger.Error("The user is not the assignee of the task");
                throw new UnauthorizedAccessException("The user is not the assignee of the task");
            }

            // Move the task to the next column
            for (int i = 0; i < NumOfColumn - 1; i++)
            {
                if (collums[i]._tasks.Contains(task))
                {
                    // Update task status in database
                    TaskDao taskDao = task.GetTaskDao();
                    taskDao.TaskColumn=ColumnOrd[i + 1];
                    // Move task to the next column
                    collums[i].TransferTask(task.TaskId);
                    collums[i + 1].AddTask(task);
                    Logger.Info($"Task {taskId} moved from column {i} to column {i + 1}");
                  
                    return true;
                }
            }

            Logger.Error($"Task {taskId} not found in any column.");
            return false;
        }
        /// <summary>
        /// Deletes a task from any column in the board.
        /// </summary>
        /// <param name="taskId">The ID of the task to delete.</param>
        /// <returns>True if the task was successfully deleted; otherwise, false.</returns>
        internal bool DeleteTask(int taskId)
        {

            TaskBL task = FindTask(taskId);
            if (task != null)
            {
                for (int i = 0; i < NumOfColumn; i++)
                {
                    if (collums[i]._tasks.Contains(task))
                    {
                        collums[i].RemoveTask(task.TaskId);
                        return true;
                    }
                }
            }
            return false;
        }
        /// <summary>
        /// Retrieves a list of tasks that are in progress and assigned to the specified user.
        /// </summary>
        /// <param name="email">The email address of the user to filter tasks by.</param>
        /// <returns>A list of tasks assigned to the user that are currently in progress.</returns>
        internal List<TaskBL> InProgressTasks(string email)
        {
            // Index for the "In Progress" column
            int InProg = 1;

            // List to hold tasks that are in progress and assigned to the specified user
            var inProgressTasks = new List<TaskBL>();

            // Iterate through the tasks in the "In Progress" column
            foreach (TaskBL task in collums[InProg]._tasks)
            {
                // If the task is assigned to the specified user, add it to the list
                if (task.EmailAssignee == email)
                {
                    inProgressTasks.Add(task);
                }
            }

            // Return the list of in-progress tasks assigned to the user
            return inProgressTasks;
        }
        /// <summary>
        /// Determines whether a task is in the last column.
        /// </summary>
        /// <param name="taskId">The ID of the task to check.</param>
        /// <returns>True if the task is in the last column; otherwise, false.</returns>
        internal bool IsTaskLastColumn(int taskId)
        {
            // Find the task with the specified ID
            TaskBL task = FindTask(taskId);

            // Iterate through the columns
            for (int i = 0; i < NumOfColumn; i++)
            {
                // Check if the task is in the current column
                if (collums[i]._tasks.Contains(task))
                {
                    // If the current column is the last column, return true
                    if (i == NumOfColumn - 1)
                    {
                        return true;
                    }

                    // If the task is found in any column other than the last, return false
                    return false;
                }
            }

            // If the task is not found in any column, return false
            return false;
        }

        ////////////////////////////////////////////Column Methods////////////////////////////////////////////

        /// <summary>
        /// Retrieves the limit value of a specified column based on its ordinal.
        /// </summary>
        /// <param name="columnOrdinal">The zero-based index of the column.</param>
        /// <returns>The limit value of the specified column.</returns>
        /// <exception cref="Exception">Thrown when the column ordinal is out of the valid range.</exception>
        internal int GetColumnLimit(int columnOrdinal)
        {
            if (columnOrdinal < 0 | columnOrdinal >= NumOfColumn)
            {
                throw new Exception("Column ordinal is out of range");
            }
            return this.collums[columnOrdinal].Limit;
        }
        /// <summary>
        /// Sets the limit value for a specified column based on its ordinal.
        /// </summary>
        /// <param name="columnOrdinal">The zero-based index of the column.</param>
        /// <param name="limit">The limit value to set for the specified column.</param>
        /// <exception cref="Exception">Thrown when the column ordinal is out of the valid range.</exception>
        internal void LimitColumn(int columnOrdinal, int limit)
        {
            if (columnOrdinal < 0 | columnOrdinal >= NumOfColumn)
            {
                throw new Exception("Column ordinal is out of range");
            }
            this.collums[columnOrdinal].Limit = limit;
        }
        /// <summary>
        /// Retrieves the name of a specified column based on its ordinal.
        /// </summary>
        /// <param name="columnOrdinal">The zero-based index of the column.</param>
        /// <returns>The name of the specified column.</returns>
        /// <exception cref="Exception">Thrown when the column ordinal is out of the valid range.</exception>
        internal string GetColumnName(int columnOrdinal)
        {
            if (columnOrdinal < 0 | columnOrdinal >= NumOfColumn)
            {
                throw new Exception("Column ordinal is out of range");
            }
            return this.collums[columnOrdinal]._name;
        }
        /// <summary>
        /// Retrieves the column object for a specified column based on its ordinal.
        /// </summary>
        /// <param name="columnOrdinal">The zero-based index of the column.</param>
        /// <returns>The <see cref="Column"/> object for the specified column.</returns>
        /// <exception cref="Exception">Thrown when the column ordinal is out of the valid range.</exception>
        internal Column GetColumn(int columnOrdinal)
        {
            if (columnOrdinal < 0 | columnOrdinal >= NumOfColumn)
            {
                throw new Exception("Column ordinal is out of range");
            }
            return this.collums[columnOrdinal];
        }
        /// <summary>
        /// Retrieves a list of in-progress tasks assigned to the specified email.
        /// </summary>
        /// <param name="email">The email of the assignee to filter tasks by.</param>
        /// <returns>A list of <see cref="TaskBL"/> objects that are in progress and assigned to the specified email.</returns>
    
        ///////////////////////////////////////////Board Methods////////////////////////////////////////////
       
        internal void JoinBoard(string email)
        {
            if (BoardUsers.Contains(email))
            {
                throw new Exception("The user is already a member of the board");
            }
            if(boardOwner==email)
            {
                throw new Exception("The user is the owner of the board");
            }
            // Add the user to the database
            var boardUserStatusDao = new BoardUserStatusDao(email, BoardId, MemberStatus);
            boardUserStatusDao.Persist(boardUserStatusDao);
            // Add the user to the in-memory list
            BoardUsers.Add(email);
        }

        /// <summary>
        /// Assigns a task to a specified user within a specified column.
        /// </summary>
        /// <param name="email">The email address of the user performing the assignment.</param>
        /// <param name="columnOrdinal">The index of the column containing the task.</param>
        /// <param name="taskID">The ID of the task to be assigned.</param>
        /// <param name="emailAssignee">The email address of the user to whom the task is being assigned.</param>
        /// <returns>The assigned task.</returns>
        /// <exception cref="Exception">Thrown when the assignee is not a member of the board or the column ordinal is out of range.</exception>
        internal TaskBL AssignTask(string email, int columnOrdinal, int taskID, string emailAssignee)
        {
            // Check if the email assignee is a member of the board
            if (!IsBoardUser(emailAssignee))
            {
                throw new Exception("The email assignee is not a member of the board");
            }

            // Check if the column ordinal is within the valid range
            if (columnOrdinal > 1 || columnOrdinal < 0)
            {
                throw new Exception("The column ordinal is out of range");
            }

            // Assign the task to the specified user within the specified column and return the task
            return collums[columnOrdinal].AssignTask(email, taskID, emailAssignee);
        }
        /// <summary>
        /// Checks if the specified email assignee is a member of the board.
        /// </summary>
        /// <param name="emailAssignee">The email address to check.</param>
        /// <returns>True if the email assignee is a member of the board, otherwise false.</returns>
        internal bool IsBoardUser(string emailAssignee)
        {
            foreach (var email in BoardUsers)
            {
                if (email.ToLower() == emailAssignee.ToLower())
                {
                    return true;
                }
              

                
            }
            return false;
        }

        /// <summary>
        /// Checks if the specified email belongs to the owner of the board.
        /// </summary>
        /// <param name="email">The email address to check.</param>
        /// <returns>True if the email belongs to the board owner, otherwise false.</returns>
        internal bool CheckOwner(string email)
        {
           if(email.ToLower()==boardOwner.ToLower())
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// Removes a user from the board.
        /// </summary>
        /// <param name="email">The email address of the user to remove.</param>
        /// <returns>The current board instance.</returns>
        /// <exception cref="Exception">Thrown if the user is not a member of the board.</exception>
        internal BoardBL LeaveBoard(string email)
        {
            // Check if the user is successfully removed from the database
            if (!this.BoardDao.LeaveBoard(email))
            {
                Logger.Error($"Failed to remove {email} from board with ID {BoardDao.boardId}");
                throw new Exception("The user is not a member of the board");
            }
            
            
                // Remove the user from the in-memory list
                RemoveTaskAssignee(email);
                Logger.Info($"{email} has left the board with ID {BoardDao.boardId}");
                BoardUsers.Remove(email);
            
            return this;
        }


        /// <summary>
        /// Removes the specified email as an assignee from all tasks in all columns.
        /// </summary>
        /// <param name="email">The email address of the assignee to remove.</param>
        private void RemoveTaskAssignee(string email)
        {
            foreach (Column column in collums.Values)
            {
                foreach (TaskBL task in column.GetTasks())
                {
                    if (task.EmailAssignee.ToLower() == email.ToLower())
                    {
                        task.ClearAssignee();
                    }
                }
            }
        }
        /// <summary>
        /// Loads all tasks and board members from the database into the board.
        /// </summary>
        internal void LoadData()
        {
            ColumnController columnController = new ColumnController();
            var daoColumns=columnController.GetColumns(BoardId);
            foreach (var DaoColumn in daoColumns)
            {
                if(DaoColumn.columnName==ColumnZero)
                {
                    collums[0] = new Column(DaoColumn);
                }
                else if(DaoColumn.columnName == ColumnOne)
                {
                    collums[1] = new Column(DaoColumn);
                }
                else if(DaoColumn.columnName == ColumnTwo)
                {
                    collums[2] = new Column(DaoColumn);
                }
                else
                {
                    throw new Exception("Column name is not valid");
                }
                
            }
            taskCounter = 0;
            // Load all tasks from the database into the board's columns
            foreach (Column column in collums.Values)
            {
                BoardDao.taskController.GetAllTaskByBoardIdAndColum(BoardId, column.GetColumnName).ForEach(taskDao =>
                {
                    TaskBL task = new TaskBL(taskDao);
                    // Update the task counter if necessary
                    if(taskCounter <= task.TaskId)
                    {
                        taskCounter = task.TaskId + 1;
                    }
                    column.AddTask(task);
                });
            }

            // Load all board members from the database into the board's user list
            var boardUserController = new BoardUserController();
            boardUserController.GetBoardUsers(BoardId).ForEach(user =>
            {
                BoardUsers.Add(user.Email);
            });
        }
    }

    
}
