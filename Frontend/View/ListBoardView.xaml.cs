using IntroSE.Kanban.Frontend.Model;
using Frontend.ViewModel;
using System.Windows;
using System.Windows.Controls;
using Frontend.ViewModel;


namespace Frontend.View
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    internal partial class ListBoardView : Window
    {
        
        internal ListBoardViewModel listBoardViewModel;
        internal UserModel userModel;
        public ListBoardView(UserModel userModel)
        {
            InitializeComponent();



            this.userModel = userModel;
            this.listBoardViewModel= new ListBoardViewModel(userModel,ServiceController.GstServiceController());
            this.DataContext = listBoardViewModel;
        }
        public void Logout_Click(object sender, RoutedEventArgs e)
        {
            listBoardViewModel.Logout();
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
        public void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Check if an item is selected
            if (MyListBox.SelectedItem is BoardModel selectedBoard)
            {
                // Open BoardView for the selected board
                BoardView boardView = new BoardView(this.userModel, selectedBoard);
                boardView.Show();
                this.Close(); // Close the ListBoardView if needed
            }
        }

        private void Create_OnClick(object sender, RoutedEventArgs e)
        {
            AddBoardView addBoardPage = new AddBoardView(userModel);
            addBoardPage.Show();
            this.Close();
        }


        private void Delete_OnClickClick(object sender, RoutedEventArgs e)
        {
            DeleteView addBoardPage = new DeleteView(userModel);
            addBoardPage.Show();
            this.Close();

        }
    }
}
