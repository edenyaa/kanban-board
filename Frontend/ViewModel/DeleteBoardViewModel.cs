using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using IntroSE.Kanban.Frontend.Model;

namespace Frontend.ViewModel
{
    internal class DeleteBoardViewModel
    {
        public string BoardName { get; set; }

        internal DeleteBoardViewModel()
        {
            this.BoardName = "";
        }

        internal void DeleteBoard(UserModel user)
        {
            try
            {
                user.controller.DeleteBoard(user.Email, BoardName);
                MessageBox.Show("Board deleted successfully!");
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }

        }
    }
}
