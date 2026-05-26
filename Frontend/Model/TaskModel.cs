using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Frontend.Model
{
    internal class TaskModel
    {
        private int id;
        private DateTime creationTime;
        private DateTime dueDate;
        private string title { get; set; }
        private string desvription { get; set; }
        public int Id { get; set; }
        public DateTime CreationTime { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public DateTime DueDate { get; set; }

        public TaskModel(int id, DateTime creationTime, string title, string description, DateTime dueDate)
        {
            Id=id;
            Id=id;
            CreationTime=creationTime;
            Title=title;
            Description=description;
            DueDate=dueDate;
        }
    }
   
}
