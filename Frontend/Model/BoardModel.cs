using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace IntroSE.Kanban.Frontend.Model
{
    internal class BoardModel : Notifiable
    {
        private readonly BoardService bs;
        private readonly string userEmail;
        public string Name { get; set; }
        public List<TaskModel> Backlog { get;  set; }
        public List<TaskModel> InProgress { get;  set; }
        public List<TaskModel> Done { get; set; }
        public string boardOwner { get; set; }
        public string[] boardMembers { get; set; }
        public int limitColumn0 { get; }
        public int limitColumn2 { get; }
        public int limitColumn1 { get; }

        public BoardModel(ServiceController controller, string userEmail, string boardName,string owner, string[]members,int limitColumn0,int limitColumn1,int limitColumn2)
            : base(controller)
        {
            bs = controller.bs;
            this.userEmail = userEmail;
            Name = boardName;
            boardOwner = owner;
            boardMembers = members;
            this.limitColumn0 = limitColumn0;
            this.limitColumn1 = limitColumn1;
            this.limitColumn2 = limitColumn2;
            Backlog = new List<TaskModel>();
            InProgress = new List<TaskModel>();
            Done = new List<TaskModel>();

        }

        /// <summary>
        /// Retrieves and populates the tasks for a specified column from the board.
        /// </summary>
        /// <param name="columnIndex">Index of the column (0: Backlog, 1: In Progress, 2: Completed).</param>
        public void LoadTasksForColumn(int columnOrdinal)
        {
            var response = JsonSerializer.Deserialize<Response>(bs.GetColumn(userEmail, Name, columnOrdinal));
            if (!string.IsNullOrEmpty(response.ErrorMessage))
            {
                throw new Exception(response.ErrorMessage);
            }

            // Get the list of tasks from the specified column
            var taskList = bs.GetColumnTasks(userEmail, Name, columnOrdinal);

            // Loop through each task and create a TaskModel object
            foreach (var task in taskList)
            {
                var taskModel = new TaskModel(task.Id, task.CreationTime, task.Title, task.Description, task.DueDate);

                // Add the task to the appropriate task list based on the column index
                switch (columnOrdinal)
                {
                    case 0:
                        Backlog.Add(taskModel);
                        break;
                    case 1:
                        InProgress.Add(taskModel);
                        break;
                    case 2:
                        Done.Add(taskModel);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(columnOrdinal), "Invalid column index.");
                }
            }
        }
    }
}