using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.DataLayer.Objects;

namespace IntroSE.Kanban.Backend.DataLayer.Controllers
{
    internal class BoardController : Controller<BoardDao>
    {


        const string tableName = "Boards";
        const string boardIdColumn = "BoardId";

        internal BoardController() : base(tableName)
        {


        }
        /// <summary>
        /// Updates a specific column value for a board in the database.
        /// </summary>
        /// <param name="id">The ID of the board to update.</param>
        /// <param name="columnName">The name of the column to update.</param>
        /// <param name="value">The new value to set for the column.</param>
        internal override void Update(int id, string columName, string value)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string Update = $"UPDATE {TableName} SET {columName}=@val WHERE {boardIdColumn}=@id ";
                    command.CommandText = Update;
                    //set the parameters
                    SQLiteParameter idParam = new SQLiteParameter(@"id", id);
                    command.Parameters.Add(idParam);
                    SQLiteParameter valueParam = new SQLiteParameter(@"val", value);
                    command.Parameters.Add(valueParam);

                    connection.Open();
                    res = command.ExecuteNonQuery();


                }
                catch (Exception e)
                {
                    Logger.Error($"Error inserting user: {e.Message}");


                }
                finally
                {
                    connection.Close();

                }

                if (res > 0)
                {
                    Logger.Info($"Board {id} updated successfully");
                }
                else
                {
                    Logger.Error($"Board {id} was not updated");
                }




            }
        }

        /// <summary>
        /// Inserts a new board into the database.
        /// </summary>
        /// <param name="board">The board object to insert.</param>
        /// <returns>True if the insertion was successful; otherwise, false.</returns
        internal override bool Insert(BoardDao board)
        {

            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {

                    string insert = $"INSERT INTO {TableName} ({BoardDao.BoardIdColumn} ,{BoardDao.BoardNameColumn},{BoardDao.BoardOwnerColumn}) " +
                                    $"VALUES (@id,@Name,@Owner);";
                    command.CommandText = insert;
                    //set the parameters
                    SQLiteParameter emailParam = new SQLiteParameter(@"id", board.boardId);
                    command.Parameters.Add(emailParam);
                    SQLiteParameter passwordParam = new SQLiteParameter(@"Name", board.BoardName);
                    command.Parameters.Add(passwordParam);
                    SQLiteParameter ownerParam = new SQLiteParameter(@"Owner", board.BoardOwner);
                    command.Parameters.Add(ownerParam);

                    connection.Open();
                    res = command.ExecuteNonQuery();


                }
                catch (Exception e)
                {
                    Logger.Error($"Error inserting user: {e.Message}");
                    return false;

                }
                finally
                {
                    connection.Close();

                }
                if(res > 0)
                {
                    Logger.Info($"Board {board.boardId} inserted successfully");
                    return true;
                }
                return false;




            }
        }


        /// <summary>
        /// Retrieves all boards from the database.
        /// </summary>
        /// <returns>A list of all boards retrieved from the database.</returns>
        internal List<BoardDao> GetAllBoard()
        {
            string commandLine = $"SELECT * FROM {TableName}";
            string error = "Error getting all boards";
            List<BoardDao> resList = new List<BoardDao>();
            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {

                try
                {



                    string getAll = commandLine;
                    command.CommandText = getAll;
                    connection.Open();
                    //var res = command.ExecuteNonQuery();

                    SQLiteDataReader dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        //get the data from the database
                        var boardId = dataReader.GetInt32(0);
                        var boardName = dataReader.GetString(1);
                        var boardOwner = dataReader.GetString(2);
                        var board = new BoardDao(boardId, boardName, boardOwner);
                        resList.Add(board);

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
        /// Deletes a board from the database along with its associated columns, users, and tasks.
        /// </summary>
        /// <param name="boardId">The ID of the board to delete.</param>
        internal void DeleteBoard(int boardId)
        {
            bool res = this.deleteAllByBoardId(BoardDao.BoardIdColumn, boardId);
          

                if (res) //if the board was deleted successfully

                {
                    //delete all the columns of the board
                    ColumnController columnController = new ColumnController();
                    columnController.DeleteAllColumns(boardId);

                    //delete all the Members of the board
                    BoardUserController boardUserController = new BoardUserController();
                    boardUserController.DeleteAllBoardUsers(boardId);

                    //delete all the tasks of the board
                    TaskController taskController = new TaskController();
                    taskController.DeleteAllTasks(boardId);
                }




            
        }
        //reset all the data of the boards
        internal void DeleteAllBoards()
        {
           this.DeleteAllData(); 
        }

        /// <summary>
        /// Retrieves all boards owned by a specific user from the database.
        /// </summary>
        /// <param name="email">The email of the user whose boards to retrieve.</param>
        /// <returns>A list of boards owned by the user.</return
        internal List<BoardDao> GetUserBoard(string email)
        {
            string commandLine = $"SELECT * FROM {TableName} WHERE {BoardDao.BoardOwnerColumn}=@email";
            string error = "Error getting all boards of the user";


            List<BoardDao> resList = new List<BoardDao>();
            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {

                try
                {



                    string getAll = commandLine;
                    command.CommandText = getAll;
                    SQLiteParameter emailParam = new SQLiteParameter(@"email", email);
                    command.Parameters.Add(emailParam);
                    connection.Open();
                    var res = command.ExecuteNonQuery();

                    SQLiteDataReader dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        //get the data from the database
                        var boardId = dataReader.GetInt32(0);
                        var boardName = dataReader.GetString(1);
                        var boardOwner = dataReader.GetString(2);
                        var board = new BoardDao(boardId, boardName, boardOwner);
                        resList.Add(board);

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

    
    }

}

