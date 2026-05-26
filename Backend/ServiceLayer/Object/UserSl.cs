using System;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class UserSl
    {
        public string Email { get; set; }

        public UserSl(string email)
        {
            this.Email = email;
        }
    }
}