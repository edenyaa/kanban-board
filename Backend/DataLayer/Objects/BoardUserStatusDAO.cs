using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataLayer.Controllers;

namespace IntroSE.Kanban.Backend.DataLayer.Objects
{
    internal class BoardUserStatusDao : DataObj<BoardUserStatusDao>
    {
        private string email;

        internal string Email
        {
            get=>email;
            set
            {
                if (IsPersist)
                {
                    controller.Update(email, boardId, ColumnEmail, value);
                }
                email = value;

            }
        }

        internal int boardId;
        private string status;

        internal string Status
        {
            get=>status;
            set
            {
                if (IsPersist)
                {
                    controller.Update(email, boardId, ColumnStatus, value);
                }
                status = value;

            }
        }

        internal const string ColumnEmail = "Email";
        internal const string ColumnBoardId = "BoardId";
        internal const string ColumnStatus = "Status";
        internal BoardUserStatusDao(string email, int boardId, string status):base(new BoardUserController())
        {
            this.email = email;
            this.boardId = boardId;
            this.status = status;
        }
    }
}
