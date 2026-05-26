using IntroSE.Kanban.Frontend.Model;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace IntroSE.Kanban.Frontend.ViewModel
{
    internal class ListBoardViewModel : Notifiable
    {
        internal UserModel userModel;
        internal List<BoardModel> Boards { get; set; }

        public ListBoardViewModel(UserModel userModel, ServiceController controller) : base(controller)
        {
            this.userModel = userModel;
            Boards = new List<BoardModel>();
            
        }
        internal List<BoardModel> GetBoardList(UserModel user)
        {
            List<BoardModel> boards = controller.GetBoardList(user);
            return boards;
        }

            internal void Logout()
        {
            controller.Logout(userModel.Email);
        }
        private string errorMessage;
        
        public string ErrorMessage
        {
            get => errorMessage;
            set
            {
                errorMessage = value;
                NotifyPropertyChanged(nameof(ErrorMessage));
            }
        }
    }
}