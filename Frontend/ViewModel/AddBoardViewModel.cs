using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using IntroSE.Kanban.Frontend.Model;

namespace Frontend.ViewModel
{
    internal class AddBoardViewModel
    {
        public string BoardName { get; set; }

        internal AddBoardViewModel()
        {
            this.BoardName = "";
        }

        internal void CreateBoard(UserModel user)
        {
            try
            {
                user.controller.CreateBoard(user.Email, BoardName);
                MessageBox.Show("Board created successfully!");
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }

        }

    }
    
}
