using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataLayer.Controllers;

namespace IntroSE.Kanban.Backend.DataLayer.Objects
{
    internal class TaskDao : DataObj<TaskDao>
    {

        internal DateTime creationTime;
        private readonly int boardId;
        internal int BoardId { get; }

        private readonly int taskId;
        internal int TaskID { get; }

        private string taskColumn;
        internal string TaskColumn { get => taskColumn;
            set
            {
                if (this.IsPersist)
                {
                    this.controller.Update(taskId, boardId, ColumnOrdinalColumn, value);
                }
                taskColumn = value;



            }
        }
        private string title;
        internal string Title
        {
            get => title;
            set
            {
                if (this.IsPersist)
                {
                  
                    this.controller.Update(taskId, boardId, TitleColumn, value);
                }

                title = value;
            }

        }

        private string description;
        internal string Description
        {
            get => description;
            set
            {
            
                if (this.IsPersist)
                {
                    this.controller.Update(taskId, boardId, DescriptionColumn, value);
                    
                }
                description = value;
            }
        }

        private DateTime dueDate;
        internal DateTime DueDate
        {
            get => dueDate;
            set
            {
                if (this.IsPersist)
                {
                    this.controller.Update(taskId, boardId, DueDateColumn, JsonSerializer.Serialize<DateTime>(dueDate));
                }

                dueDate = value;

            }
        }
     

        private string emailAssignee;
        internal string EmailAssignee
        {
            get => emailAssignee;
            set
            {
                if (IsPersist)
                {
                    this.controller.Update(taskId, boardId, EmailAssigneeColumn, value);
                }

                emailAssignee = value;
            }
        }


        internal const string IdColumn = "TaskId";
        internal const string BoardIdColumn = "BoardId";
        internal const  string TitleColumn = "Title";
        internal const string DescriptionColumn = "Description";
        internal const string CreationTimeColumn = "CreationTime";
        internal const string DueDateColumn = "DueDate";
        internal const string EmailAssigneeColumn = "EmailAssign";
        internal const string ColumnOrdinalColumn = "ColumnOrdinal";

        internal TaskDao(int taskId, int boardId, string title, string description, DateTime dueDate, string emailAssignee,string taskColumn):base(new TaskController())
        {
            this.taskId = taskId;
            this.title = title;
            this.description = description;
            this.dueDate = dueDate;
            this.emailAssignee = emailAssignee;
            this.boardId = boardId;
            this.creationTime = DateTime.Now;
            this.taskColumn=taskColumn;
        }
        internal TaskDao(int taskId, int boardId, string title, string description, DateTime dueDate, DateTime creationTime, string emailAssignee, string taskColumn) : base(new TaskController())
        {
            this.taskId = taskId;
            this.title = title;
            this.description = description;
            this.dueDate = dueDate;
            this.emailAssignee = emailAssignee;
            this.boardId = boardId;
            this.creationTime = creationTime;
            this.taskColumn = taskColumn;
        }
        /// <summary>
        /// Inserts the current object into the database.
        /// </summary>
        /// <returns>True if the insertion was successful; otherwise, false.</returns>
        internal bool Insert()
        {
            var res = this.controller.Insert(this);
            return res;
        }

        /// <summary>
        /// Assigns a new assignee to the task.
        /// </summary>
        /// <param name="email">The current assignee's email.</param>
        /// <param name="newAssignee">The new assignee's email.</param>
        /// <returns>True if the assignment was successful; otherwise, false.</returns>
        internal bool AssignTask(string email, string newAssignee)
        {
            this.emailAssignee = newAssignee;
            var res = this.controller.Update(this.TaskID, this.BoardId, "emailAssignee", newAssignee);
            if (!res)
            {
                this.emailAssignee = email;
                throw new Exception("Assignee was not updated");
            }
            return res;
        }

        /// <summary>
        /// Changes the status of the task.
        /// </summary>
        /// <param name="taskId">The ID of the task.</param>
        /// <param name="boardId">The ID of the board.</param>
        /// <param name="columnOrdinal">The new ordinal column value.</param>
        /// <returns>True if the status change was successful; otherwise, false.</returns>
        internal bool ChangeStatus(int taskId, int boardId, int columnOrdinal)
        {
            var res = this.controller.Update(taskId, boardId, "columnOrdinal", columnOrdinal.ToString());
            if (!res)
            {
                throw new Exception("Status was not updated in db");
            }
            return res;
        }

        /// <summary>
        /// Edits the due date of the task.
        /// </summary>
        /// <param name="dueDate">The new due date for the task.</param>
        /// <returns>True if the due date was updated successfully; otherwise, false.</returns>
        internal bool EditTaskDueDate(DateTime dueDate)
        {
            var res = this.controller.Update(this.TaskID, this.BoardId, "DueDate", dueDate.ToString());
            if (!res)
            {
                throw new Exception("Due Date was not updated in db");
            }
            return res;
        }

        /// <summary>
        /// Edits the title of the task.
        /// </summary>
        /// <param name="taskId">The ID of the task.</param>
        /// <param name="title">The new title for the task.</param>
        /// <returns>True if the title was updated successfully; otherwise, false.</returns>
        internal bool EditTaskTitle(int taskId, string title)
        {
            var res = this.controller.Update(taskId, this.BoardId, "Title", title);
            if (!res)
            {
                throw new Exception("Title was not updated in db");
            }
            return res;
        }

        /// <summary>
        /// Edits the description of the task.
        /// </summary>
        /// <param name="taskId">The ID of the task.</param>
        /// <param name="description">The new description for the task.</param>
        /// <returns>True if the description was updated successfully; otherwise, false.</returns>
        internal bool EditTaskDescription(int taskId, string description)
        {
            var res = this.controller.Update(taskId, this.BoardId, "Description", description);
            if (!res)
            {
                throw new Exception("Description was not updated in db");
            }
            return res;
        }

    }
}
