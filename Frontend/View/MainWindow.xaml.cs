using Frontend.ViewModel;
using IntroSE.Kanban.Frontend.Model;
using Frontend.ViewModel;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainWindowViewModel ViewModel;
        public MainWindow()
        {
            InitializeComponent();
            this.ViewModel = new MainWindowViewModel(); // Initialize ViewModel
            
            this.DataContext = ViewModel; // Set DataContext
        }

        private void OpenListBoardView(UserModel user)
        {
            ListBoardView boardListView = new ListBoardView(user);
            boardListView.Show();
            this.Close();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            // Attempt login via the ViewModel
          UserModel user = ViewModel.Login();
          

            // Check if login was successful
            if (user != null)
            {
                try
                {
                    OpenListBoardView(user);
                }
                catch (Exception ex)
                {
                    // Handle any errors when opening the BoardListView
                    MessageBox.Show($"Error opening BoardListView: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                // Show error message from ViewModel if login was not successful
                MessageBox.Show(ViewModel.ErrorMessage, "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            bool status=ViewModel.Register();

            if (status)
            {
                UserModel user=ViewModel.getUserModel();
                OpenListBoardView(user);
                MessageBox.Show("Registeration successful", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Registeration failed", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PasswordBox_OnDataContextChanged(object sender, RoutedEventArgs e)
        {
           
                ViewModel.Password = ((PasswordBox)sender).Password;
            
        }
    }
}