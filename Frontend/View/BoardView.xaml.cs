using Frontend.ViewModel;
using IntroSE.Kanban.Frontend.Model;
using System;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Controls;
using System.Security.Policy;
using Frontend.ViewModel;

namespace Frontend.View
{
    public partial class BoardView : Window
    {
        private BoardViewModel ViewModel;
        private UserModel userModel;

        internal BoardView(UserModel user, BoardModel board)
        {
            InitializeComponent();
            this.ViewModel = new BoardViewModel(board);
            userModel = user;
          
            InitializeTasks();
            DataContext = ViewModel;
        }
        

        private void InitializeTasks()
        {
            ViewModel.InitializeTaskColumns();
            BackLog.ItemsSource = ViewModel.BoardModel.Backlog;
            InProgress.ItemsSource = ViewModel.BoardModel.InProgress;
            Done.ItemsSource = ViewModel.BoardModel.Done;
            
        }

        private void OnBackClick(object sender, RoutedEventArgs e)
        {
            var boardListView = new ListBoardView(userModel);
            boardListView.Show();
            Close();
        }
    }
}
