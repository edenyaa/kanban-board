using IntroSE.Kanban.Frontend.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.ViewModel
{
    internal class MainWindowViewModel: NotifiableBase
    {
        public ServiceController Controller { get; set; }
        private string email;
        private string password;
        public string Password
        {
            get { return password; }
            set
            {
                this.password=value;
                NotifyPropertyChanged("Password");
            }
        }
        public string Email
        {
            get { return email; }
            set
            {
                email=value;
                NotifyPropertyChanged("Email");
            }
        }
        public MainWindowViewModel() { 
              this.Controller = new ServiceController();
            this.Email="mail@mail.com";
            this.Password="Password1";

        }
        // Add a property to expose the error message to the UI if needed
        public string ErrorMessage { get; private set; }
        public UserModel Login()
        {
            try
            {
                // Attempt to login and return the UserModel
                return Controller.Login(Email, Password);
            }
            catch (Exception ex)
            {
                // Handle the exception and return null
                HandleLoginException(ex);
                return null;
            }
        }

        private void HandleLoginException(Exception ex)
        {
            // Log or handle the exception in a way that's appropriate for your application
            Console.WriteLine($"Login failed: {ex.Message}"); // Replace this with your error handling or logging mechanism
        }
        public void Register()
        {
            try
            {
                // Attempt to register and notify success
                Controller.Register(Email, Password);
                NotifyRegistrationSuccess();
            }
            catch (Exception ex)
            {
                // Handle the exception
                HandleRegistrationException(ex);
            }
        }

        private void HandleRegistrationException(Exception ex)
        {
            // Log or handle the exception in a way that's appropriate for your application
            Console.WriteLine($"Registration failed: {ex.Message}"); // Replace this with your error handling or logging mechanism
        }

        private void NotifyRegistrationSuccess()
        {
            // Notify the user of successful registration
            Console.WriteLine("Registration successful."); // Replace this with your success notification mechanism
        }



    }
}
