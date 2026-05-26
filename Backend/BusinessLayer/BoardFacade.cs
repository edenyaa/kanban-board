using IntroSE.Kanban.Backend.ServiceLayer;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataLayer.Controllers;
using IntroSE.Kanban.Backend.DataLayer.Objects;

namespace IntroSE.Kanban.Backend.BusinessLayer;

internal class BoardFacade
{
    private static readonly ILog logger =
        LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod()?.DeclaringType);

    private int TaskCounter { get; set; }
    private int boardIdCounter;
    internal Dictionary<string, Dictionary<string, BoardBL>> Boards;
    internal Dictionary<int, BoardBL> BoardsById;
    internal UserFacade Uf;
    internal BoardController Bc;


    internal BoardFacade(UserFacade uf)
    {
        TaskCounter = 0;
        boardIdCounter = 0;
        Uf = uf;
        Boards = new Dictionary<string, Dictionary<string, BoardBL>>();
        Bc = new BoardController();
        BoardsById = new Dictionary<int, BoardBL>();
    }

   


    ///////////////////////////////////////////////////////////Validations///////////////////////////////////////////////////////////
    /// <summary>
    /// check if the email is valid
    /// </summary>
    /// <param name="email">the email to check</param>
    /// <exception cref="BoardException">email not valid</exception>
    private void CheckEmailValid(string email)
    {
        if (email == null)
            throw new Exception("email not valid");
    }

    /// <summary>
    /// check null for board
    /// </summary>
    /// <param name="boardName">the board name to check</param>
    /// <exception cref="BoardException">board name can't be null</exception>
    private void CheckBoardNameNull(string boardName)
    {
        if (boardName == null) throw new Exception("board name can't be null");
    }

    /// <summary>
    /// this function check if the boardOwner is loged in
    /// </summary>
    /// <param name="u">boardOwner</param>
    /// <exception cref="BoardException"> </exception>
    private void CheckLogin(UserBL u)
    {
        if (!u.IsLoggedIn()) throw new Exception(" is not logged in");
    }

    /// <summary>
    /// see if boardOwner in my dictionary
    /// </summary>
    /// <param name="email">the relevant email of the boardOwner</param>
    /// <returns></returns>
    private bool CheckUserInDic(string email)
    {

        return Boards.ContainsKey(email);
    }

    /// <summary>
    /// Validates task details such as email, title, description, due date, assignee email, and board name.
    /// </summary>
    /// <param name="email">The email address of the user performing the validation.</param>
    /// <param name="title">The title of the task to validate.</param>
    /// <param name="description">The description of the task to validate.</param>
    /// <param name="dueDate">The due date of the task to validate.</param>
    /// <param name="emailAssignee">The email address of the assignee to validate.</param>
    /// <param name="boardName">The name of the board to validate.</param>
    /// <returns>True if the title and description are valid; otherwise, false.</returns>
    /// <exception cref="Exception">Thrown if email is null, boardName is null, user is not logged in, or board with the specified name does not exist.</exception>
    private bool ValidTask(string email, string title, string description, DateTime dueDate, string emailAssignee,
        string boardName)
    {
        if (email == null){return false;}
        if (title == null){return false;}
        if (description == null){return false;}
        if (emailAssignee == null){return false;}
        // Check if email is valid and throw exception if null
        CheckEmailValid(email);

        // Check if boardName is null and throw exception if null
        CheckBoardNameNull(boardName);

        // Retrieve user details and throw exception if user is not logged in
        var u = Uf.GetUser(email);
        CheckLogin(u);

        // Retrieve board details and throw exception if board with specified name does not exist
        var b = GetBoardBl(email, boardName);
        if (b == null) throw new Exception("There is no board with that name");

        // Check if title and description are valid based on specified criteria
        return (title.Length < 50) & (title != "") & (description.Length < 300);
    }

    ///////////////////////////////////////////////////////////Id maker///////////////////////////////////////////////////////////
    /// <summary>
    /// Generates a unique task ID and increments the task counter.
    /// </summary>
    /// <returns>The generated task ID.</returns>
    private int MakeTaskId()
    {
        var taskId = TaskCounter++;
        return taskId;
    }

    /////////////////////////////////////////////////////////// getters  ///////////////////////////////////////////////////////////

    /// <summary>
    /// this function get the board in the dictionary
    /// </summary>
    /// <param name="email">the email relevant to the board</param>
    /// <param name="boardName">the relevant board name</param>
    /// <returns></returns>
    /// <exception cref="BoardException"></exception>
    internal BoardBL GetBoardBl(string email, string boardName)
    {
        if(email == null || boardName == null)
        {
            throw new Exception("Invalid input");
        }
        CheckEmailValid(email);
        CheckBoardNameNull(boardName);

        if (Boards.ContainsKey(email))
        {
            var userBoards = Boards[email];
            if (userBoards.ContainsKey(boardName)) return userBoards[boardName];
        }

        return null;
    }
    internal string GetBoardOwner(int boardId)
    {
        var board=GetBoardBlById(boardId);
        if (board == null) return null;
        return board.BoardOwner;

    }

    /// <summary>
    /// Retrieves a board by its ID from the collection of boards.
    /// </summary>
    /// <param name="boardId">The ID of the board to retrieve.</param>
    /// <returns>The board instance associated with the specified ID.</returns>
    /// <exception cref="Exception">Thrown if the board with the specified ID is not found.</exception>
    internal BoardBL GetBoardBlById(int boardId)
    {
        foreach (var item in BoardsById)
            if (item.Key == boardId)
                return item.Value;
        throw new Exception("Board was not Found");
    }

    /// <summary>
    /// Retrieves the name of a board by its ID.
    /// </summary>
    /// <param name="boardId">The ID of the board to retrieve the name for.</param>
    /// <returns>The name of the board associated with the specified ID.</returns>
    /// <exception cref="Exception">Thrown if the board with the specified ID is not found.</exception>
    internal string GetBoardNameByID(int boardId)
    {
        var board = GetBoardBlById(boardId);
        if (board != null) return board.BoardName;
        throw new Exception("Board was not found");
    }

    /// <summary>
    /// Retrieves a list of all board instances from the collection of boards.
    /// </summary>
    /// <returns>A list containing all board instances.</returns>
    private List<BoardBL> GetAllBoardBl()
    {
        
        var allBoards = new List<BoardBL>();

        // Iterate through the collection of boards
        foreach (var item in Boards)
        foreach (var board in item.Value)
            // Add the board to the list if it's not already included
            if (!allBoards.Contains(board.Value))
                allBoards.Add(board.Value);

        return allBoards;
    }

    /// <summary>
    /// Retrieves IDs of all boards associated with a user identified by email.
    /// </summary>
    /// <param name="email">The email address of the user.</param>
    /// <returns>A list of board IDs associated with the user.</returns>
    /// <exception cref="Exception">Thrown if the email is invalid or if the user is not logged in.</exception>
    internal List<int> GetAllUserBoardsId(string email)
    {
        if(email == null) throw new Exception("Invalid email");
        // Validate email and check login status
        CheckEmailValid(email);
        Uf.IsLoggedIn(email);

        // Retrieve all boards
        var allBoards = GetAllBoardBl();
        var boardsId = new List<int>();

        // Iterate through each board to check ownership or membership
        foreach (var board in allBoards)
        {
            if (board.BoardOwner.ToLower() == email.ToLower() || board.IsBoardUser(email))
            {
                boardsId.Add(board.BoardId);
            }
        }

        return boardsId;
    }

    /// <summary>
    /// Retrieves the limit of a column within a specified board.
    /// </summary>
    /// <param name="boardName">The name of the board.</param>
    /// <param name="email">The email address of the user.</param>
    /// <param name="columnOrdinal">The index of the column to retrieve the limit for.</param>
    /// <returns>The limit of the specified column.</returns>
    /// <exception cref="Exception">Thrown if the board is not found, or if the user is not logged in.</exception>
    internal int GetColumnLimit(string boardName, string email, int columnOrdinal)
    {
        if (boardName == null || email == null || columnOrdinal < 0)
        {
            throw new Exception("Invalid Input");
        }
        if(columnOrdinal%1!=0)
        {
            logger.Error("Column ordinal must be an integer");
            throw new Exception("Column ordinal must be an integer");
        }
        // Retrieve the board based on board name and user email
        var board = GetBoardBl(email, boardName);
        if (board == null)
        {
            logger.Error("Failed to get column limit because board not found");
            throw new Exception("Failed to get column limit because board not found");
        }

        // Check if the user is logged in
        Uf.IsLoggedIn(email);

        // Return the limit of the specified column
        return board.GetColumnLimit(columnOrdinal);
    }

    /// <summary>
    /// Retrieves the name of a specified column from the specified board.
    /// </summary>
    /// <param name="email">The email of the user requesting the column name.</param>
    /// <param name="boardName">The name of the board.</param>
    /// <param name="columnOrdinal">The zero-based index of the column.</param>
    /// <returns>The name of the specified column.</returns>
    /// <exception cref="Exception">Thrown when the board is not found or the user is not logged in.</exception>
    internal string GetColumnName(string email, string boardName, int columnOrdinal)
    {
        if(columnOrdinal%1 !=0)
        {
            logger.Error("Column ordinal must be an integer");
            throw new Exception("Column ordinal must be an integer");
        }
        if (email == null || boardName == null || columnOrdinal < 0)
        {
            throw new Exception("Invalid input");
        }
        var board = GetBoardBl(email, boardName);
        if (board == null)
        {
            logger.Error("Failed to get column name because board not found");
            throw new Exception("Failed to get column name because board not found");
        }

        Uf.IsLoggedIn(email);
        return board.GetColumnName(columnOrdinal);
    }

    /// <summary>
    /// Retrieves the column object for a specified column in the specified board.
    /// </summary>
    /// <param name="email">The email of the user adding the task.</param>
    /// <param name="title">The title of the task.</param>
    /// <param name="description">The description of the task.</param>
    /// <param name="dueDate">The due date of the task.</param>
    /// <param name="emailAssignee">The email of the user to whom the task is assigned.</param>
    /// <param name="boardName">The name of the board to which the task is added.</param>
    /// <returns>The created <see cref="TaskBL"/> object.</returns>
    /// <exception cref="Exception">
    /// Thrown when the email is invalid, the board name is null, the user is not logged in, 
    /// or the board does not exist.
    /// </exception>
    internal TaskBL AddTask(string email, string title, string description, DateTime dueDate, string boardName)
    {
        if(email==null || title==null || description==null || boardName==null)
        {
            throw new Exception("Invalid input");
        }
        if (ValidTask(email, title, description, dueDate, boardName))
        {
            var b = GetBoardBl(email, boardName);
            Uf.IsLoggedIn(email);
            var task = b.AddTask( email, title, description, dueDate);
            return task;
        }

        throw new Exception("Invalid task details");
    }


    /// <param name="email">The email of the user requesting the column.</param>
    /// <param name="boardName">The name of the board.</param>
    /// <param name="columnOrdinal">The zero-based index of the column.</param>
    /// <returns>The <see cref="Column"/> object for the specified column.</returns>
    /// <exception cref="Exception">Thrown when the board is not found or the user is not logged in.</exception>
    internal Column GetColumn(string email, string boardName, int columnOrdinal)
    {
        if(email== null || boardName == null || columnOrdinal < 0)
        {
            throw new Exception("Invalid input");
        }
        var board = GetBoardBl(email, boardName);
        if (board == null)
        {
            logger.Error("Failed to get column beacuse board not found");
            throw new Exception("Failed to get column beacuse board not found");
        }

        Uf.IsLoggedIn(email);
        return board.GetColumn(columnOrdinal);
    }


    /// <summary>
    /// Validates task details such as email, title, description, due date, and board name.
    /// </summary>
    /// <param name="email">The email address of the user performing the validation.</param>
    /// <param name="title">The title of the task to validate.</param>
    /// <param name="description">The description of the task to validate.</param>
    /// <param name="dueDate">The due date of the task to validate.</param>
    /// <param name="boardName">The name of the board to validate.</param>
    /// <returns>True if the title and description are valid; otherwise, false.</returns>
    /// <exception cref="Exception">Thrown if email is null, boardName is null, user is not logged in, or board with the specified name does not exist.</exception>
    private bool ValidTask(string email, string title, string description, DateTime dueDate, string boardName)
    {
        // Check if email is valid and throw exception if null
        if (title == null) return false;
        if (description == null) return false;
      

        // Check if email is valid and throw exception if null
        CheckEmailValid(email);

        // Check if boardName is null and throw exception if null
        CheckBoardNameNull(boardName);

        // Retrieve user details and throw exception if user is not logged in
        var u = Uf.GetUser(email);
        CheckLogin(u);

        // Retrieve board details and throw exception if board with specified name does not exist
        var b = GetBoardBl(email, boardName);
        if (b == null) throw new Exception("There is no board with that name");

        // Check if title and description are valid based on specified criteria
        return (title.Length < 50) & (title != "") & (description.Length < 300);
    }

    /// <summary>
    /// Retrieves a list of in-progress tasks assigned to the specified email across all boards.
    /// </summary>
    /// <param name="email">The email of the assignee to filter tasks by.</param>
    /// <returns>A list of <see cref="TaskBL"/> objects that are in progress and assigned to the specified email.</returns>
    /// <exception cref="Exception">Thrown when the user is not logged in.</exception>
    internal List<TaskBL> InProgressTasks(string email)

    {
        if (email == null) throw new Exception("email is null");
        var inProgressTasks = new List<TaskBL>();
        Uf.IsLoggedIn(email);
        var boardsList = GetAllBoardBl();
        foreach (var board in boardsList)
            //check if the user is the owner of the board
            if (board.BoardOwner == email || board.IsBoardUser(email))
                inProgressTasks.AddRange(board.InProgressTasks(email));
        return inProgressTasks;
    }

    ////////////////////////////////////////////////////////Setters////////////////////////////////////////////////////////////////

    /// <summary>
    /// this function changed the name of the board
    /// </summary>
    /// <param name="newBoardName"></param>
    /// <param name="oldBoardName"></param>  
    /// <param name="email"></param>
    /// <exception cref="Exception"></exception>
    internal void EditBoardName(string newBoardName, string oldBoardName, string email)
    {
        CheckEmailValid(email);
        CheckBoardNameNull(oldBoardName);
        CheckBoardNameNull(newBoardName);
        var u = Uf.GetUser(email);
        CheckLogin(u);

        if (!Boards.ContainsKey(email)) throw new Exception("No boards found for this user.");

        var userBoards = Boards[email];

        if (!userBoards.ContainsKey(oldBoardName)) //check if a board with the old name exists
            throw new Exception("No board with the given old name exists.");

        if (userBoards.ContainsKey(newBoardName)) //check if a board with the new name already exists
            throw new Exception("A board with the new name already exists.");

        var board = userBoards[oldBoardName]; //get the board with the old name

        if (board.BoardOwner != email) //check if the user is the owner of the board
            throw new Exception("You are not the owner of this board you can not delete the board");

        userBoards.Remove(oldBoardName); //remove the board with the old name
        userBoards.Add(newBoardName, board); //add the board with the new name
        board.EditBoard(newBoardName);
    }

    /// <summary>
    /// Changes the status of a task within a specified board.
    /// </summary>
    /// <param name="TaskId">The ID of the task to change status.</param>
    /// <param name="email">The email of the user requesting the status change.</param>
    /// <param name="boardName">The name of the board containing the task.</param>
    /// <returns>The task with the updated status.</returns>
    /// <exception cref="Exception">Thrown when the board or task is not found.</exception>
    internal TaskBL ChangeStatus(string email, string boardName, int columnOrdinal, int TaskId)
    {
        var boards = BoardsWithMember(boardName, email);
        if (boards.Count == 0)
        {
            logger.Error("Task with id: " + TaskId + " failed to change status because its not found");
            throw new Exception("Task with id: " + TaskId + " failed to change status because its not found");
        }

        foreach (var board in boards)
        {
            var task = board.FindTask(TaskId);
            if (task != null)
            {
                Uf.IsLoggedIn(email);
                board.ChangeTaskStatus(email, columnOrdinal, TaskId);
                return task;
            }
            
        }
        throw new Exception("Task with id: " + TaskId + " failed to change status because its not found");
    }

    internal List<BoardBL> BoardsWithMember(string boardName, string memberEmail)
    {
        List<BoardBL> boards = new List<BoardBL>();
        foreach (var item in Boards)
        {
            if (item.Value.ContainsKey(boardName))
            {
                if (item.Value[boardName].IsBoardUser(memberEmail))
                {
                    boards.Add(item.Value[boardName]);
                }
            }
        }
        return boards;
    }
    
    /// <summary>
    /// Retrieves the limit of a specified column from the specified board.
    /// </summary>
    /// <param name="boardName">The name of the board.</param>
    /// <param name="email">The email of the user requesting the column limit.</param>
    /// <param name="columnOrdinal">The zero-based index of the column.</param>
    /// <returns>The limit of the specified column.</returns>
    /// <exception cref="Exception">Thrown when the board is not found or the user is not logged in.</exception>
    /// <summary>
    /// Sets the limit for a specified column in the specified board.
    /// </summary>
    /// <param name="email">The email of the user setting the column limit.</param>
    /// <param name="boardName">The name of the board.</param>
    /// <param name="columnOrdinal">The zero-based index of the column.</param>
    /// <param name="limit">The limit value to set for the specified column.</param>
    /// <exception cref="Exception">Thrown when the board is not found or the user is not logged in.</exception>
    internal void LimitColumn(string email, string boardName, int columnOrdinal, int limit)
    {
        if (limit % 1 != 0)
        {
                        logger.Error("Limit must be an integer");
            throw new Exception("Limit must be an integer");
        }

        if (email == null)
        { throw new Exception("Email is null");}
        var board = GetBoardBl(email, boardName);
        if (board == null)
        {
            logger.Error("Failed to limit column because board not found");
            throw new Exception("Failed to limit column because board not found");
        }

        if (limit < 0)
        {
            logger.Error("Limit must be greater than 0");
            throw new Exception("Limit must be greater than 0");
        }

        Uf.IsLoggedIn(email);
        board.LimitColumn(columnOrdinal, limit);
    }

    /// <summary>
    /// Updates the description of a specified task in the specified board and column.
    /// </summary>
    /// <param name="email">The email of the user updating the task description.</param>
    /// <param name="boardName">The name of the board containing the task.</param>
    /// <param name="columnOrdinal">The zero-based index of the column containing the task.</param>
    /// <param name="TaskId">The unique identifier of the task.</param>
    /// <param name="description">The new description for the task.</param>
    /// <returns>The updated <see cref="TaskBL"/> object.</returns>
    /// <exception cref="Exception">
    /// Thrown when the board is not found, the task is not found, or the user is not logged in.
    /// </exception>
    internal TaskBL UpdateTaskDescription(string email, string boardName, int columnOrdinal, int TaskId,
        string description)
    {
        var boards = BoardsWithMember(boardName, email);
        foreach (var board in boards)
        {
            var task = board.FindTask(TaskId);
            if (task != null)
            {
                Uf.IsLoggedIn(email);
                if (description!=null && description.Length < 300)
                {
                    task.Description = description;
                    return task;
                }
                
               
            }

        }
       
       

        logger.Error("Description is too long");
        throw new Exception("Description is too long");
    }

    /// <summary>
    /// Updates the title of a specified task in the specified board and column.
    /// </summary>
    /// <param name="email">The email of the user updating the task title.</param>
    /// <param name="boardName">The name of the board containing the task.</param>
    /// <param name="columnOrdinal">The zero-based index of the column containing the task.</param>
    /// <param name="TaskId">The unique identifier of the task.</param>
    /// <param name="title">The new title for the task.</param>
    /// <returns>The updated <see cref="TaskBL"/> object.</returns>
    /// <exception cref="Exception">
    /// Thrown when the board is not found, the task is not found, or the user is not logged in.
    /// </exception>
    internal TaskBL UpdateTaskTitle(string email, string boardName, int columnOrdinal, int TaskId, string title)
    {
       
        if (title.Length > 50)
        {
            logger.Error("Title is too long");
            throw new Exception("Title is too long");
        }

        if (title == "")
        {
            logger.Error("Title is empty");
            throw new Exception("Title is empty");
        }

        var boards=BoardsWithMember(boardName, email);
        foreach (var board in boards)
        {
            var task = board.FindTask(TaskId);
            if (task != null)
            {
                Uf.IsLoggedIn(email);
                task.Title = title;
                return task;


            }

        }
        throw new Exception("Task with id: " + TaskId + " failed to Title because its not found");
    }

    /// <summary>
    /// Updates the due date of a specified task in the specified board and column.
    /// </summary>
    /// <param name="email">The email of the user updating the task due date.</param>
    /// <param name="boardName">The name of the board containing the task.</param>
    /// <param name="columnOrdinal">The zero-based index of the column containing the task.</param>
    /// <param name="TaskId">The unique identifier of the task.</param>
    /// <param name="dueDate">The new due date for the task.</param>
    /// <returns>The updated <see cref="TaskBL"/> object.</returns>
    /// <exception cref="Exception">
    /// Thrown when the board is not found, the task is not found, or the user is not logged in.
    /// </exception>
    internal TaskBL UpdateTaskDueDate(string email, string boardName, int columnOrdinal, int TaskId, DateTime dueDate)
    {
        
        var boards = BoardsWithMember(boardName, email);
        foreach (var board in boards)
        {
            var task = board.FindTask(TaskId);
            if (task != null)
            {
                Uf.IsLoggedIn(email);
                task.DueDate = dueDate;
                return task;


            }

        }
        throw new Exception("Task with id: " + TaskId + " failed to change due date because its not found");

       
    }

    ////////////////////////////////////////////////////Functions////////////////////////////////////////////////////////////////
    ///   /// <summary>
    /// //this function delete the board from the dictionary
    /// </summary>
    /// <param name="boardName">name of the board</param>
    /// <param name="email">name of the board owner</param>
    ///  <param name="actorEmail">name of the email that try to delete the board</param>
    /// <exception cref="Exception"></exception>
    internal void DeleteBoard(string boardName, string email, string actorEmail)
    {
       
        CheckEmailValid(email);
        CheckBoardNameNull(boardName);
        Uf.IsLoggedIn(email);


        var b = GetBoardBl(email, boardName);
        if (b != null)
        {
            //check if the actor is the owner of the board Only the owner of the board can delete the board.
            if (b.BoardOwner != actorEmail) throw new Exception("You are not the owner of this board");

            if (Boards.ContainsKey(email))
                if (Boards[email].ContainsKey(boardName))
                {
                    Boards[email].Remove(boardName); //remove the board from the dictionary
                    BoardsById.Remove(b.BoardId);
                    Bc.DeleteBoard(b.BoardId); //remove the board from the database
                }

            logger.Info($"User with email: {actorEmail} has deleted board named: {boardName}");
        }
        else
        {
            throw new Exception("There is no board with that name");
        }
    }

    /// <summary>
    /// //this function create a new board and add it to the dictionary
    /// </summary>
    /// <param name="boardName"></param>
    /// <param name="email"></param>
    /// <exception cref="Exception"></exception>
    internal void CreateBoard(string boardName, string email)
    {
       
        CheckEmailValid(email);
        CheckBoardNameNull(boardName);
        var u = Uf.GetUser(email);
        CheckLogin(u);

        var checkDic = CheckUserInDic(email);


        if (checkDic)
        {
            if (Boards[email].ContainsKey(boardName))
            {
                throw new Exception("Board with the same name already exists");
            }
           
            var board = new BoardBL(boardName, u.Email(), boardIdCounter);
            Boards[email].Add(boardName, board);
            BoardsById.Add(boardIdCounter, board);
            boardIdCounter++;
            
        }
        else
        {
            var board = new BoardBL(boardName, u.Email(), boardIdCounter);
            Boards.Add(email, new Dictionary<string, BoardBL>()
            {
                { boardName, board }
            });
            BoardsById.Add(boardIdCounter, board);
            boardIdCounter++;
        }
    }

    /// <summary>
    /// Assigns a task to a specified user within a specified board and column.
    /// </summary>
    /// <param name="email">The email address of the user performing the assignment.</param>
    /// <param name="boardName">The name of the board containing the task.</param>
    /// <param name="columnOrdinal">The index of the column containing the task.</param>
    /// <param name="taskID">The ID of the task to be assigned.</param>
    /// <param name="emailAssignee">The email address of the user to whom the task is being assigned.</param>
    /// <returns>The assigned task.</returns>
    /// <exception cref="Exception">Thrown if the board is not found, task is not found, user is not logged in, or assignee is not a member of the board.</exception>
    internal TaskBL AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
    {
        // Retrieve the board based on user's email and board name
        var board = GetBoardBl(email, boardName);
        if (board == null)
        {
            logger.Error($"Task with ID: {taskID} failed to assign because board '{boardName}' not found");
            throw new Exception($"Task with ID: {taskID} failed to assign because board '{boardName}' not found");
        }

        // Find the task within the board
        var task = board.FindTask(taskID);
        if (task == null)
        {
            logger.Error($"Task with ID: {taskID} failed to assign because task not found");
            throw new Exception($"Task with ID: {taskID} failed to assign because task not found");
        }

        // Check if the user is logged in
        Uf.IsLoggedIn(email);

        // Check if the assignee is a member of the board
        if (!board.IsBoardUser(emailAssignee)) throw new Exception("User is not a member of the board");

        // Assign the task to the specified user
        task.EmailAssignee = emailAssignee;
        logger.Info($"{emailAssignee} is assigned to the task");

        return task;
    }

    /// <summary>
    /// Loads all boards including tasks and columns from the database.
    /// </summary>
    internal void LoadData()
    {
        // Load all users from the user dictionary and create a dictionary for each user
        foreach (var user in Uf.users) Boards.Add(user.Key, new Dictionary<string, BoardBL>());

        // Retrieve all boards from the database
        var allBoards = Bc.GetAllBoard();

        // Load each board and its data from the database
        foreach (var board in allBoards)
        {
            // Create a new BoardBL instance based on the retrieved BoardDao
            var b = new BoardBL(board);

            // Add the board to the BoardsById dictionary for quick lookup by board ID
            BoardsById.Add(b.BoardId, b);

            // Load additional data for the board
            b.LoadData();
            if(b.BoardId >= boardIdCounter) this.boardIdCounter = b.BoardId + 1;

            // Add the board to the Boards dictionary under the owner's key and board name
            if (Boards.ContainsKey(board.BoardOwner))
                Boards[board.BoardOwner].Add(board.BoardName, b);
            else
                Boards.Add(board.BoardOwner, new Dictionary<string, BoardBL>() { { board.BoardName, b } });
        }
    }

    /// <summary>
    /// Allows a user to leave a board identified by board ID.
    /// </summary>
    /// <param name="email">The email address of the user leaving the board.</param>
    /// <param name="boardID">The ID of the board from which the user wants to leave.</param>
    /// <returns>The board instance from which the user has left.</returns>
    /// <exception cref="Exception">Thrown if the board is not found, user is the owner of the board, user is not a member of the board, or user is not logged in.</exception>
    internal BoardBL LeaveBoard(string email, int boardID)
    {
        
        // Retrieve the board by its ID
        var board = GetBoardBlById(boardID);
        if (board == null) throw new Exception("Board not found");

        // Check if the user is the owner of the board
        if (board.CheckOwner(email)) throw new Exception("Board owner cannot leave the board");

        // Check if the user is a member of the board
        if (!board.IsBoardUser(email)) throw new Exception("User is not a member of the board");

        // Verify if the user is logged in
        Uf.IsLoggedIn(email);

        // Perform the action of leaving the board
        board.LeaveBoard(email);

        // Log the user leaving the board
        logger.Info($"{email} has left the board with ID {boardID}");

        return board;
    }

    /// <summary>
    /// Adds a new task to the specified board and assigns it to the specified user.
    /// </summary>
    /// <param name="email">The email of the user adding the task.</param>
    /// <param name="title">The title of the task.</param>
    /// <param name="description">The description of the task.</param>
    /// <param name="dueDate">The due date of the task.</param>
    /// <param name="emailAssignee">The email of the user to whom the task is assigned.</param>
    /// <param name="boardName">The name of the board to which the task is added.</param>
    /// <returns>The created <see cref="TaskBL"/> object.</returns>
    /// <exception cref="Exception">
    /// Thrown when the email is invalid, the board name is null, the user is not logged in, 
    /// or the board does not exist.
    /// </exception>
    internal TaskBL AddTask(string email, string title, string description, DateTime dueDate, string emailAssignee,
        string boardName)

    {
        var taskId = MakeTaskId();
        if (ValidTask(email, title, description, dueDate, emailAssignee, boardName))
        {
            var b = GetBoardBl(email, boardName);
            Uf.IsLoggedIn(email);
            var task = b.AddTask( email, title, description, dueDate);
            return task;
        }

        throw new Exception("Invalid task details");
    }

    /// <summary>
    /// Allows a user identified by email to join a board identified by board ID.
    /// </summary>
    /// <param name="boardId">The ID of the board to join.</param>
    /// <param name="actorEmail">The email address of the user joining the board.</param>
    /// <exception cref="Exception">Thrown if the email is invalid, user is not logged in, or the board does not exist.</exception>
    internal void JoinBoard(int boardId, string actorEmail)
    {
        // Check if the email address is valid
        CheckEmailValid(actorEmail);

        // Check if the user is logged in
        Uf.IsLoggedIn(actorEmail);

        // Retrieve the board by its ID
        var board = GetBoardBlById(boardId);
        if (board == null) throw new Exception("Board does not exist");

        // Perform the action of joining the board
        board.JoinBoard(actorEmail);
    }

    /// <summary>
    /// Transfers ownership of a board from one user to another.
    /// </summary>
    /// <param name="boardName">The name of the board to transfer ownership.</param>
    /// <param name="ownerEmail">The email address of the current owner.</param>
    /// <param name="newOwner">The email address of the new owner.</param>
    /// <exception cref="Exception">Thrown if emails are invalid, board name is null, owners are not logged in, new owner already has a board with the same name, new owner is not a board member, or board does not belong to the current owner.</exception>
    internal void TransferOwnership(string boardName, string ownerEmail, string newOwner)
    {
        CheckEmailValid(ownerEmail);
        CheckEmailValid(newOwner);
        // Check if the email addresses are valid
       

        // Check if the board name is valid
        CheckBoardNameNull(boardName);

        // Check if the current owner is logged in
        Uf.IsLoggedIn(ownerEmail);

       

        // Retrieve the board by owner's email and board name
        var board = GetBoardBl(ownerEmail, boardName);
        if (board == null) throw new Exception($"Board '{boardName}' does not belong to the current owner.");

        // Check if the new owner already has a board with the same name
        if (GetBoardBl(newOwner, boardName) != null)
            throw new Exception($"The new owner '{newOwner}' already has a board with the name '{boardName}'.");

        // Check if the new owner is a member of the board
        if (!board.IsBoardUser(newOwner)) throw new Exception("The new owner must be a member of the board.");

        // Add new owner to the dictionary if not already present
        if (!Boards.ContainsKey(newOwner)) Boards.Add(newOwner, new Dictionary<string, BoardBL>());

        // Remove board from the current owner and add to the new owner
        Boards[ownerEmail].Remove(boardName);
        Boards[newOwner].Add(boardName, board);

        // Change the owner of the board
        board.BoardOwner = newOwner;
    }

    /// <summary>
    /// Deletes all data related to columns, tasks, board users, and boards from the database.
    /// </summary>
    internal void DeleteData()
    {
        // Delete all data related to columns
        new ColumnController().DeleteAllData();

        // Delete all data related to tasks
        new TaskController().DeleteAllData();

        // Delete all data related to board users
        new BoardUserController().DeleteAllData();

        // Delete all data related to boards
        new BoardController().DeleteAllData();
    }

    public List<string> GetBoardMembers(int boardId)
    {
        var board=GetBoardBlById(boardId);
        if(board!=null)
        {
            return board.BoardUsers;
        }
        return null;
    }
}