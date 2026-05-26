using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using IntroSE.Kanban.Frontend.Model;

namespace Frontend.ViewModel
{
    internal class BoardViewModel : NotifiableBase
    {
        public ServiceController controller { get; set; }
        public BoardModel boardModel { get; set; }

        public string BoardName { get; set; }
        public string Owner { get; set; }
        private ObservableCollection<string> _membersList;
        public ObservableCollection<string> MembersList
        {
            get { return _membersList; }
            set
            {
                _membersList = value;
            }
        }
        public BoardViewModel(BoardModel boardModel)
        {
            this.boardModel = boardModel;
            this.controller = boardModel.controller;
            this.BoardName = boardModel.Name;
            this.Owner = boardModel.boardOwner;
            var membersList = boardModel.boardMembers.ToList();
            /*   ListView MembersList = new ListView();*/
            foreach (string member in membersList)
            {
                MembersList = new ObservableCollection<string>();
                MembersList.Add(member);
            }




        }
        public BoardModel BoardModel
        {
            get { return boardModel; }
            set
            {
                this.boardModel = value;
            }
        }

        public void InitializeTaskColumns()
        {
            try
            {
                // Fetch tasks for each column
                boardModel.LoadTasksForColumn(0);
                boardModel.LoadTasksForColumn(1);
                boardModel.LoadTasksForColumn(2);
            }
            catch
            {
                // Set default empty task lists if fetching fails
                boardModel.Backlog = new List<TaskModel>();
                boardModel.InProgress = new List<TaskModel>();
                boardModel.Done = new List<TaskModel>();
            }
        }

    }
}
