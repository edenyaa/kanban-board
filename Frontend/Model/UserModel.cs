using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Frontend.Model
{
    internal class UserModel:Notifiable
    {
        private string email;
        public string Email
        {
            get { return email; }
            set
            {
                email=value;
                NotifyPropertyChanged("Email");
            }
        }
        private string password;

        public UserModel(ServiceController controller,string email):base(controller)
        {
            this.Email = email;
           
           
        }

        public string getEmail()
        {
            return email;
        }

        public string getPassword()
        {
            return password;
        }

    }
}
