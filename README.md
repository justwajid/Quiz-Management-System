# Quiz Management System (QuizSQL) — C# Windows Forms & SQL Server

A desktop **Quiz & Examination Management System** built with **C# Windows Forms (.NET 8)** and **Microsoft SQL Server**. The application connects directly to the `quiz_management_system` database via `Microsoft.Data.SqlClient` and leverages SQL Server **tables, scalar & table-valued functions, stored procedures, and triggers** for business logic, automatic grading, and data integrity.

---

## Key Features

- **Unified Role-Based Login (`LoginForm`)**: Single sign-in screen that automatically detects **Admin**, **Teacher**, or **Student** from the entered credentials (`Username`/`Email` + `Password` for Faculty/Admin, or `RollNumber` + `Email` for Students), with an inline SQL Server connection tester.
- **Executive Dashboard (`DashboardControl`)**: Live KPI metrics (Active Quizzes, Active Students, Question Bank count, Pass Rate), Quiz Performance Summary (`fn_GetQuizPerformanceSummary`), and Recent Graded Results.
- **Quiz Builder & Management (`QuizzesControl`)**: Create Draft quizzes (`CreateQuiz`), change status (`Draft` / `Active` / `Closed`), delete Drafts (`DeleteQuiz`), and assign/remove questions from the Question Bank (`AddQuestionToQuiz`).
- **Question Bank (`QuestionsControl`)**: Create, edit, and delete multiple-choice questions (`AddQuestion`) with A–D options, answer key, marks, search, and teacher filtering (`fn_GetTeacherQuestionBank`).
- **Students & Faculty Directory (`StudentsControl`)**: Register students (`AddStudent`), filter active students (`fn_GetActiveStudents`), toggle `Active`/`Inactive` status (`UpdateStudentStatus`), delete inactive records, view student exam history (`fn_GetStudentDetailedResults`, `fn_GetStudentTotalAttempts`), and manage Faculty/Admin accounts (`AddUser`, Admin only).
- **Student Exam Portal (`ExamPortalControl`)**: Start new attempts or resume in-progress quizzes (`StartQuizAttempt`), live countdown timer, progress bar, auto-saving A/B/C/D selections (`SubmitAnswer`), and automatic grading summary (`SubmitQuizAttempt`).
- **Results & Answer Breakdown (`ResultsControl`)**: Filter results by `All` / `Pass` / `Fail`, search by student or quiz, and inspect question-by-question answer accuracy (`fn_GetCorrectAnswersCount`).
- **Visual Studio Design View Ready**: Every `Form` and `UserControl` includes a paired `.Designer.cs` file with design-time guards (`LicenseManager.UsageMode`) so layouts can be edited directly in Visual Studio Designer (`Shift + F7`).

---

## Tech Stack

- **Desktop UI**: C# / Windows Forms (`.NET 8.0-windows`)
- **Database**: Microsoft SQL Server (`quiz_management_system`)
- **Data Access**: `Microsoft.Data.SqlClient` (`5.2.2`)
- **IDE**: Visual Studio 2022 (`.NET Desktop Development` workload)

---

## Project Structure

```text
Quiz-Management-System/
├── sql/
│   ├── 01_schema.sql          # Database creation & 8 normalized tables with constraints
│   ├── 02_functions.sql       # 10 scalar & table-valued SQL functions
│   ├── 03_procedures.sql      # 10 stored procedures for CRUD, attempts & grading
│   └── 04_triggers.sql        # 10 triggers for auto-marks, locks & validation
│
└── QuizSQL/                   # C# Windows Forms Application (.NET 8)
    ├── QuizSQL.sln
    ├── QuizSQL/
    │   ├── QuizSQL.csproj
    │   ├── Program.cs
    │   ├── DbHelper.cs        # SQL Server connection, query/proc helpers & UI palette
    │   ├── LoginForm.cs / LoginForm.Designer.cs
    │   ├── MainForm.cs / MainForm.Designer.cs
    │   └── Views/
    │       ├── DashboardControl.cs / .Designer.cs
    │       ├── QuizzesControl.cs / .Designer.cs
    │       ├── QuestionsControl.cs / .Designer.cs
    │       ├── StudentsControl.cs / .Designer.cs
    │       ├── ExamPortalControl.cs / .Designer.cs
    │       └── ResultsControl.cs / .Designer.cs
```

