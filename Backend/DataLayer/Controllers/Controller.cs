

﻿using IntroSE.Kanban.Backend.BusinessLayer;

using IntroSE.Kanban.Backend.DataLayer.Objects;

using log4net;
using Microsoft.VisualStudio.TestPlatform.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataLayer.Controllers
{
    internal abstract class Controller<T>
    {
        internal string TableName;
        internal readonly string connectionString;
        internal static readonly ILog Logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);
        internal Controller(string tableName)
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(),"kanban.db")) ;
            this.connectionString = $"Data Source={path}; Version=3;";  

            TableName = tableName;
        }

    
        /// <summary>
        /// Deletes all data from the database table specified by TableName.
        /// </summary>
        internal void DeleteAllData()
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {

                    string deleteALL = "DELETE FROM " + TableName;
                    command.CommandText = deleteALL;
                    connection.Open();
                    res = command.ExecuteNonQuery();
                }
                catch (Exception e)
                {
                    Logger.Error($"Error Delete info in table {TableName}: {e.Message}");

                }
                finally
                {
                    connection.Close();

                }
                if(res==0)
                {
                    Logger.Info($"No data in {TableName} to delete");
                }
                if (res > 0)
                {
                    Logger.Info($"All data in {TableName} deleted successfully");
                }
            }
        }
        internal List<T> LoadData()
        {
            throw new NotImplementedException();
        }

        internal virtual bool Delete(T obj)
        {
            return true;
        }

        internal abstract bool Insert(T objDao);
        // 2 FK/PK
        internal virtual bool Update(int key1, int key2, string columnName, string value) { return true; }
        // 1 PK/FK
        internal virtual void Update(int key, string columnName, int value) { }
        // 1 PK/FK
        internal virtual void Update(int key, string columnName, string value) { }
        internal virtual void Update(string key, int key2, string columnName, string value) { }

        /// <summary>
        /// Deletes all records from the database table based on the specified board ID and column name.
        /// </summary>
        /// <param name="boardColumn">The name of the column in the database table representing the board ID.</param>
        /// <param name="id">The ID of the board for which records should be deleted.</param>
        /// <returns>True if records were deleted successfully; otherwise, false.</returns>
        internal virtual bool deleteAllByBoardId(string boardColumn,int id)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {
                    string delete = $"DELETE FROM {TableName} WHERE {boardColumn}=@boardId";
                    command.CommandText = delete;

                    //set the parameters
                    SQLiteParameter boardIdP = new SQLiteParameter(@"boardId", id);
                    command.Parameters.Add(boardIdP);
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
                    Logger.Info($"All data in {TableName} deleted successfully");
                    return true;
                }
            }
            return false;

        }
    }
}
