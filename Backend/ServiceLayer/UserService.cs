using IntroSE.Kanban.Backend.BusinessLayer;
using System;
using System.Text.Json.Nodes;
using System.Text.Json;
using System.Text.Json.Serialization;
using log4net;
using log4net.Config;
using System.IO;
using System.Reflection;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class UserService
    {
        internal UserFacade UF { get; set; }

        private static readonly ILog Logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);
        internal UserService(UserFacade userFacade)
        {

            UF = userFacade;
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));
        }

        /// <summary> Registers a new user in the system with the provided email and password.</summary>
        /// <param name="email"> The email address of the user to be registered</param>
        /// <param name="password"> The password for the user's account</param>
        /// /// <returns> If the registration is successful,the response indicates success,unless the response indicates failure. </returns>
        /// and login in the user
        public string Register(string email, string password)
        {
            try
            {
                var user = UF.Register(email, password);
                Logger.Info("User with email: " + email + " registered");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {

                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));

            }
        }
        /// <summary>this function log in a user that already register /// </summary>
        /// <param name="email">The email address of the user attempting to log in.</param>
        /// <param name="password">The password for the user's account.</param>
        /// <returns>A string indicating the result of the login attempt. The response indicates success if the login is successful, otherwise it indicates failure.</returns>
        public string Login(string email, string password)
        {
            try
            {
                UF.Login(email, password);
                Logger.Info("User with email: " + email + " logged in");
                return JsonSerializer.Serialize(new Response(null, email));
            }
            catch (Exception e)
            {
                Logger.Error("User with email: " + email + " failed to log in");
                var message = new Response(e.Message, null);
                return JsonSerializer.Serialize(message);

            }


            


        }
        /// <summary>
        /// Logs out a user from the system using the provided email.
        /// </summary>
        /// <param name="email">The email address of the user attempting to log out.</param>
        /// <returns>A string indicating the result of the logout attempt. The response indicates success if the logout is successful, otherwise it indicates failure.</returns>
        public string Logout(string email)
        {
            try
            {
                UF.Logout(email);
                Logger.Info("User with email: " + email + " logged out");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception e)
            {
                Logger.Info("User with email: " + email + " failed logged out");
                var message = e.Message;
                return JsonSerializer.Serialize(new Response(message));
            }
        }
        /// <summary>
        /// Loads data into the UF (User Framework) component.
        /// </summary>
        public void LoadData()
        {
            UF.LoadData();
        }

        /// <summary>
        /// Deletes data from the UF (User Framework) component.
        /// </summary>
        public void DeleteData()
        {
            UF.DeleteData();
        }

    }
}

