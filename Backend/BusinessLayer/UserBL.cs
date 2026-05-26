using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataLayer.Objects;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer
{



    internal class UserBL
    {
        private static readonly ILog logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);
        private bool IsLogin;
        private string email;
        internal UserDao userDAO { get; set; }
        internal string Email() { return email; }


        internal bool IsLoggedIn()
        {
            return IsLogin;
        }
        private string password;
        internal UserBL(string email, string password)
        {
            userDAO= new UserDao(email, password);
            this.email = email;
            this.password = password;
            IsLogin = false;
            userDAO.Persist(userDAO);
        }
        internal UserBL(UserDao user)
        {
            userDAO = user;
            this.email = user.Email;
            this.password = user.Password;
            IsLogin = false;
        }
        /// <summary>
        /// Logs in the user to the system.
        /// </summary>
        /// <param name="email">The email address of the user attempting to log in.</param>
        /// <param name="password">The password for the user's account.</param>
        /// <exception cref="Exception">Thrown when the user is already logged in or if the password is incorrect.</exception>
        internal void Login(string email, string password)
        {
            // Check if the user is already logged in
            if (IsLogin)
            {
                logger.Error("User is already logged in");
                throw new Exception("User is already logged in");
            }

            // Validate the user's password
            if (this.password != password)
            {
                logger.Error($"Wrong password for user: {email}");
                throw new Exception("Wrong password");
            }

            // Set the user's login status to true
            IsLogin = true;
        }

        /// <summary>
        /// Logs out the user from the system.
        /// </summary>
        /// <exception cref="Exception">Thrown when the user is not logged in.</exception>
        internal void Logout()
        {
            // Check if the user is logged in
            if (!IsLogin)
            {
                logger.Error($"{email} is not logged in");
                throw new Exception("User is not logged in");
            }

            // Set the user's login status to false upon successful logout
            IsLogin = false;
        }
    }




}