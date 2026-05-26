using IntroSE.Kanban.Backend.DataLayer.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataLayer.Objects
{
    internal class UserDao : DataObj<UserDao>
    {
        private string email;
        
        internal string Password;
        
           
        
        internal const string ColumnPassword= "Password";
        internal const string ColumnEmail = "Email";

        internal UserDao(string email, string password):base(new UserController())
        {
           this.email = email;
           this.Password = password;

        }

        internal string Email { get => email; 
            set {
                email = value;
                } 
        }

    }
}
