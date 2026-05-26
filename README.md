# Kanban Board Application

## Overview
This project is a comprehensive Kanban board desktop application developed in C# using the .NET 6 framework and Windows Presentation Foundation (WPF). It is designed to help users manage tasks efficiently by organizing them into boards and columns. The application supports user authentication, multiple boards, task assignments, and persistent data storage using a local SQLite database.

## Features
*   **User Authentication:** Secure user registration and login functionality.
*   **Board Management:** Users can create, view, and manage multiple Kanban boards.
*   **Column Management:** Customize the workflow by adding columns to boards (e.g., "To Do", "In Progress", "Done").
*   **Task Management:** Create, assign, update, and move tasks between different columns on a board.
*   **Data Persistence:** All user, board, and task data is reliably stored locally using an SQLite database.
*   **Logging:** Comprehensive application logging using `log4net`.

## Architecture & Design Patterns
The application is built with maintainability and scalability in mind, adhering to modern software engineering principles and design patterns:

### 1. Multi-Tier Architecture
The project is strictly divided into three primary layers:
*   **Frontend (WPF):** The presentation layer that handles user interactions and UI updates.
*   **Service Layer (`ServiceFactory`, `BoardService`, etc.):** Acts as an API gateway that processes requests from the frontend, formats responses, and handles application-level exceptions.
*   **Business Layer (`BoardBL`, `UserBL`):** Contains the core domain logic, rules, and operations of the application.
*   **Data Layer (`Controllers`):** Manages all database interactions and executes SQL queries.

### 2. Design Patterns Used
*   **Model-View-ViewModel (MVVM):** The Frontend utilizes the MVVM pattern to strictly separate the graphical user interface (View) from the business logic or back-end logic (Model). The ViewModel acts as the intermediary, facilitating data binding and commands.
*   **Facade Pattern:** The Business Layer employs the Facade pattern (`BoardFacade`, `UserFacade`) to provide simplified, unified interfaces to the complex subsystems of board and user management, hiding the internal complexities from the Service Layer.
*   **Data Access / Controller Pattern:** The Data Layer uses specific controller classes (`TaskController`, `UserController`, `BoardController`) that act as data access objects, encapsulating all SQLite database operations.

## Technologies Used
*   **Language:** C#
*   **Framework:** .NET 6.0
*   **UI Framework:** WPF (Windows Presentation Foundation)
*   **Database:** SQLite
*   **Logging:** log4net
*   **Testing:** NUnit / xUnit (BackEndTests)

## How to Run and Use the Project
### Prerequisites
*   [Visual Studio 2022](https://visualstudio.microsoft.com/) (or newer) with the **.NET desktop development** workload installed.
*   [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0).

### Running the Application
1.  Clone the repository or download the source code.
2.  Open the solution file `Kanban.sln` using Visual Studio.
3.  In the Solution Explorer, right-click on the **`Frontend`** project and select **"Set as Startup Project"**.
4.  Build the solution (`Ctrl + Shift + B`) to restore any necessary NuGet packages and compile the code.
5.  Run the application by clicking the **"Start"** button or pressing `F5`.
6.  *Usage:* Upon launch, you will be prompted to register or log in. Once authenticated, you can begin creating boards, adding columns, and managing your tasks.

### Running Tests
To ensure backend stability and logic correctness, the project includes automated tests.
1.  In Visual Studio, open the **Test Explorer** (`Test > Test Explorer`).
2.  Click **"Run All Tests"** to execute the test suite located in the `BackEndTests` project.

---
