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
    internal class BoardUserController : Controller<BoardUserStatusDao>
    {
        new const string TableName = "BoardUserStatus";
        internal BoardUserController() : base(TableName)
        {
        }

        internal override bool Delete(BoardUserStatusDao obj)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string delete = $"DELETE FROM {TableName} WHERE {BoardUserStatusDao.ColumnBoardId}=@boardId AND {BoardUserStatusDao.ColumnEmail}=@memberEmail";
                    command.CommandText = delete;

                    //set the parameters
                    SQLiteParameter boardIdP = new SQLiteParameter(@"boardId", obj.boardId);
                    command.Parameters.Add(boardIdP);
                    SQLiteParameter memberP = new SQLiteParameter(@"memberEmail", obj.Email);
                    command.Parameters.Add(memberP);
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

                if (res > 0) //if the board was deleted successfully
                {
                    return true;
                }

                return false;
            }
        }
        /// <summary>
        /// Inserts a new board user status into the database.
        /// </summary>
        /// <param name="boardUser">The BoardUserStatusDao object representing the board user to insert.</param>
        /// <returns>True if the insertion was successful; otherwise, false.</returns>
        internal override bool Insert(BoardUserStatusDao boardUser)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string insert = $"INSERT INTO {TableName} ({BoardUserStatusDao.ColumnBoardId} ,{BoardUserStatusDao.ColumnEmail},{BoardUserStatusDao.ColumnStatus}) " +
                                    $"VALUES (@id,@Email,@Status);";
                    command.CommandText = insert;
                    //set the parameters
                    SQLiteParameter emailParam = new SQLiteParameter(@"id",boardUser.boardId);
                    command.Parameters.Add(emailParam);
                    SQLiteParameter passwordParam = new SQLiteParameter(@"Email", boardUser.Email);
                    command.Parameters.Add(passwordParam);
                    SQLiteParameter ownerParam = new SQLiteParameter(@"Status", boardUser.Status);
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
                return res > 0;



            }
        }
        /// <summary>
        /// Updates the status of a user in a specific board.
        /// </summary>
        /// <param name="email">The email of the user to update.</param>
        /// <param name="boardId">The ID of the board where the user status is updated.</param>
        /// <param name="value">The new status value to set.</param>
        internal void Update(string email,int boardId,string value)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string Update = $"UPDATE {TableName} SET {BoardUserStatusDao.ColumnStatus}=@val WHERE {BoardUserStatusDao.ColumnBoardId}=@id AND {BoardUserStatusDao.ColumnEmail}=@email ";
                    command.CommandText = Update;
                    //set the parameters
                    SQLiteParameter idParam = new SQLiteParameter(@"id", boardId);
                    command.Parameters.Add(idParam);
                    SQLiteParameter valueParam = new SQLiteParameter(@"val", value);
                    command.Parameters.Add(valueParam);
                    SQLiteParameter emailParam = new SQLiteParameter(@"email", email);
                    command.Parameters.Add(emailParam);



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
                    Logger.Info($"User Member: {email} in board {boardId} status has changed to {value}");
                }
                else
                {
                    Logger.Error($"User Member :{email} has not changed status");
                }




            }


        }

        /// <summary>
        /// Deletes a specific board user from the database.
        /// </summary>
        /// <param name="email">The email of the user to delete from the board.</param>
        /// <param name="boardId">The ID of the board from which to delete the user.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        internal bool DeleteBoardUser(string email, int boardId)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string delete = $"DELETE FROM {TableName} WHERE {BoardUserStatusDao.ColumnBoardId} = @boardId AND {BoardUserStatusDao.ColumnEmail} = @Email";
                    command.CommandText = delete;

                    // Set the parameters
                    SQLiteParameter boardIdParam = new SQLiteParameter(@"boardId", boardId);
                    command.Parameters.Add(boardIdParam);
                    SQLiteParameter emailParam = new SQLiteParameter(@"Email", email);
                    command.Parameters.Add(emailParam);

                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    Logger.Error($"Error removing user from board: {e.Message}");
                    return false;
                }
                finally
                {
                    connection.Close();
                }
            }

            return res > 0;
        }
        /// <summary>
        /// Retrieves all board users associated with a specific board from the database.
        /// </summary>
        /// <param name="boardId">The ID of the board to retrieve users for.</param>
        /// <returns>A list of BoardUserStatusDao objects representing all users associated with the board.</returns>
        internal List<BoardUserStatusDao> GetBoardUsers(int boardId)
        {
            string commandLine = $"SELECT * FROM {TableName} WHERE {BoardUserStatusDao.ColumnBoardId}=@id";
            string error = "Error getting all boards of the user";


            List<BoardUserStatusDao> resList = new List<BoardUserStatusDao>();
            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {

                try
                {
                    string getAll = commandLine;
                    command.CommandText = getAll;
                    SQLiteParameter boardIdparam = new SQLiteParameter(@"id", boardId);
                    command.Parameters.Add(boardIdparam);
                    connection.Open();
                    var res = command.ExecuteNonQuery();

                    SQLiteDataReader dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        //get the data from the database
                        var MemberEmail = dataReader.GetString(0);                     
                        var memberStatus = dataReader.GetString(2);
                        BoardUserStatusDao member = new BoardUserStatusDao(MemberEmail, boardId, memberStatus);

                  
                        resList.Add(member);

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
        /// Deletes all board users associated with a specific board from the database.
        /// </summary>
        /// <param name="boardId">The ID of the board from which to delete all users.</param>
        internal void DeleteAllBoardUsers(int boardId)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string delete = $"DELETE FROM {TableName} WHERE {BoardUserStatusDao.ColumnBoardId}=@boardId";
                    command.CommandText = delete;

                    //set the parameters
                    SQLiteParameter boardIdP = new SQLiteParameter(@"boardId", boardId);
                    command.Parameters.Add(boardIdP);
                    connection.Open();
                    res = command.ExecuteNonQuery();


                }
                catch (Exception e)
                {
                    Logger.Error($"Error Delete All board Columns user: {e.Message}");
                }
                finally
                {
                    connection.Close();

                }


            }
        }
    }


}
