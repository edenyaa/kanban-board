using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Text.Json;

namespace BackEndTests
{
    internal class BoardTest
    {
        private string email = "tttt@walla.com";
        private string password = "Aa12352";
        public BoardService bs;
        public UserService us;
        public ServiceFactory sv;

        public BoardTest(ServiceFactory sv)
        {
            this.sv = sv;
            bs = sv.BS;
            us = sv.US;
            Register();

        }
        public void DeleteAll()
        {
            string res1 = sv.DeleteData();
            Response? res = JsonSerializer.Deserialize<Response>(res1);
            Console.WriteLine(res?.ErrorMessage == null ? "DeleteAll: Passed" : "DeleteAll: Failed");
        }
        public void Register()
        {
            
            Console.WriteLine(us.Register(email, password));
           
        }

        public void CreateBoard_SU()
        {
            Console.WriteLine("====================================;");
            string res = bs.CreateBoard("TestBoard", email);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "CreateBoard_SU: Passed" : "CreateBoard_SU: Failed");
            bs.DeleteBoard("TestBoard", email, email);
            Console.WriteLine("====================================;");
        }
        public void CreateBoard_Fail_notUser()
        {

            string res = bs.CreateBoard("TestBoard", "A@wa.");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "CreateBoardFail_notUser: Passed" : "CreateBoardFail_notUser: Failed");
            bs.DeleteBoard("TestBoard", email, email);
        }
        public void CreateBoard_fail()
        {

            string res = bs.CreateBoard("TestBoard", "");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "CreateBoard_fail: Passed" : "CreateBoard_fail: Failed");
            bs.DeleteBoard("TestBoard", email, email);
        }
        public void CreateBoard_fail_NotLogin()
        {

            us.Logout(email);
            string res = bs.CreateBoard("TestBoard", email);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "CreateBoard_fail: Passed" : "CreateBoard_fail: Failed");
            bs.DeleteBoard("TestBoard", email, email);
            us.Login(email, password);

        }
        /// <summary>
        /// ///////////////////////////////////////////////////////////
        /// </summary>
        public void RemoveBoard_SU()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.DeleteBoard("TestBoard", email, email);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "RemoveBoard_SU: Passed" : "RemoveBoard_SU: Failed");
            bs.DeleteBoard("TestBoard", email, email);
        }
        public void RemoveBoard_fail()
        {

            bs.CreateBoard("TestBoard", email);
            string res = bs.DeleteBoard("TestBoard", email, "");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "RemoveBoard_fail: Passed" : "RemoveBoard_fail: Failed");
            bs.DeleteBoard("TestBoard", email, email);
        }
        public void RemoveBoard_fail_NotLogin()
        {

            bs.CreateBoard("TestBoard", email);
            us.Logout(email);
            string res = bs.DeleteBoard("TestBoard", email, email);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "RemoveBoardFail_NotLogin: Passed" : "RemoveBoardFail_NotLogin: Failed");
            bs.DeleteBoard("TestBoard", email, email);
            us.Login(email, password);
        }
        public void RemoveBoard_fail_NotUser()
        {

            bs.CreateBoard("TestBoard", email);
            string res = bs.DeleteBoard("TestBoard "+"m", email, email);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "RemoveBoard_fail_NotUser: Passed" : "RemoveBoard_fail_NotUser: Failed");
            bs.DeleteBoard("TestBoard", email, email);
        }
        public void RemoveBoard_fail_NotOwner_exist()
        {

            bs.CreateBoard("TestBoard", email);
            string res = bs.DeleteBoard("TestBoard " + "m", email, "notUser@walla.com");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "RemoveBoard_fail_NotUser: Passed" : "RemoveBoard_fail_NotUser: Failed");
            bs.DeleteBoard("TestBoard", email, email);
        }
        public void RemoveBoard_fail_NotOwner_butExists()
        {
            us.Register("otherUser@walla.com", "A1233be");
            bs.CreateBoard("TestBoard", email);
            string res = bs.DeleteBoard("TestBoard " + "m", email, "otherUser@walla.com");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "RemoveBoard_fail_NotUser: Passed" : "RemoveBoard_fail_NotUser: Failed");
            bs.DeleteBoard("TestBoard", email, email);
        }
        public void EditBoard_SU()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.EditBoardName("TestBoard123", "TestBoard", email);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "EditBoard_SU: Passed" : "EditBoard_SU: Failed");
            bs.DeleteBoard("TestBoard2", email, email);
        }
        public void EditBoard_fail()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.EditBoardName("TestBoard", "TestBoard", "");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "EditBoard_fail: Passed" : "EditBoard_fail: Failed");
            bs.DeleteBoard("TestBoard", email, email);
        }
        public void EditBoard_fail_NotLogin()
        {
            CreateBoard_SU();
            us.Logout("TestBoard");
            string res = bs.EditBoardName("TestBoard", "TestBoard", email);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "EditBoard_fail_NotLogin: Passed" : "EditBoard_fail_NotLogin: Failed");
            bs.DeleteBoard("TestBoard", email, email);
            us.Login(email, password);
        }
        public void EditBoard_fail_NotUser()
        {
            bs.CreateBoard("TestBoard", email);

            string res = bs.EditBoardName("TestBoard"+"m", "TestBoard", email+"m");
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "EditBoard_fail_NotUser: Passed" : "EditBoard_fail_NotUser: Failed");
            bs.DeleteBoard("TestBoard", email, email);
        }
        public void EditBoard_fail_NotBoard()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.EditBoardName("TestBoard", "board1m", email);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "EditBoard_fail_NotBoard: Passed" : "EditBoard_fail_NotBoard: Failed");
            bs.DeleteBoard("TestBoard", email, email);
        }
        // 0- backlog 1- in progress 2- done
        public void GetColumn_SU()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.GetColumn(email, "TestBoard", 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "GetColumn_SU: Passed" : "GetColumn_SU: Failed");

        }
        public void GetColumn_SU2()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.GetColumn(email, "TestBoard", 1);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "GetColumn_SU: Passed" : "GetColumn_SU: Failed");
        }
        public void GetColumn_SU3()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.GetColumn(email, "TestBoard", 2);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "GetColumn_SU: Passed" : "GetColumn_SU: Failed");
        }
        public void GetColumn_fail()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.GetColumn(email, "TestBoard", 3);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumn_fail: Passed" : "GetColumn_fail: Failed");
        }
        public void GetColumn_fail_NotLogin()
        {
            bs.CreateBoard("TestBoard", email);
            us.Logout(email);
            string res = bs.GetColumn(email, "TestBoard", 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumn_fail: Passed" : "GetColumn_fail: Failed");
            us.Login(email, password);
        }
        public void GetColumn_fail_NotBoard()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.GetColumn(email, "board1m", 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumn_fail: Passed" : "GetColumn_fail: Failed");
        }
        /// <summary>
        /// ///////////////////////////////////////////////////
        /// </summary>
        public void LimitColumn_SU()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.LimitColumn(email, "TestBoard", 0, 5);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "LimitColumn_SU: Passed" : "LimitColumn_SU: Failed");
        }
        public void LimitColumn_fail()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.LimitColumn(email, "TestBoard", 0, -1);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "LimitColumn_fail: Passed" : "LimitColumn_fail: Failed");
        }
        public void LimitColumn_fail_NotLogin()
        {
            bs.CreateBoard("TestBoard", email);
            us.Logout(email);
            string res = bs.LimitColumn(email, "TestBoard", 0, 5);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "LimitColumn_fail_NotLogin: Passed" : "LimitColumn_fail_NotLogin: Failed");
            us.Login(email, password);
        }
        public void LimitColumn_fail_NotBoard()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.LimitColumn(email, "board1m", 0, 5);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "LimitColumn_fail_NotBoard: Passed" : "LimitColumn_fail_NotBoard: Failed");
        }
        public void LimitColumn_fail_NotColumn()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.LimitColumn(email, "TestBoard", 3, 5);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "LimitColumn_fail_NotColumn: Passed" : "LimitColumn_fail_NotColumn: Failed");
        }
        /// <summary>
        /// //////////////////////////////////////////////////////
        /// </summary>
        public void GetColumnLimit()
        {
            bs.CreateBoard("TestBoard", email);
            bs.LimitColumn(email, "TestBoard", 0, 5); //limit column 0 to 5
            string res = bs.GetColumn(email, "TestBoard", 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "GetColumnLimit: Passed" : "GetColumnLimit: Failed");
        }
        public void GetColumnLimit_fail()//not sure if return -1 is good?
        {
            bs.CreateBoard("TestBoard", email);
            bs.LimitColumn(email, "TestBoard", 0, 5); ;//limit column 0 to 5
            string res = bs.GetColumn(email, "TestBoard", 1);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "GetColumnLimit_fail: Passed" : "GetColumnLimit_fail: Failed");
        }
        public void GetColumnLimit_fail_NotLogin()
        {
            bs.CreateBoard("TestBoard", email);
            bs.LimitColumn(email, "TestBoard", 0, 5); ;//limit column 0 to 5
            us.Logout(email);
            string res = bs.GetColumn(email, "TestBoard", 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumnLimit_fail_NotLogin: Passed" : "GetColumnLimit_fail_NotLogin: Failed");
            us.Login(email, password);
        }
        public void GetColumnLimit_fail_NotUser()
        {
            bs.CreateBoard("TestBoard", email);
            bs.LimitColumn(email, "TestBoard", 0, 5); ;//limit column 0 to 5
            string res = bs.GetColumn(email+"m", "TestBoard", 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumnLimit_fail_NotUser: Passed" : "GetColumnLimit_fail_NotUser: Failed");
        }
        public void GetColumnLimit_fail_NotBoard()
        {
            bs.CreateBoard("TestBoard", email); ;
            bs.LimitColumn(email, "TestBoard", 0, 5); ;//limit column 0 to 5
            string res = bs.GetColumn(email, "board1m", 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumnLimit_fail_NotBoard: Passed" : "GetColumnLimit_fail_NotBoard: Failed");
        }
        public void GetColumnLimit_fail_NotColumn()
        {
            bs.CreateBoard("TestBoard", email);
            bs.LimitColumn(email, "TestBoard", 0, 5); ;//limit column 0 to 5
            string res = bs.GetColumn(email, "TestBoard", 3);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumnLimit_fail_NotColumn: Passed" : "GetColumnLimit_fail_NotColumn: Failed");
        }
        /// <summary>
        /// //////////////////////////////////////////////////////
        /// </summary>
        public void GetColumnName()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.GetColumnName(email, "TestBoard", 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage == null ? "GetColumnName: Passed" : "GetColumnName: Failed");
        }
        public void GetColumnName_fail()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.GetColumnName(email, "TestBoard", 3);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumnName_fail: Passed" : "GetColumnName_fail: Failed");
        }
        public void GetColumnName_fail_NotLogin()
        {
            bs.CreateBoard("TestBoard", email);
            us.Logout(email);
            string res = bs.GetColumnName(email, "TestBoard", 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumnName_fail_NotLogin: Passed" : "GetColumnName_fail_NotLogin: Failed");
            us.Login(email, password);
        }
        public void GetColumnName_fail_NotBoard()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.GetColumnName(email, "board1m", 0);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumnName_fail_NotBoard: Passed" : "GetColumnName_fail_NotBoard: Failed");
        }
        public void GetColumnName_fail_NotColumn()
        {
            bs.CreateBoard("TestBoard", email);
            string res = bs.GetColumnName(email, "TestBoard", 3);
            Response? res1 = JsonSerializer.Deserialize<Response>(res);
            Console.WriteLine(res1?.ErrorMessage != null ? "GetColumnName_fail_NotColumn: Passed" : "GetColumnName_fail_NotColumn: Failed");
        }
        // LeaveBoard Tests is needed
        public void LeaveBoard_fail_NonExistentBoard()
        {
            // Attempt to leave a board that does not exist
            int nonExistentBoardId = 0; // Assuming board IDs start from 1 or higher
            string res = bs.LeaveBoard(email, nonExistentBoardId);
            Response? jsonResponse = JsonSerializer.Deserialize<Response>(res);
            if (jsonResponse?.ErrorMessage != null)
            {
                Console.WriteLine("LeaveBoard_fail_NonExistentBoard: Passed");
            }
            else
            {
                Console.WriteLine("LeaveBoard_fail_NonExistentBoard: Failed");
            }
        }

        public void LeaveBoard_fail_NonMember()
        {
            // Create a board successfully
            string createRes = bs.CreateBoard("TestBoard1", email);
            Response? createResponse = JsonSerializer.Deserialize<Response>(createRes);
            int boardId = createResponse?.ReturnValue != null ? JsonSerializer.Deserialize<int>((JsonElement)createResponse.ReturnValue)! : 0;

            // Attempt to leave the board as a non-member
            string nonMemberEmail = "nonmember@example.com";
            string res = bs.LeaveBoard(nonMemberEmail, boardId);
            Response? jsonResponse = JsonSerializer.Deserialize<Response>(res);
            if (jsonResponse?.ErrorMessage != null)
            {
                Console.WriteLine("LeaveBoard_fail_NonMember: Passed");
            }
            else
            {
                Console.WriteLine("LeaveBoard_fail_NonMember: Failed");
            }

            // Clean up by deleting the board
            string deleteRes = bs.DeleteBoard("TestBoard1", email, email);
            Response? deleteResponse = JsonSerializer.Deserialize<Response>(deleteRes);
            if (deleteResponse?.ErrorMessage != null)
            {
                Console.WriteLine($"Failed to delete board: {deleteResponse.ErrorMessage}");
            }
            else
            {
                Console.WriteLine("Board deleted successfully.");
            }
        }

        public void LeaveBoard_fail_NotLoggedIn()
        {
            // Create a board successfully
            string createRes = bs.CreateBoard("TestBoard2", email);
            Response? createResponse = JsonSerializer.Deserialize<Response>(createRes);
            int boardId = createResponse?.ReturnValue != null ? JsonSerializer.Deserialize<int>((JsonElement)createResponse.ReturnValue)! : 0;

            // Logout the user
            us.Logout(email);

            // Attempt to leave the board while logged out
            string res = bs.LeaveBoard(email, boardId);
            Response? jsonResponse = JsonSerializer.Deserialize<Response>(res);
            if (jsonResponse?.ErrorMessage != null)
            {
                Console.WriteLine("LeaveBoard_fail_NotLoggedIn: Passed");
            }
            else
            {
                Console.WriteLine("LeaveBoard_fail_NotLoggedIn: Failed");
            }

            // Login back to continue with other tests
            us.Login(email, password);

            // Clean up by deleting the board
            string deleteRes = bs.DeleteBoard("TestBoard2", email, email);
            Response? deleteResponse = JsonSerializer.Deserialize<Response>(deleteRes);
            if (deleteResponse?.ErrorMessage != null)
            {
                Console.WriteLine($"Failed to delete board: {deleteResponse.ErrorMessage}");
            }
            else
            {
                Console.WriteLine("Board deleted successfully.");
            }
        }




        public void RunAllTests()
        {
            Console.WriteLine("--------------------------Board Testing:--------------------------------");
            DeleteAll();
            CreateBoard_SU();
            CreateBoard_Fail_notUser();
            CreateBoard_fail();
            CreateBoard_fail_NotLogin();
            RemoveBoard_SU();
            RemoveBoard_fail();
            RemoveBoard_fail_NotLogin();
            RemoveBoard_fail_NotUser();
            EditBoard_SU();
            EditBoard_fail();
            EditBoard_fail_NotLogin();
            EditBoard_fail_NotUser();
            EditBoard_fail_NotBoard();
            GetColumn_SU();
            GetColumn_SU2();
            GetColumn_SU3();
            GetColumn_fail();
            GetColumn_fail_NotLogin();
            GetColumn_fail_NotBoard();
            LimitColumn_SU();
            LimitColumn_fail();
            LimitColumn_fail_NotLogin();
            LimitColumn_fail_NotBoard();
            LimitColumn_fail_NotColumn();
            GetColumnLimit();
            GetColumnLimit_fail();
            GetColumnLimit_fail_NotLogin();
            GetColumnLimit_fail_NotUser();
            GetColumnLimit_fail_NotBoard();
            GetColumnLimit_fail_NotColumn();
            GetColumnName();
            GetColumnName_fail();
            GetColumnName_fail_NotLogin();
            GetColumnName_fail_NotBoard();
            GetColumnName_fail_NotColumn();
            LeaveBoard_fail_NonExistentBoard();
            LeaveBoard_fail_NonMember();
            LeaveBoard_fail_NotLoggedIn();
        }
    }


}
