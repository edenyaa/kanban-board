using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer;
using IntroSE.Kanban.Backend.DataLayer.Controllers;

namespace IntroSE.Kanban.Backend.DataLayer.Objects
{
    internal class BoardDao : DataObj<BoardDao>
    {

        internal List<string> BoardUser;

        internal int boardId { get; }


        private  string boardName;
        internal string BoardName
        {
            get => boardName;
            set
            {
                boardName = value;
                if (IsPersist)
                { 
                    this.controller.Update(boardId, BoardNameColumn, BoardName);
                }
               
            }
        }

        private  string  boardOwner;
        internal string BoardOwner
        {
            get => boardOwner;
            set
            {
                if (IsPersist)
                {
                    
                    controller.Update(boardId, BoardOwnerColumn, value);
                }
                boardOwner=value;
            }
        }
        



        //// Column of the board
        internal TaskController taskController=new TaskController();
        internal const  string BoardNameColumn = "BoardName";
        internal const string BoardOwnerColumn = "BoardOwner";
        internal const string BoardIdColumn = "BoardId";
        private BoardUserController boardUserController;


        internal BoardDao(int boardId, string boardName, string boardOwner):base(new BoardController())
        {
            this.boardId = boardId;
            this.boardName = boardName;
            this.boardOwner = boardOwner;
            this.BoardUser = new List<string>();
            this.BoardUser.Add(boardOwner);
            this.boardUserController = new BoardUserController();
        }
        /// <summary>
        /// Removes a user from the board.
        /// </summary>
        /// <param name="email">The email of the user to remove from the board.</param>
        /// <returns>True if the user was successfully removed from the board; otherwise, false.</returns>
        internal bool LeaveBoard(string email)
        {
            if (boardUserController.DeleteBoardUser(email, this.boardId))
            {
                BoardUser.Remove(email);
                return true;
            }
            return false;
        }
        /// <summary>
        /// Adds a user to the board as a member.
        /// </summary>
        /// <param name="email">The email of the user to add to the board.</param>
        /// <returns>True if the user was successfully added to the board; otherwise, false.</returns>
        internal bool JoinBoard(string email)
        {
            if (boardUserController.Insert(new BoardUserStatusDao(email, this.boardId, "Member")))
            {
                BoardUser.Add(email);
                return true;
            }
            return false;
        }
    }
}
