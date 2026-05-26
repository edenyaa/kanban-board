using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.DataLayer.Controllers;

namespace IntroSE.Kanban.Backend.DataLayer.Objects
{
    internal class ColumnDao : DataObj<ColumnDao>
    {

        internal int boardId;
        internal string columnName;
        private int limit;
        internal List<TaskDao> _tasks;



        internal const string ColumnZero="backlog";
        internal const string ColumnOne = "in progress";
        internal const string ColumnTwo = "done";
        internal const string ColumnNameColumn = "ColumnName";
        internal const string LimitColumn = "LimitColumn";
        internal const string BoardIdColumn = "BoardId";

        internal ColumnDao( int boardId, string columnName, int limit):base(new ColumnController())
            {
            this.boardId = boardId;
            this.columnName = columnName;
            this.Limit = limit;
            this._tasks = new List<TaskDao>();
        }

        internal int Limit
        {
            get => limit;
            set
            {
                if (IsPersist)
                {
                    controller.Update(boardId, LimitColumn, value);
                }

                limit = value;

            }
        }


        /// <summary>
        /// Adds a new task to the board.
        /// </summary>
        /// <param name="newTask">The TaskDao object representing the new task to add.</param>
        internal void AddTask(TaskDao newTask)
        {
            this._tasks.Add(newTask);
        }
        /// <summary>
        /// Removes a task from the board and deletes it from the database.
        /// </summary>
        /// <param name="task">The TaskDao object representing the task to remove and delete.</param>
        internal void RemoveTask(TaskDao task)
        {
            this._tasks.Remove(task);
            task.Delete(task);
        }
        /// <summary>
        /// Removes a task from the board without deleting it from the database.
        /// </summary>
        /// <param name="task">The TaskDao object representing the task to remove.</param>
        internal void RemoveWithOutDeleteData(TaskDao task)
        {
            this._tasks.Remove(task);
        }

    }
}
