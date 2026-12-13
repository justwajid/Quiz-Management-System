-- ============================================================================
-- Quiz Management System - SQL Server Database Schema (8 Tables)
-- ============================================================================
IF DB_ID('quiz_management_system') IS NULL
BEGIN
    CREATE DATABASE quiz_management_system;
END
GO

USE quiz_management_system;
GO

-- 1. USER TABLE (VARCHAR(255) supports hashed passwords in AddUser)
CREATE TABLE [USER] (
    UserID          INT PRIMARY KEY IDENTITY(1,1),
    Username        VARCHAR(50)  NOT NULL UNIQUE,
    Password        VARCHAR(255) NOT NULL,
    FullName        VARCHAR(100) NOT NULL,
    Email           VARCHAR(100) NOT NULL UNIQUE,
    Role            VARCHAR(10)  NOT NULL DEFAULT 'Teacher' CHECK (Role IN ('Admin','Teacher')),
    Status          VARCHAR(10)  NOT NULL DEFAULT 'Active'  CHECK (Status IN ('Active','Inactive'))
);
GO

-- 2. STUDENT TABLE
CREATE TABLE STUDENT (
    StudentID        INT PRIMARY KEY IDENTITY(1,1),
    UserID           INT NOT NULL,
    RollNumber       VARCHAR(30)  NOT NULL UNIQUE,
    FullName         VARCHAR(100) NOT NULL,
    Email            VARCHAR(100) NOT NULL UNIQUE,
    Class            VARCHAR(30)  NOT NULL,
    RegistrationDate DATE NOT NULL,
    Status           VARCHAR(10)  NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active','Inactive')),
    CONSTRAINT fk_student_user FOREIGN KEY (UserID) REFERENCES [USER](UserID) ON DELETE CASCADE
);
GO

-- 3. QUESTION TABLE
CREATE TABLE QUESTION (
    QuestionID       INT PRIMARY KEY IDENTITY(1,1),
    UserID           INT NOT NULL,
    QuestionText     VARCHAR(500) NOT NULL,
    OptionA          VARCHAR(200) NOT NULL,
    OptionB          VARCHAR(200) NOT NULL,
    OptionC          VARCHAR(200) NOT NULL,
    OptionD          VARCHAR(200) NOT NULL,
    CorrectOption    CHAR(1)      NOT NULL CHECK (CorrectOption IN ('A','B','C','D')),
    Marks            INT NOT NULL DEFAULT 1 CHECK (Marks > 0),
    CONSTRAINT fk_question_user FOREIGN KEY (UserID) REFERENCES [USER](UserID) ON DELETE CASCADE
);
GO

-- 4. QUIZ TABLE
CREATE TABLE QUIZ (
    QuizID           INT PRIMARY KEY IDENTITY(1,1),
    UserID           INT NOT NULL,
    Title            VARCHAR(150) NOT NULL,
    Description      VARCHAR(300),
    TotalMarks       INT NOT NULL DEFAULT 0 CHECK (TotalMarks >= 0),
    Duration         INT NOT NULL CHECK (Duration > 0),
    Status           VARCHAR(10)  NOT NULL DEFAULT 'Draft' CHECK (Status IN ('Draft','Active','Closed')),
    CreatedDate      DATE NOT NULL,
    CONSTRAINT fk_quiz_user FOREIGN KEY (UserID) REFERENCES [USER](UserID) ON DELETE CASCADE
);
GO

-- 5. QUIZ_QUESTION TABLE
CREATE TABLE QUIZ_QUESTION (
    QuizQuestionID   INT PRIMARY KEY IDENTITY(1,1),
    QuizID           INT NOT NULL,
    QuestionID       INT NOT NULL,
    QuestionOrder    INT NOT NULL CHECK (QuestionOrder > 0),
    CONSTRAINT uq_quiz_question UNIQUE (QuizID, QuestionID),
    CONSTRAINT uq_quiz_order    UNIQUE (QuizID, QuestionOrder),
    CONSTRAINT fk_qq_quiz     FOREIGN KEY (QuizID)     REFERENCES QUIZ(QuizID) ON DELETE CASCADE,
    CONSTRAINT fk_qq_question FOREIGN KEY (QuestionID) REFERENCES QUESTION(QuestionID) ON DELETE NO ACTION
);
GO

-- 6. QUIZ_ATTEMPT TABLE
CREATE TABLE QUIZ_ATTEMPT (
    AttemptID        INT PRIMARY KEY IDENTITY(1,1),
    QuizID           INT NOT NULL,
    StudentID        INT NOT NULL,
    StartTime        DATETIME NOT NULL,
    SubmitTime       DATETIME,
    Status           VARCHAR(15) NOT NULL DEFAULT 'In Progress' CHECK (Status IN ('In Progress','Submitted')),
    CONSTRAINT uq_attempt UNIQUE (QuizID, StudentID),
    CONSTRAINT fk_attempt_quiz    FOREIGN KEY (QuizID)    REFERENCES QUIZ(QuizID) ON DELETE CASCADE,
    CONSTRAINT fk_attempt_student FOREIGN KEY (StudentID) REFERENCES STUDENT(StudentID) ON DELETE NO ACTION
);
GO

-- 7. ATTEMPT_ANSWER TABLE
CREATE TABLE ATTEMPT_ANSWER (
    AnswerID         INT PRIMARY KEY IDENTITY(1,1),
    AttemptID        INT NOT NULL,
    QuestionID       INT NOT NULL,
    SelectedOption   CHAR(1) CHECK (SelectedOption IN ('A','B','C','D')),
    IsCorrect        INT NOT NULL DEFAULT 0 CHECK (IsCorrect IN (0,1)),
    MarksObtained    INT NOT NULL DEFAULT 0 CHECK (MarksObtained >= 0),
    CONSTRAINT uq_answer UNIQUE (AttemptID, QuestionID),
    CONSTRAINT fk_answer_attempt  FOREIGN KEY (AttemptID)  REFERENCES QUIZ_ATTEMPT(AttemptID) ON DELETE CASCADE,
    CONSTRAINT fk_answer_question FOREIGN KEY (QuestionID) REFERENCES QUESTION(QuestionID) ON DELETE NO ACTION
);
GO

-- 8. RESULT TABLE
CREATE TABLE RESULT (
    ResultID         INT PRIMARY KEY IDENTITY(1,1),
    AttemptID        INT NOT NULL UNIQUE,
    TotalQuestions   INT NOT NULL,
    CorrectAnswers   INT NOT NULL,
    ObtainedMarks    INT NOT NULL,
    TotalMarks       INT NOT NULL,
    Percentage       DECIMAL(5,2) NOT NULL,
    ResultStatus     VARCHAR(10) NOT NULL CHECK (ResultStatus IN ('Pass','Fail')),
    ResultDate       DATETIME NOT NULL,
    CONSTRAINT fk_result_attempt FOREIGN KEY (AttemptID) REFERENCES QUIZ_ATTEMPT(AttemptID) ON DELETE CASCADE
);
GO
