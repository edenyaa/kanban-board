using System;
using System.Collections.Generic;
using System.IO.Enumeration;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataLayer.Objects;
using IntroSE.Kanban.Backend.ServiceLayer;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer
{

    internal class Column
    {
        private static readonly ILog Logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);

        internal string _name;
        private int _limit;
        internal int Limit
        {
            get => _limit;
            set
            {
                _limit = value;
                columnDAO.Limit = value;
            }
        }
        internal List<TaskBL> _tasks;
        private int boardId;
        internal ColumnDao columnDAO;
        
        internal Column(string name, int limit,int boardId)
        {
            columnDAO = new ColumnDao(boardId,name, limit);
            this._name = name;
            this._limit = limit;
            this._tasks = new List<TaskBL>();
            this.boardId = boardId; //temp
            columnDAO.Persist(columnDAO);
        }
        internal Column(string name,int boardId)
        {
            columnDAO = new ColumnDao(boardId, name, -1);
            _limit = -1;
            this._name = name;
            this._tasks = new List<TaskBL>();
            this.boardId = boardId; 
            columnDAO.Persist(columnDAO);
        }
        internal Column(ColumnDao columnDao)
        {
            this.columnDAO = columnDao;
            this._name = columnDao.columnName;
            this._limit = columnDao.Limit;
            this._tasks = new List<TaskBL>();
            this.boardId = columnDao.boardId;
            this.columnDAO = columnDao;
        }
        /// <summary>
        /// Adds a new task to the task list.
        /// </summary>
        /// <param name="email">The email of the task creator.</param>
        /// <param name="title">The title of the task.</param>
        /// <param name="body">The body or description of the task.</param>
        /// <param name="dueDate">The due date of the task.</param>
        /// <param name="emailAssignee">The email of the assignee.</param>
        /// <param name="taskId">id of the task given by the board.</param>
        /// <returns>The newly created task.</returns>

        internal TaskBL AddTask(int taskId, string email, string title, string body, DateTime dueDate)
        {
            if (_tasks.Count >= _limit & _limit != -1)
            {
                Logger.Error($"Column {_name} is full");
                throw new Exception("Column is full");
            }
            var task = new TaskBL(taskId, email, title, body, dueDate,this.boardId,GetColumnName);
            var taskDao=task.GetTaskDao();
         

            //add to the database
            _tasks.Add(task);
            columnDAO.AddTask(taskDao);
            Logger.Info("task added succsesfully to column");

            
            return task;
        }
        /// <summary>
        /// Adds an existing task to the task list.
        /// </summary>
        /// <param name="task">The task to be added.</param>
        /// <returns>The added task.</returns>
        internal TaskBL AddTask(TaskBL task)
        {
            if (_tasks.Count >= _limit & _limit != -1)
            {
                Logger.Error($"Column {_name} is full");
                throw new Exception("Column is full");
            }
            //add to the database
            columnDAO.AddTask(task.GetTaskDao());
            _tasks.Add(task);
            return task;
        }
        /// <summary>
        /// Removes a task from the task list based on the task ID.
        ///</summary>
        /// <param name="taskId">The ID of the task to be removed.</param>
        /// <returns>
        /// True if the task was successfully removed; otherwise, false.
        /// </returns>
        internal bool RemoveTask(int taskId)
        {
            TaskBL task = FindTask(taskId);
            if (task == null)
            {
                Logger.Error($"Task {taskId} not found");
                throw new Exception("Task not found");
            }
            //remove from the database
            columnDAO.RemoveTask(task.taskDao);
            return _tasks.Remove(task);
        }
        /// <summary>
        /// Transfers a task identified by task ID.
        /// </summary>
        /// <param name="taskId">The ID of the task to transfer.</param>
        /// <returns>True if the task was successfully transferred; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown if the task is not found.</exception>
        internal bool TransferTask(int taskId)
        {
            // Find the task by its ID
            TaskBL task = FindTask(taskId);
            if (task == null)
            {
                Logger.Error($"Task {taskId} not found");
                throw new Exception("Task not found");
            }

            // Remove the task from the database without deleting data
            columnDAO.RemoveWithOutDeleteData(task.taskDao);

            // Remove the task from the list of tasks
            return _tasks.Remove(task);
        }
        /// <summary>
        /// Finds a task by its ID.
        /// </summary>
        /// <param name="taskId">The ID of the task to find.</param>
        /// <returns>The task with the specified ID, or null if not found.</returns>
        internal TaskBL FindTask(int taskId)
        {
            foreach (TaskBL task in _tasks)
            {
                if (task.TaskId == taskId)
                {
                    return task;
                }
            }
            return null;
        }
        /// <summary>
        /// Edits an existing task.
        /// </summary>
        /// <param name="email">The email of the person editing the task.</param>
        /// <param name="taskId">The ID of the task to be edited.</param>
        /// <param name="title">The new title of the task.</param>
        /// <param name="body">The new body of the task.</param>
        /// <param name="dueDate">The new due date of the task.</param>
        /// <returns>The edited task if found and edited; otherwise, null.</returns>
        internal TaskBL EditTask(string email, int taskId, string title, string body, DateTime dueDate)
        {
            TaskBL task = FindTask(taskId);
            if (task != null)
            {
                task.EditTask(email, title, body, dueDate);
                return task;
            }
            return null;
        }
        internal string GetColumnName { get { return _name; } }
        internal int GetColumnLimit { get { return _limit; } }
        internal int GetTaskLimit()
        {
            return this._limit;
        }
        /// <summary>
        /// Assigns a task to a user identified by their email address.
        /// </summary>
        /// <param name="email">The email address of the user assigning the task.</param>
        /// <param name="taskID">The ID of the task to assign.</param>
        /// <param name="emailAssignee">The email address of the user to whom the task is being assigned.</param>
        /// <returns>The assigned task instance.</returns>
        /// <exception cref="Exception">Thrown if the task with the specified ID is not found.</exception>
        internal TaskBL AssignTask(string email, int taskID, string emailAssignee)
        {
            foreach (TaskBL task in _tasks)
            {
                if (task.TaskId == taskID)
                {
                    task.AssignTask(email, emailAssignee);
                    return task;
                }
            }

            throw new Exception("Task not found");
        }

        internal List<TaskBL> GetTasks()
        {
            return _tasks;
        }




    }
}