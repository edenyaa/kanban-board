using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using IntroSE.Kanban.Backend.ServiceLayer;
using IntroSE.Kanban.Backend.BusinessLayer;
using System.Text.Json;

namespace BackEndTest
{
    public class TaskTest
    {
        private BoardService bs;
        private TaskService ts;
        private UserService us;
        private string email = "tttt@walla.com";
        private string password = "Aa12312";
        private string titel="Task1";
        private string description = "Task Description";
        private DateTime dueDate = DateTime.Now.AddDays(5);
        private string boardName = "TestBoard";
        private const int NumOfColumn = 3;
        public TaskTest(ServiceFactory sv)
        {
            bs = sv.BS;
            ts = sv.TS;
            us = sv.US;
        }

        public void Init()
        {
            us.Register(email, password);
            bs.CreateBoard(boardName, email);
        }
        public void AddTask()
        {
            Init();
            string res =ts.AddTask(email, titel, description, dueDate, boardName);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "AddTask_SU: Passed" : "AddTask_SU: Failed");
            
        }
        public void AddTaskFail()
        {
            Init();
            string res = ts.AddTask(email, titel, description, dueDate, "InvalidBoard");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "AddTaskFail: Passed" : "AddTaskFail: Failed");
        }
        public void AddTaskFail_Title()
        {
            Init();
            string res = ts.AddTask(email, "", description, dueDate, boardName);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "AddTaskFail_Title: Passed" : "AddTaskFail_Title: Failed");

        }
        public void AddTaskFail_Description()
        {
            string st = "";
            for(int i = 0; i < 300; i++)
            {
                st += "a";
            }
            Init();
            string res = ts.AddTask(email, titel, st, dueDate, boardName);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "AddTaskFail_Description: Passed" : "AddTaskFail_Description: Failed");

        }

        public void addTaskEdit()
        { 
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);
            
            string res = ts.UpdateTaskTitle(email, boardName, 0, 123,"321");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "addTaskEdit: Passed" : "addTaskEdit: Failed");
        }
      

        public void editTitleTask()
        {
            Init();
            
            string res = ts.UpdateTaskTitle(email, "", 0,0, "new title");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "editTitleTask_SU: Passed" : "editTitleTask_SU: Failed");
        }
        public void editTitleTaskFail()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);
            string res = ts.UpdateTaskTitle(email, boardName, 0,0,"");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "editTitleTaskFail: Passed" : "editTitleTaskFail: Failed");
        }
        public void editDescriptionTask()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);
            string res = ts.UpdateTaskDescription(email, boardName, 0,0, "hey");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "editDescriptionTask: Passed" : "editDescriptionTask: Failed");
        }

        public void editDescriptionTaskFail()
        {
            string st = "";
            for (int i = 0; i < 300; i++)
            {
                st += "a";
            }
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);
            string res = ts.UpdateTaskDescription(email, boardName, 0, 0, st);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "editDescriptionTaskFail: Passed" : "editDescriptionTaskFail: Failed");
        }
        public void editDescriptionTask_EmptyDescription()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);
            string res = ts.UpdateTaskDescription(email, boardName, 0, 0, "");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "editDescriptionTask_EmptyDescription: Passed" : "editDescriptionTask_EmptyDescription: Failed");
        }
        public void editDescriptionTask_LongDescription()
        {
            string longDescription = new string('a', 301); // Assuming 300 characters is the limit
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);
            string res = ts.UpdateTaskDescription(email, boardName, 0, 0, longDescription);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "editDescriptionTask_LongDescription: Passed" : "editDescriptionTask_LongDescription: Failed");
        }
        public void editDescriptionTask_InvalidUser()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);
            string invalidEmail = "invalid@example.com";
            string res = ts.UpdateTaskDescription(invalidEmail, boardName, 0, 0, "Attempted description edit");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "editDescriptionTask_InvalidUser: Passed" : "editDescriptionTask_InvalidUser: Failed");
        }
        public void editDescriptionTask_NonExistentTask()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);
            int nonExistentTaskId = 9999; // Assuming 9999 does not exist
            string res = ts.UpdateTaskDescription(email, boardName, nonExistentTaskId, 0, "Attempted description edit");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "editDescriptionTask_NonExistentTask: Passed" : "editDescriptionTask_NonExistentTask: Failed");
        }
        public void editDueDateTask()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);
          
            string res = ts.UpdateTaskDueDate(email, boardName, 0,0, DateTime.Now.AddDays(5));
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "editDueDateTask: Passed" : "editDueDateTask: Failed");

        }

        public void editDueDateTask_Success()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);

            string res = ts.UpdateTaskDueDate(email, boardName, 0, 0, DateTime.Now.AddDays(5));
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "editDueDateTask_Success: Passed" : "editDueDateTask_Success: Failed");
        }

        public void editDueDateTask_InvalidUser()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);

            string invalidEmail = "unauthorized@example.com";
            string res = ts.UpdateTaskDueDate(invalidEmail, boardName, 0, 0, DateTime.Now.AddDays(5));
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "editDueDateTask_InvalidUser: Passed" : "editDueDateTask_InvalidUser: Failed");
        }

        public void editDueDateTask_InvalidBoard()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);

            string invalidBoardName = "nonexistentBoard";
            string res = ts.UpdateTaskDueDate(email, invalidBoardName, 0, 0, DateTime.Now.AddDays(5));
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "editDueDateTask_InvalidBoard: Passed" : "editDueDateTask_InvalidBoard: Failed");
        }

        public void editDueDateTask_InvalidTaskID()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);

            int invalidTaskId = -1;
            string res = ts.UpdateTaskDueDate(email, boardName, invalidTaskId, 0, DateTime.Now.AddDays(5));
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "editDueDateTask_InvalidTaskID: Passed" : "editDueDateTask_InvalidTaskID: Failed");
        }

        public void editDueDateTask_PastDueDate()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);

            DateTime pastDueDate = DateTime.Now.AddDays(-5);
            string res = ts.UpdateTaskDueDate(email, boardName, 0, 0, pastDueDate);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "editDueDateTask_PastDueDate: Passed" : "editDueDateTask_PastDueDate: Failed");
        }


        public void ChangeStatus()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);

            string res = ts.ChangeStatus(email, boardName, 0, 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "ChangeStatus: Passed" : "ChangeStatus: Failed");
        }
        public void ChangeStatus_InvalidColumnOrdinal_Negative()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);

            string res = ts.ChangeStatus(email, boardName, -1, 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "ChangeStatus_InvalidColumnOrdinal_Negative: Passed" : "ChangeStatus_InvalidColumnOrdinal_Negative: Failed");
        }
        public void ChangeStatus_InvalidColumnOrdinal_OutOfRange()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);

            string res = ts.ChangeStatus(email, boardName, 100, 0); // Assuming 100 is out of range
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "ChangeStatus_InvalidColumnOrdinal_OutOfRange: Passed" : "ChangeStatus_InvalidColumnOrdinal_OutOfRange: Failed");
        }
        public void ChangeStatus_LastColumn()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);
            ts.ChangeStatus(email, boardName, 0, 0); // Move to next column
            string res = ts.ChangeStatus(email, boardName, NumOfColumn - 1, 0); // Assuming NumOfColumn is defined
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "ChangeStatus_LastColumn: Passed" : "ChangeStatus_LastColumn: Failed");
        }
        public void ChangeStatus_NonExistentTask()
        {
            Init();

            string res = ts.ChangeStatus(email, boardName, 0, 9999); // Assuming 9999 does not exist
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "ChangeStatus_NonExistentTask: Passed" : "ChangeStatus_NonExistentTask: Failed");
        }

        public void ChangeStatus_NonAssignee()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);

            string res = ts.ChangeStatus("other@example.com", boardName, 0, 0); // Different email
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "ChangeStatus_NonAssignee: Passed" : "ChangeStatus_NonAssignee: Failed");
        }
        public void ChangeStatus_InvalidBoard()
        {
            Init();
            ts.AddTask(email, titel, description, dueDate, boardName);


            string res = ts.ChangeStatus(email, "invalidBoard", 0, 0); // Non-existent board
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "ChangeStatus_InvalidBoard: Passed" : "ChangeStatus_InvalidBoard: Failed");
        }


        public void AssignTask_InvalidBoard()
        {
            Init();
            // Add a task
            string addTaskRes = ts.AddTask(email, titel, description, dueDate, boardName);
            Response? addTaskResponse = JsonSerializer.Deserialize<Response>(addTaskRes);
            if (addTaskResponse?.ErrorMessage != null)
            {
                Console.WriteLine("AssignTask_InvalidBoard: Failed to add initial task");
                return;
            }

            // Try to assign the task to a different board (invalid board name)
            string newAssignee = "newuser@example.com";
            us.Register(newAssignee, password);  // Ensure the new assignee user is registered

            string assignTaskRes = ts.AssignTask(email, "InvalidBoard", 0, 0, newAssignee); // Assuming the task ID is 0
            Response? assignTaskResponse = JsonSerializer.Deserialize<Response>(assignTaskRes);
            Console.WriteLine(assignTaskResponse?.ErrorMessage != null ? "AssignTask_InvalidBoard: Passed" : "AssignTask_InvalidBoard: Failed");
        }

        public void AssignTask_Success()
        {
            Init();
            // Add a task
            string addTaskRes = ts.AddTask(email, titel, description, dueDate, boardName);
            Response? addTaskResponse = JsonSerializer.Deserialize<Response>(addTaskRes);
            if (addTaskResponse?.ErrorMessage != null)
            {
                Console.WriteLine("AssignTask_Success: Failed to add initial task");
                return;
            }

            // Assign the task to a new assignee
            string newAssignee = "newuser@example.com";
            us.Register(newAssignee, password);  // Ensure the new assignee user is registered

            string assignTaskRes = ts.AssignTask(email, boardName, 0, 0, newAssignee); // Assuming the task ID is 0
            Response? assignTaskResponse = JsonSerializer.Deserialize<Response>(assignTaskRes);
            Console.WriteLine(assignTaskResponse?.ErrorMessage == null ? "AssignTask_Success: Passed" : "AssignTask_Success: Failed");
        }


        public void AssignTask_InvalidTask()
        {
            Init();
            // Add a task
            string addTaskRes = ts.AddTask(email, titel, description, dueDate, boardName);
            Response? addTaskResponse = JsonSerializer.Deserialize<Response>(addTaskRes);
            if (addTaskResponse?.ErrorMessage != null)
            {
                Console.WriteLine("AssignTask_InvalidTask: Failed to add initial task");
                return;
            }

            // Try to assign a non-existing task ID
            string newAssignee = "newuser@example.com";
            us.Register(newAssignee, password);  // Ensure the new assignee user is registered

            string assignTaskRes = ts.AssignTask(email, boardName, 0, 9999, newAssignee);  // Invalid task ID
            Response? assignTaskResponse = JsonSerializer.Deserialize<Response>(assignTaskRes);
            Console.WriteLine(assignTaskResponse?.ErrorMessage != null ? "AssignTask_InvalidTask: Passed" : "AssignTask_InvalidTask: Failed");
        }

        public void AssignTask_InvalidAssignee()
        {
            Init();
            // Add a task
            string addTaskRes = ts.AddTask(email, titel, description, dueDate, boardName);
            Response? addTaskResponse = JsonSerializer.Deserialize<Response>(addTaskRes);
            if (addTaskResponse?.ErrorMessage != null)
            {
                Console.WriteLine("AssignTask_InvalidAssignee: Failed to add initial task");
                return;
            }

            // Try to assign the task to a non-existing user
            string invalidAssignee = "nonexistinguser@example.com";

            string assignTaskRes = ts.AssignTask(email, boardName, 0, 0, invalidAssignee); // Assuming the task ID is 0
            Response? assignTaskResponse = JsonSerializer.Deserialize<Response>(assignTaskRes);
            Console.WriteLine(assignTaskResponse?.ErrorMessage != null ? "AssignTask_InvalidAssignee: Passed" : "AssignTask_InvalidAssignee: Failed");
        }


       public void RunAllTests()
        {
            Console.WriteLine("--------------------------Task Testing:--------------------------------");
            AddTask();
            AddTaskFail();
            AddTaskFail_Title();
            AddTaskFail_Description();
            addTaskEdit();
            editTitleTask();
            editTitleTaskFail();
            editDescriptionTask();
            editDescriptionTaskFail();
            editDueDateTask();
            ChangeStatus();

            AssignTask_Success();
            AssignTask_InvalidBoard();
            AssignTask_InvalidTask();
            AssignTask_InvalidAssignee();



            ChangeStatus_InvalidColumnOrdinal_Negative();
            ChangeStatus_InvalidColumnOrdinal_OutOfRange();
            ChangeStatus_LastColumn();
            ChangeStatus_NonExistentTask();
            ChangeStatus_NonAssignee();
            ChangeStatus_InvalidBoard();

            AssignTask_Success();
            AssignTask_InvalidBoard();
            AssignTask_InvalidTask();
            AssignTask_InvalidAssignee();


            editDueDateTask_Success();
            editDueDateTask_InvalidUser();
            editDueDateTask_InvalidBoard();
            editDueDateTask_InvalidTaskID();
            editDueDateTask_PastDueDate();
            editDescriptionTask_EmptyDescription();
            editDescriptionTask_LongDescription();
            editDescriptionTask_InvalidUser();
            editDescriptionTask_NonExistentTask();





        }







    }
}
