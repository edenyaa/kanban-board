using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataLayer.Objects;
using IntroSE.Kanban.Backend.ServiceLayer;

namespace IntroSE.Kanban.Backend.DataLayer.Controllers
{
    internal class TaskController:Controller<TaskDao>
    {
        new const string TableName = "Tasks";
        internal TaskController():base(TableName) { }
        /// <summary>
        /// Inserts a new task into the database.
        /// </summary>
        /// <param name="task">The TaskDao object containing task information to insert.</param>
        /// <returns>True if the task was successfully inserted, otherwise false.</returns
        internal override bool Insert(TaskDao task)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string insert = $"INSERT INTO {TableName} ({TaskDao.IdColumn} ,{TaskDao.BoardIdColumn},{TaskDao.TitleColumn},{TaskDao.DescriptionColumn},{TaskDao.DueDateColumn},{TaskDao.CreationTimeColumn},{TaskDao.EmailAssigneeColumn},{TaskDao.ColumnOrdinalColumn}) " +
                                    $"VALUES (@taskIdVal,@BoardIdVal,@TitleVal,@DescriptionVal,@DueDateVal,@creationTimeVal,@EmailAssigneeVal,@columnOrd);";
                    command.CommandText = insert;
                    //set the parameters
                    SQLiteParameter taskId = new SQLiteParameter(@"taskIdVal", task.TaskID);
                    command.Parameters.Add(taskId);
                    SQLiteParameter boardId = new SQLiteParameter(@"BoardIdVal", task.BoardId);
                    command.Parameters.Add(boardId);
                    SQLiteParameter title = new SQLiteParameter(@"TitleVal", task.Title);
                    command.Parameters.Add(title);
                    SQLiteParameter description = new SQLiteParameter(@"DescriptionVal", task.Description);
                    command.Parameters.Add(description);
                    SQLiteParameter douDate = new SQLiteParameter(@"DueDateVal", JsonSerializer.Serialize(task.DueDate));
                    command.Parameters.Add(douDate);
                    SQLiteParameter creationTime = new SQLiteParameter(@"creationTimeVal", JsonSerializer.Serialize(task.creationTime));
                    command.Parameters.Add(creationTime);
                    SQLiteParameter emailAssign = new SQLiteParameter(@"EmailAssigneeVal", task.EmailAssignee);
                    command.Parameters.Add(emailAssign);
                    SQLiteParameter columnOrd = new SQLiteParameter(@"columnOrd", task.TaskColumn);
                    command.Parameters.Add(columnOrd);

                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    Logger.Error($"Error inserting Task: {e.Message}");
                    return false;
                }
                finally
                {
                    connection.Close();

                }
                return res > 0;
            }
        }

        internal void DeleteAllTasks(int boardId)
        {
           this.deleteAllByBoardId(TaskDao.BoardIdColumn,boardId);
        }
        internal void DeleteTask(int boardId,int taskId)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// Retrieves all tasks from the database that belong to a specific board identified by boardId.
        /// </summary>
        /// <param name="boardId">The ID of the board to filter tasks by.</param>
        /// <returns>A list of TaskDao objects representing tasks belonging to the specified board.</returns>
        internal List<TaskDao> GetAllTaskByBoardId(int boardId)
        {
            string commandLine = $"SELECT * FROM {TableName} WHERE {TaskDao.BoardIdColumn}=@boardId";
            string error = "Error getting all boards";
            List<TaskDao> resList = new List<TaskDao>();
            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {

                try
                {



                    string getAll = commandLine;
                    command.CommandText = getAll;
                    SQLiteParameter boardIdParam = new SQLiteParameter(@"boardId", boardId);
                    command.Parameters.Add(boardIdParam);
                    connection.Open();
                    var res = command.ExecuteNonQuery();

                    SQLiteDataReader dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        //get the data from the database
                         boardId = dataReader.GetInt32(1);
                        var taskID = dataReader.GetInt32(0);
                        var title = dataReader.GetString(2);
                        var description = dataReader.GetString(3);
                        var emailAssignee = dataReader.GetString(6);
                        DateTime creationTime = JsonSerializer.Deserialize<DateTime>(dataReader.GetString(5)); 
                         
                        DateTime dueDate = JsonSerializer.Deserialize<DateTime>( dataReader.GetString(4));
                        var ColumnOrdinal = dataReader.GetString(7);

                        var Task = new TaskDao(taskID, boardId, title, description, dueDate, creationTime, emailAssignee, ColumnOrdinal);
                        resList.Add(Task);

                    }


                }
                catch (Exception e)
                {
                    Logger.Error($"{error}: {e.Message}");


                }
                finally
                {
                    connection.Close();

                }

            }

            return resList;

        }



        /// <summary>
        /// Updates a task's information in the database.
        /// </summary>
        /// <param name="key1">The TaskId of the task to update.</param>
        /// <param name="key2">The BoardId of the task to update.</param>
        /// <param name="columnName">The column name to update.</param>
        /// <param name="value">The new value to set for the specified column.</param>
        /// <returns>True if the task was successfully updated, otherwise false.</returns>
        internal override bool Update(int key1, int key2, string columnName, string value)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string update = $"UPDATE {TableName} SET {columnName} = @value WHERE TaskId = @key1 AND BoardId = @key2";
                    command.CommandText = update;

                    command.Parameters.AddWithValue("@value", value);
                    command.Parameters.AddWithValue("@key1", key1);
                    command.Parameters.AddWithValue("@key2", key2);

                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    Logger.Error($"Error updating record: {e.Message}");
                    return false;
                }
                finally
                {
                    connection.Close();
                }

                return res > 0;
            }
        }
        /// <summary>
        /// Retrieves all tasks from the database that belong to a specific board and column.
        /// </summary>
        /// <param name="boardId">The ID of the board to filter tasks by.</param>
        /// <param name="columnOrdinal">The ordinal value of the column to filter tasks by.</param>
        /// <returns>A list of TaskDao objects representing tasks matching the criteria.</returns>
        internal List<TaskDao> GetAllTaskByBoardIdAndColum(int boardId,string columnOrdinal)
        {
            string commandLine = $"SELECT * FROM {TableName} WHERE {TaskDao.BoardIdColumn}=@boardId AND {TaskDao.ColumnOrdinalColumn}=@ColumnOrd";
            List<TaskDao> resList = new List<TaskDao>();
            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {

                try
                {



                    string getAll = commandLine;
                    command.CommandText = getAll;
                    SQLiteParameter boardIdParam = new SQLiteParameter(@"boardId", boardId);
                    SQLiteParameter columnOrdinalParam = new SQLiteParameter(@"ColumnOrd", columnOrdinal);
                    command.Parameters.Add(boardIdParam);
                    command.Parameters.Add(columnOrdinalParam);

                    connection.Open();

                    SQLiteDataReader dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        //get the data from the database
                        boardId = dataReader.GetInt32(1);
                        var taskID = dataReader.GetInt32(0);
                        var title = dataReader.GetString(2);
                        var description = dataReader.GetString(3);
                        var emailAssignee = dataReader.GetString(6);
                      
                        DateTime creationTime = JsonSerializer.Deserialize<DateTime>(dataReader.GetString(5));
                        DateTime dueDate = JsonSerializer.Deserialize<DateTime>(dataReader.GetString(4));
                        var ColumnOrdinal = dataReader.GetString(7);

                        var Task = new TaskDao(taskID, boardId, title, description, dueDate, creationTime, emailAssignee, ColumnOrdinal);
                        resList.Add(Task);

                    }


                }
                catch (Exception e)
                {
                    Logger.Error(e.Message);


                }
                finally
                {
                    connection.Close();

                }

            }

            return resList;
        }

    }
}
