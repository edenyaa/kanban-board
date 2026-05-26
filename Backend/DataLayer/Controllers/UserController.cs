using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataLayer.Objects;
using System.Data.SQLite;
using System.Transactions;
using log4net;

namespace IntroSE.Kanban.Backend.DataLayer.Controllers
{
    internal class UserController:Controller<UserDao>
    {
         private const string TableName = "Users";
        
        internal UserController():base(TableName)
        {
            
        }
        /// <summary>
        /// Inserts a new user into the database.
        /// </summary>
        /// <param name="user">The UserDao object representing the user to insert.</param>
        /// <returns>True if the user was successfully inserted; false otherwise.</returns>
        internal override bool Insert(UserDao user)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(this.connectionString)) 
            using (var command = new SQLiteCommand(null, connection)) { 
                try {

                    string insert= $"INSERT INTO {TableName} ({UserDao.ColumnEmail} ,{UserDao.ColumnPassword}) " +
                        $"VALUES (@emailVal,@passwordVal);";
                    command.CommandText = insert ;
                    //set the parameters
                    SQLiteParameter emailParam = new SQLiteParameter(@"emailVal", user.Email);
                    command.Parameters.Add(emailParam);
                    SQLiteParameter passwordParam = new SQLiteParameter(@"passwordVal", user.Password);
                    command.Parameters.Add(passwordParam);

                    connection.Open();
                    res= command.ExecuteNonQuery();


                }
                catch (Exception e) { 
                  Logger.Error($"Error inserting user: {e.Message}");
                  return false;
                        
                }
                finally {
                    connection.Close();
                    
                }
                return res>0;



            }
            
            
        }
        /// <summary>
        /// Retrieves all users from the database.
        /// </summary>
        /// <returns>A list of UserDao objects representing all users in the database.</returns>
        internal List<UserDao> GetAllUsers()
        {
            string commandLine = $"SELECT * FROM {TableName}";
            string error = "Error getting all Users";
            int res = -1;
            var resList = new List<UserDao>();

            using (var connection = new SQLiteConnection(this.connectionString))
            using (var command = new SQLiteCommand(null, connection))
            {
                try
                {

                    string getAll = commandLine;
                    command.CommandText = getAll;
                    connection.Open();
                    res = command.ExecuteNonQuery();
                    SQLiteDataReader dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        //get the data from the database
                       var email = dataReader.GetString(0);
                        var password = dataReader.GetString(1);
                        UserDao user = new UserDao(email, password);
                        resList.Add(user);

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
