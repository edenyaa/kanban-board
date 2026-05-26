using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using log4net;
using IntroSE.Kanban.Backend.DataLayer;
using IntroSE.Kanban.Backend.DataLayer.Objects;
using IntroSE.Kanban.Backend.DataLayer.Controllers;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class UserFacade
    {
        internal Dictionary<string, UserBL> users;
        private static readonly ILog Logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);
        internal UserController userController=new UserController();

        internal UserFacade()
        {
            users = new Dictionary<string, UserBL>();
        }
        /// <summary>
        /// Validates the strength of a password based on specified criteria.
        /// </summary>
        /// <param name="pass">The password string to validate.</param>
        /// <returns>True if the password meets the criteria (length between 6 and 20 characters, contains at least one uppercase letter, one lowercase letter, and one digit); otherwise, false.</returns>
        private bool ValidPass(string pass)
        {
            // Check if the password length is between 6 and 20 characters
            if (pass.Length < 6 || pass.Length > 20)
            {
                return false;
            }

            // Initialize variables to track character types
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;

            // Iterate through each character in the password
            foreach (char c in pass)
            {
                // Check if the character is uppercase
                if (char.IsUpper(c))
                {
                    hasUpper = true;
                }

                // Check if the character is lowercase
                if (char.IsLower(c))
                {
                    hasLower = true;
                }

                // Check if the character is a digit
                if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
            }

            // Return true if the password meets all criteria 
            return hasUpper && hasLower && hasDigit;
        }

        /// <summary>
        /// Logs in a user with the specified email and password.
        /// </summary>
        /// <param name="email">The email of the user attempting to log in.</param>
        /// <param name="password">The password of the user attempting to log in.</param>
        /// <returns>A success message indicating the user has logged in successfully.</returns>
        /// <exception cref="Exception">Thrown when the user does not exist or login fails.</exception>
        internal string Login(string email, string password)

        {
            if (!IsUserExist(email))
            {
                throw new Exception("User does not exist");
            }


            UserBL user = GetUser(email);

            user.Login(email, password);

            Logger.Info("User with email: " + email + " logged in successfully");

            return "User with email: " + email + " logged in successfully";


        }
        /// <summary>
        /// Logs out a user with the specified email.
        /// </summary>
        /// <param name="email">The email of the user attempting to log out.</param>
        /// <exception cref="Exception">Thrown when the user does not exist.</exception>
        internal void Logout(string email)
        {
            if (!IsUserExist(email))
            {
                throw new Exception("User does not exist");
            }

            UserBL user = GetUser(email);

            user.Logout();

            Logger.Info("User with email: " + email + " logged out successfully");
        }
        /// <summary>
        /// Checks if the user with the specified email is currently logged in.
        /// </summary>
        /// <param name="email">The email of the user to check.</param>
        /// <returns>True if the user is logged in; otherwise throw Exception!.</returns>
        /// <exception cref="Exception">Thrown when the user is not logged in.</exception>
        internal bool IsLoggedIn(string email)
        {

            UserBL user = GetUser(email);
            if (!user.IsLoggedIn())
            {
                throw new Exception("User is not logged in");
            }
            return user.IsLoggedIn();
        }
        /// <summary>
        /// Retrieves the UserBL object associated with the specified email.
        /// </summary>
        /// <param name="email">The email of the user to retrieve.</param>
        /// <returns>The UserBL object corresponding to the email.</returns>
        /// <exception cref="Exception">Thrown when the user does not exist.</exception>
        internal UserBL GetUser(string email)
        {
            if (IsUserExist(email))
            {
                foreach (var user in users)
                {
                    if (user.Key.ToLower() == email.ToLower())
                    {
                        return user.Value;
                    }
                    
                }
                throw new Exception("User does not exist");
            }
            else
            {
                return null;
            }
           
        }
        /// <summary>
        /// Checks if a user with the specified email exists in the users collection.
        /// </summary>
        /// <param name="email">The email of the user to check.</param>
        /// <returns>True if the user exists; otherwise, false.</returns>
        private bool IsUserExist(string email)
        {
            foreach (var user in users)
            {
                if (user.Key.ToLower() == email.ToLower())
                {
                    return true;
                }
                
            }
            return false;
        }

        /// <summary>
        /// Checks if the given email address contains both "@" and "." characters in the correct order and position.
        /// </summary>
        /// <param name="email">The email address to validate.</param>
        /// <returns>True if the email address is considered valid; otherwise, false.</returns>
        private bool ValidEmail(string email)
        {
            bool isValid = false;

            // Check if the email contains both "@" and "."
            if (email.Contains("@") && email.Contains("."))
            {
                int atIndex = email.IndexOf("@");
                int dotIndex = email.IndexOf(".");

                // Ensure "@" appears before "."
                if (atIndex < dotIndex)
                {
                    // Ensure there are characters before and after "@" and "."
                    if (atIndex > 0 && dotIndex < email.Length - 1)
                    {
                        // Ensure "@" is not at the beginning and "." is not at the end
                        if (atIndex != email.Length - 1 && dotIndex != 0)
                        {
                            isValid = true;
                        }
                    }
                }
            }

            return isValid;
        }


        /// <summary>
        /// Registers a new user with the specified email and password.
        /// </summary>
        /// <param name="email">The email of the user to register.</param>
        /// <param name="password">The password of the user to register.</param>
        /// <returns>The UserBL object representing the newly registered user.</returns>
        /// <exception cref="Exception">Thrown when the user already exists, password is invalid, or email is invalid.</exception>
        internal UserBL Register(string email, string password)
        {
            // Convert email to lowercase to ensure case insensitivity

            // Check if the user already exists
            if (IsUserExist(email))
            {
                throw new Exception("User already exists");
            }

            // Validate the password
            if (!ValidPass(password))
            {
                throw new Exception("Invalid password");
            }

            // Validate the email format
            if (!ValidEmail(email))
            {
                throw new Exception("Invalid email");
            }

            // Create a new UserBL object
            var user = new UserBL(email, password);

            // Persist the user in the database
            if (user.userDAO.IsPersist)
            {
                users.Add(email, user);
                Logger.Info($"The user {email} was added successfully to the database");
            }
            else
            {
                throw new Exception("Failed to add the user to the database");
            }

            // Login the user after registration
            this.Login(email, password);

            return user;
        }

        internal void LoadData()
        {
            List<UserDao> usersDao = userController.GetAllUsers();
            foreach (UserDao user in usersDao)
            {
                UserBL userBL = new UserBL(user);
                users.Add(user.Email, userBL);
            }
        }
        /// <summary>
        /// Deletes all data associated with users using the UserController.
        /// </summary>
        internal void DeleteData()
        {
            var userController = new UserController();
            userController.DeleteAllData();
        }

    }

}