---

## Database Architecture (`sql/`)

### Tables (`01_schema.sql`)
`[USER]` • `STUDENT` • `QUESTION` • `QUIZ` • `QUIZ_QUESTION` • `QUIZ_ATTEMPT` • `ATTEMPT_ANSWER` • `RESULT`

### Stored Procedures (`03_procedures.sql`)
- `AddUser` — Registers an Admin or Teacher account (with duplicate Username/Email check)
- `AddStudent` — Registers a student linked to a faculty/admin user
- `AddQuestion` — Adds an MCQ question to the Question Bank
- `CreateQuiz` — Creates a new quiz in `Draft` status
- `AddQuestionToQuiz` — Assigns a question to a quiz in sequence
- `StartQuizAttempt` — Starts a timed attempt for an Active student on an Active quiz
- `SubmitAnswer` — Saves/updates a student's selected option and scores it
- `SubmitQuizAttempt` — Finalizes the attempt and inserts the graded row into `RESULT`
- `UpdateStudentStatus` — Activates or deactivates a student
- `DeleteQuiz` — Safely deletes a `Draft` quiz and its question mappings

### Functions (`02_functions.sql`)
- **Scalar**: `fn_GetStudentTotalAttempts`, `fn_GetQuizTotalMarks`, `fn_CalculatePercentage`, `fn_GetCorrectAnswersCount`
- **Table-Valued**: `fn_GetStudentQuizAttempts`, `fn_GetQuizQuestions`, `fn_GetActiveStudents`, `fn_GetStudentDetailedResults`, `fn_GetQuizPerformanceSummary`, `fn_GetTeacherQuestionBank`

### Triggers (`04_triggers.sql`)
- Automatically recalculate `QUIZ.TotalMarks` whenever questions are assigned, removed, or their marks change.
- Block activating a quiz with zero questions and block deleting non-Draft quizzes.
- Cascade `Inactive` status from `[USER]` to linked `STUDENT` records and prevent deleting `Active` students.
- Lock submitted `QUIZ_ATTEMPT` and `ATTEMPT_ANSWER` records from modification and validate `RESULT` bounds.

---

## Setup & Installation

### 1. Set Up the SQL Server Database
Open **SQL Server Management Studio (SSMS)** and execute the scripts in order:
1. `sql/01_schema.sql`
2. `sql/02_functions.sql`
3. `sql/03_procedures.sql`
4. `sql/04_triggers.sql`

*(If you have a sample seed script, run it after step 4, or insert at least one `Active` Admin user into `[USER]` to sign in.)*

### 2. Configure the Connection String
Open `QuizSQL/DbHelper.cs` and update `ConnectionString` to match your SQL Server instance:

```csharp
// Windows Authentication (Default / Localhost)
@"Server=localhost;Database=quiz_management_system;Integrated Security=True;TrustServerCertificate=True;"

// SQL Server Express
@"Server=localhost\SQLEXPRESS;Database=quiz_management_system;Integrated Security=True;TrustServerCertificate=True;"

// SQL Server Authentication
@"Server=localhost;Database=quiz_management_system;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
```

*(You can also change and test the connection string directly from the **SQL Connection** panel on the Login screen at runtime.)*

### 3. Build & Run in Visual Studio
1. Open `QuizSQL.sln` in **Visual Studio 2022**.
2. Wait for NuGet to restore `Microsoft.Data.SqlClient` (`5.2.2`).
3. Press **F5** (or click **Start**) to launch the desktop application.

---

## Editing Screens in Visual Studio Design View
All forms and view controls support Visual Studio's drag-and-drop Designer:
1. In **Solution Explorer**, double-click `LoginForm.cs`, `MainForm.cs`, or any control inside `Views\`, or press **`Shift + F7`** while viewing code.
2. **Tip for `ExamPortalControl.cs`**: All three exam stages (`pnlLobby`, `pnlExam`, `pnlCompleted`) are placed in the Designer. Open **View → Other Windows → Document Outline** and right-click **Bring to Front** on the panel you want to inspect or edit.
