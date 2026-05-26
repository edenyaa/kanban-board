using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Media;

namespace IntroSE.Kanban.Frontend.Model
{
    public class ServiceController
    {
        private ServiceFactory serviceFactory;
        internal BoardService bs;
        internal UserService us;
        internal TaskService ts;
        internal static ServiceController sv;
        

        private ServiceController(ServiceFactory factory)
        {
            this.serviceFactory = factory;
            bs = serviceFactory.BS;
            us = serviceFactory.US;
            ts = serviceFactory.TS;
            LoadInitialData();
            sv = this;
        }

        internal static ServiceController GstServiceController()
        {
            if(sv == null)
            {
                sv = new ServiceController();
            }
            return sv;
        }
       

        private ServiceController() : this(new ServiceFactory())
        {

        }
        public void ResetDb()
        {
            var response = JsonSerializer.Deserialize<Response>(serviceFactory.DeleteData());
            if (!string.IsNullOrEmpty(response.ErrorMessage)) // Check for error message
            {
                throw new Exception(response.ErrorMessage);
            }
        }

        internal UserModel GetUser(string email,string password)
        {
            return new UserModel(this, email);
        }
        private void LoadInitialData()
        {
            var response = JsonSerializer.Deserialize<Response>(serviceFactory.LoadData());
            if (!string.IsNullOrEmpty(response.ErrorMessage)) // Check for error message
            {
                throw new Exception(response.ErrorMessage);
            }
        }
        private string findBoardOwner(string boardName,string member)

        {
            var boards=GetBoardList(new UserModel(this, member));
            foreach (var board in boards)
            {
                if (board.Name == boardName)
                {
                    return board.boardOwner;
                }
                
            }
            return "";
            
        }
        internal void DeleteBoard(string email, string boardName)
        {
            string owner = findBoardOwner(boardName, email);
            if (string.IsNullOrEmpty(owner))
            {
                throw new Exception("the current board was not found");
            }
            var response = JsonSerializer.Deserialize<Response>(bs.DeleteBoard(boardName, owner,email));
            if (!string.IsNullOrEmpty(response.ErrorMessage)) // Check for error message
            {
                throw new Exception(response.ErrorMessage);
            }
        }
        internal UserModel Login(string email, string password)
        {
            var response = JsonSerializer.Deserialize<Response>(us.Login(email, password));
            if (!string.IsNullOrEmpty(response.ErrorMessage)) // Check for error message
            {
                throw new Exception(response.ErrorMessage);
            }
            return new UserModel(this, email);
        }

        internal void Register(string username, string password)
        {
            var response = JsonSerializer.Deserialize<Response>(us.Register(username, password));
            if (!string.IsNullOrEmpty(response.ErrorMessage)) // Check for error message
            {
                throw new Exception(response.ErrorMessage);
            }
        }

        internal void Logout(string email)
        {
            var response = JsonSerializer.Deserialize<Response>(us.Logout(email));
            if (!string.IsNullOrEmpty(response.ErrorMessage)) // Check for error message
            {
                throw new Exception(response.ErrorMessage);
            }
        }
        internal void CreateBoard(string email, string boardName)
        {
            var response = JsonSerializer.Deserialize<Response>(bs.CreateBoard(boardName, email));
            if (!string.IsNullOrEmpty(response.ErrorMessage)) // Check for error message
            {
                throw new Exception(response.ErrorMessage);
            }
        }
        internal List<BoardModel> GetBoardList(UserModel user)
        {
            var response = JsonSerializer.Deserialize<Response>(bs.GetUserBoards(user.Email));
            if (!string.IsNullOrEmpty(response.ErrorMessage)) // Check for error message
            {
                throw new Exception(response.ErrorMessage);
            }

            var ids = JsonSerializer.Deserialize<int[]>((JsonElement)response.ReturnValue);
            var boards = new List<BoardModel>();

            if (ids == null)
            {
                return boards;
            }

            foreach (var id in ids)
            {
                var boardResponseOwner = JsonSerializer.Deserialize<Response>(bs.GetBoardOwner(id));
                
                
                var boardResponse = JsonSerializer.Deserialize<Response>(bs.GetBoardName(id));
                
                if (!string.IsNullOrEmpty(boardResponse.ErrorMessage)) // Check for error message
                {
                    throw new Exception(boardResponse.ErrorMessage);
                }
                var responseMembers = JsonSerializer.Deserialize<Response>(bs.GetBoardMembers(id));
                if (!string.IsNullOrEmpty(responseMembers.ErrorMessage)) // Check for error message
                {
                    throw new Exception(responseMembers.ErrorMessage);
                }
                if(!string.IsNullOrEmpty(boardResponseOwner.ErrorMessage)) // Check for error message
                {
                    throw new Exception(boardResponseOwner.ErrorMessage);
                }
                var members = JsonSerializer.Deserialize<string[]>((JsonElement)responseMembers.ReturnValue);
                var owner = JsonSerializer.Deserialize<string>(((JsonElement)boardResponseOwner.ReturnValue));
                var name = JsonSerializer.Deserialize<string>((JsonElement)boardResponse.ReturnValue);
               
                if (name == null)
                {
                    throw new Exception("Failed to get board name");
                }

                if (owner==null)
                {
                    throw new Exception("Failed to get board owner");
                }
                if(members==null)
                {
                    throw new Exception("Failed to get board members");
                }
                var boardResponseColumn0 = JsonSerializer.Deserialize<Response>(bs.GetColumnLimit(name, owner, 0));
                var boardResponseColumn1 = JsonSerializer.Deserialize<Response>(bs.GetColumnLimit(name, owner, 1));
                var boardResponseColumn2 = JsonSerializer.Deserialize<Response>(bs.GetColumnLimit(name, owner, 2));
                if(boardResponseColumn0 == null)
                {
                    throw new Exception("Failed to get column 0 limit");
                }
                if (boardResponseColumn1 == null)
                {
                    throw new Exception("Failed to get column 1 limit");
                }
                if (boardResponseColumn2 == null)
                {
                    throw new Exception("Failed to get column 2 limit");
                }

                var limitColumn0 = JsonSerializer.Deserialize<int>((JsonElement)boardResponseColumn0.ReturnValue);
                var limitColumn1 = JsonSerializer.Deserialize<int>((JsonElement)boardResponseColumn1.ReturnValue);
                var limitColumn2 = JsonSerializer.Deserialize<int>((JsonElement)boardResponseColumn2.ReturnValue);

                boards.Add(new BoardModel(this, user.Email, name,owner,members,limitColumn0,limitColumn1,limitColumn2));
            }

            return boards;
        }
    }
}