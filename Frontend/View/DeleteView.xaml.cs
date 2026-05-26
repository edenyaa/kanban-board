using Frontend.ViewModel;
using IntroSE.Kanban.Frontend.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Frontend.View
{
    /// <summary>
    /// Interaction logic for DeleteView.xaml
    /// </summary>
    public partial class DeleteView : Window
    {
        private ServiceController serviceController;
        private DeleteBoardViewModel viewModel;
        private readonly UserModel user;
        internal DeleteView(UserModel user)
        {
            this.user = user;
            InitializeComponent();
            this.viewModel = new DeleteBoardViewModel();
            this.serviceController = ServiceController.GstServiceController();
            this.DataContext = viewModel;
        }
        private void Delete_Board(object sender, RoutedEventArgs e)
        {
            // Delete a new board with the name from the TextBox
            if (viewModel.BoardName != "")
            {
                // Delete a new board
                viewModel.DeleteBoard(user);
                ListBoardView listBoardView = new ListBoardView(user);
                listBoardView.Show();
                this.Close();
            }
            else
            {
                // Show an error message if the board name is empty
                MessageBox.Show("Please enter a board name", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
