using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.DataLayer.Objects;
using Microsoft.VisualBasic.CompilerServices;

namespace IntroSE.Kanban.Backend.DataLayer.Controllers
{
    internal class ColumnController:Controller<ColumnDao>

    {
        new const string TableName = "Column";
        internal ColumnController() : base(TableName)
        {

        }
        /// <summary>
        /// Updates the limit of a column in the database.
        /// </summary>
        /// <param name="boardId">The ID of the board containing the column.</param>
        /// <param name="columnName">The name of the column to update.</param>
        /// <param name="newLimit">The new limit value to set for the column.</param>
        internal override void Update(int boardId,string ColumName,int newLimit)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string update = $"UPDATE {TableName} SET {ColumnDao.LimitColumn}=@newLimit WHERE {ColumnDao.BoardIdColumn}=@boardId AND {ColumnDao.ColumnNameColumn}=@ColumName";
                    command.CommandText = update;

                    //set the parameters
                    SQLiteParameter newLimitP = new SQLiteParameter(@"newLimit", newLimit);
                    SQLiteParameter boardIdP = new SQLiteParameter(@"boardId", boardId);
                    SQLiteParameter ColumNameP = new SQLiteParameter(@"ColumName", ColumName);
                    command.Parameters.Add(newLimitP);
                    command.Parameters.Add(boardIdP);
                    command.Parameters.Add(ColumNameP);
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    Logger.Error($"Error Update Column user: {e.Message}");
                }
                finally
                {
                    connection.Close();
                }
            }
           
        }
        /// <summary>
        /// Inserts a new column into the database for a specific board.
        /// </summary>
        /// <param name="column">The ColumnDao object representing the column to insert.</param>
        /// <returns>True if the insertion was successful; otherwise, false.</returns>
        internal override bool Insert(ColumnDao column)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {

                    string insert = $"INSERT INTO {TableName} ({ColumnDao.BoardIdColumn} ,{ColumnDao.ColumnNameColumn},{ColumnDao.LimitColumn}) " +
                                      $"VALUES (@id,@Name,@LimitValue);";
                    
                    command.CommandText = insert;
                    //set the parameters
                    SQLiteParameter boardIdP = new SQLiteParameter(@"id", column.boardId);
                    command.Parameters.Add(boardIdP);
                    SQLiteParameter columnNameP = new SQLiteParameter(@"Name", column.columnName);
                    command.Parameters.Add(columnNameP);
                    SQLiteParameter columnLimitP = new SQLiteParameter(@"LimitValue", column.Limit);
                    command.Parameters.Add(columnLimitP);
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    Logger.Error($"Error inserting Column: {e.Message}");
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
        /// Retrieves all columns associated with a specific board from the database.
        /// </summary>
        /// <param name="boardId">The ID of the board to retrieve columns for.</param>
        /// <returns>A list of ColumnDao objects representing all columns associated with the board.</returns>
        internal List<ColumnDao> GetColumns(int boardId)
        {
            int res = -1;
            var resList = new List<ColumnDao>();

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string getAll = $"SELECT * FROM {TableName} WHERE {ColumnDao.BoardIdColumn}=@id";

                    command.CommandText = getAll;
                    SQLiteParameter boardIdParam = new SQLiteParameter(@"id", boardId);
                    command.Parameters.Add(boardIdParam);
                    connection.Open();
                    SQLiteDataReader dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        //get the data from the database
                        string columnName = dataReader.GetString(0);
                        int limit = dataReader.GetInt32(1);
                        int boardIdRes = dataReader.GetInt32(2);
                        ColumnDao column = new ColumnDao(boardIdRes, columnName, limit);
                        resList.Add(column);
                    }


                }
                catch (Exception e)
                {
                    Logger.Error($"did not get the column :( : {e.Message}");


                }
                finally
                {
                    connection.Close();

                }

            }

            return resList;
        }
        /// <summary>
        /// Deletes all columns associated with a specific board from the database.
        /// </summary>
        /// <param name="boardId">The ID of the board from which to delete all columns.</param>
        internal void DeleteAllColumns(int boardId)
        {
            this.deleteAllByBoardId(ColumnDao.BoardIdColumn, boardId);
        }
    }
}
