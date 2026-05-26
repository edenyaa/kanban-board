using IntroSE.Kanban.Backend.BusinessLayer;
using System;


namespace IntroSE.Kanban.Backend.ServiceLayer
{
  
    public class TaskSl
    {

        public int Id { get; set; }
        public DateTime CreationTime { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }


        /// The structure of the JSON of a Task, is:
        /// <code>
        /// {
        ///     "Id": &lt;int&gt;,
        ///     "CreationTime": &lt;DateTime&gt;,
        ///     "Title": &lt;string&gt;,
        ///     "Description": &lt;string&gt;,
        ///     "DueDate": &lt;DateTime&gt;




        public TaskSl() { }
        internal TaskSl(TaskBL task)
        {
            if (task == null)
            {
                throw new ArgumentNullException(nameof(task));
            }
            Id = task.TaskId;
            CreationTime = task.creationTime;
            Title = task.Title;
            Description = task.description;
            DueDate = task.dueDate;
        }
    }
}