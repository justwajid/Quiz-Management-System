-- ============================================================================
-- Quiz Management System - SQL Server Stored Procedures (10 Procedures)
-- ============================================================================
USE quiz_management_system;
GO

-- 1. AddUser
CREATE PROCEDURE AddUser
    @Username VARCHAR(50),
    @Password VARCHAR(255),
    @FullName VARCHAR(100),
    @Email VARCHAR(100),
    @Role VARCHAR(10),
    @Status VARCHAR(10)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM [USER] WHERE Username = @Username OR Email = @Email)
    BEGIN
        RAISERROR('Username or Email already exists.', 16, 1);
        RETURN;
    END
    INSERT INTO [USER] (Username, Password, FullName, Email, Role, Status)
    VALUES (@Username, @Password, @FullName, @Email, @Role, @Status);
END;
GO

-- 2. AddStudent
CREATE PROCEDURE AddStudent
    @UserID INT,
    @RollNumber VARCHAR(30),
    @FullName VARCHAR(100),
    @Email VARCHAR(100),
    @Class VARCHAR(30),
    @RegistrationDate DATE,
    @Status VARCHAR(10)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM [USER] WHERE UserID = @UserID)
    BEGIN
        RAISERROR('Invalid UserID. User does not exist.', 16, 1);
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM STUDENT WHERE RollNumber = @RollNumber OR Email = @Email)
    BEGIN
        RAISERROR('Roll Number or Email already registered.', 16, 1);
        RETURN;
    END
    INSERT INTO STUDENT (UserID, RollNumber, FullName, Email, Class, RegistrationDate, Status)
    VALUES (@UserID, @RollNumber, @FullName, @Email, @Class, @RegistrationDate, @Status);
END;
GO

-- 3. AddQuestion
CREATE PROCEDURE AddQuestion
    @UserID INT,
    @QuestionText VARCHAR(500),
    @OptionA VARCHAR(200),
    @OptionB VARCHAR(200),
    @OptionC VARCHAR(200),
    @OptionD VARCHAR(200),
    @CorrectOption CHAR(1),
    @Marks INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM [USER] WHERE UserID = @UserID)
    BEGIN
        RAISERROR('Invalid UserID.', 16, 1);
        RETURN;
    END
    INSERT INTO QUESTION (UserID, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption, Marks)
    VALUES (@UserID, @QuestionText, @OptionA, @OptionB, @OptionC, @OptionD, @CorrectOption, @Marks);
END;
GO

-- 4. CreateQuiz
CREATE PROCEDURE CreateQuiz
    @UserID INT,
    @Title VARCHAR(150),
    @Description VARCHAR(300),
    @TotalMarks INT,
    @Duration INT,
    @Status VARCHAR(10),
    @CreatedDate DATE
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM [USER] WHERE UserID = @UserID)
    BEGIN
        RAISERROR('Invalid UserID.', 16, 1);
        RETURN;
    END
    INSERT INTO QUIZ (UserID, Title, Description, TotalMarks, Duration, Status, CreatedDate)
    VALUES (@UserID, @Title, @Description, @TotalMarks, @Duration, @Status, @CreatedDate);
END;
GO

-- 5. AddQuestionToQuiz
CREATE PROCEDURE AddQuestionToQuiz
    @QuizID INT,
    @QuestionID INT,
    @QuestionOrder INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM QUIZ WHERE QuizID = @QuizID) OR NOT EXISTS (SELECT 1 FROM QUESTION WHERE QuestionID = @QuestionID)
    BEGIN
        RAISERROR('Invalid QuizID or QuestionID.', 16, 1);
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM QUIZ_QUESTION WHERE QuizID = @QuizID AND QuestionID = @QuestionID)
    BEGIN
        RAISERROR('Question already added to this quiz.', 16, 1);
        RETURN;
    END
    INSERT INTO QUIZ_QUESTION (QuizID, QuestionID, QuestionOrder)
    VALUES (@QuizID, @QuestionID, @QuestionOrder);
END;
GO

-- 6. StartQuizAttempt
CREATE PROCEDURE StartQuizAttempt
    @QuizID INT,
    @StudentID INT,
    @StartTime DATETIME
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM QUIZ WHERE QuizID = @QuizID AND Status = 'Active')
    BEGIN
        RAISERROR('Quiz is not active or does not exist.', 16, 1);
        RETURN;
    END
    IF NOT EXISTS (SELECT 1 FROM STUDENT WHERE StudentID = @StudentID AND Status = 'Active')
    BEGIN
        RAISERROR('Student is inactive or does not exist.', 16, 1);
        RETURN;
    END
    IF EXISTS (SELECT 1 FROM QUIZ_ATTEMPT WHERE QuizID = @QuizID AND StudentID = @StudentID)
    BEGIN
        RAISERROR('Student has already attempted or started this quiz.', 16, 1);
        RETURN;
    END
    INSERT INTO QUIZ_ATTEMPT (QuizID, StudentID, StartTime, Status)
    VALUES (@QuizID, @StudentID, @StartTime, 'In Progress');
END;
GO

-- 7. SubmitAnswer
CREATE PROCEDURE SubmitAnswer
    @AttemptID INT,
    @QuestionID INT,
    @SelectedOption CHAR(1)
AS
BEGIN
    DECLARE @CorrectOption CHAR(1);
    DECLARE @Marks INT;
    DECLARE @IsCorrect INT;
    DECLARE @MarksObtained INT;

    IF NOT EXISTS (SELECT 1 FROM QUIZ_ATTEMPT WHERE AttemptID = @AttemptID AND Status = 'In Progress')
    BEGIN
        RAISERROR('Invalid attempt or attempt already submitted.', 16, 1);
        RETURN;
    END

    SELECT @CorrectOption = CorrectOption, @Marks = Marks FROM QUESTION WHERE QuestionID = @QuestionID;

    IF @CorrectOption IS NULL
    BEGIN
        RAISERROR('Question does not exist.', 16, 1);
        RETURN;
    END

    IF @SelectedOption = @CorrectOption
    BEGIN
        SET @IsCorrect = 1;
        SET @MarksObtained = @Marks;
    END
    ELSE
    BEGIN
        SET @IsCorrect = 0;
        SET @MarksObtained = 0;
    END

    IF EXISTS (SELECT 1 FROM ATTEMPT_ANSWER WHERE AttemptID = @AttemptID AND QuestionID = @QuestionID)
    BEGIN
        UPDATE ATTEMPT_ANSWER
        SET SelectedOption = @SelectedOption, IsCorrect = @IsCorrect, MarksObtained = @MarksObtained
        WHERE AttemptID = @AttemptID AND QuestionID = @QuestionID;
    END
    ELSE
    BEGIN
        INSERT INTO ATTEMPT_ANSWER (AttemptID, QuestionID, SelectedOption, IsCorrect, MarksObtained)
        VALUES (@AttemptID, @QuestionID, @SelectedOption, @IsCorrect, @MarksObtained);
    END
END;
GO

-- 8. SubmitQuizAttempt
CREATE PROCEDURE SubmitQuizAttempt
    @AttemptID INT,
    @SubmitTime DATETIME
AS
BEGIN
    DECLARE @QuizID INT;
    DECLARE @TotalQ INT;
    DECLARE @CorrectQ INT;
    DECLARE @ObtMarks INT;
    DECLARE @TotMarks INT;
    DECLARE @Pct DECIMAL(5,2);
    DECLARE @ResStatus VARCHAR(10);

    SELECT @QuizID = QuizID FROM QUIZ_ATTEMPT WHERE AttemptID = @AttemptID AND Status = 'In Progress';
    IF @QuizID IS NULL
    BEGIN
        RAISERROR('Invalid attempt or already submitted.', 16, 1);
        RETURN;
    END

    SELECT @TotalQ = COUNT(*),
           @CorrectQ = ISNULL(SUM(IsCorrect), 0),
           @ObtMarks = ISNULL(SUM(MarksObtained), 0)
    FROM ATTEMPT_ANSWER WHERE AttemptID = @AttemptID;

    SELECT @TotMarks = TotalMarks FROM QUIZ WHERE QuizID = @QuizID;

    IF @TotMarks > 0
        SET @Pct = CAST((CAST(@ObtMarks AS FLOAT) / @TotMarks) * 100 AS DECIMAL(5,2));
    ELSE
        SET @Pct = 0.0;

    IF @Pct >= 50.0
        SET @ResStatus = 'Pass';
    ELSE
        SET @ResStatus = 'Fail';

    UPDATE QUIZ_ATTEMPT
    SET SubmitTime = @SubmitTime, Status = 'Submitted'
    WHERE AttemptID = @AttemptID;

    INSERT INTO RESULT (AttemptID, TotalQuestions, CorrectAnswers, ObtainedMarks, TotalMarks, Percentage, ResultStatus, ResultDate)
    VALUES (@AttemptID, @TotalQ, @CorrectQ, @ObtMarks, @TotMarks, @Pct, @ResStatus, @SubmitTime);
END;
GO

-- 9. UpdateStudentStatus
CREATE PROCEDURE UpdateStudentStatus
    @StudentID INT,
    @Status VARCHAR(10)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM STUDENT WHERE StudentID = @StudentID)
    BEGIN
        RAISERROR('Student does not exist.', 16, 1);
        RETURN;
    END
    UPDATE STUDENT SET Status = @Status WHERE StudentID = @StudentID;
END;
GO

-- 10. DeleteQuiz
CREATE PROCEDURE DeleteQuiz
    @QuizID INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM QUIZ WHERE QuizID = @QuizID AND Status = 'Draft')
    BEGIN
        RAISERROR('Quiz does not exist or is not in Draft status.', 16, 1);
        RETURN;
    END
    DELETE FROM QUIZ_QUESTION WHERE QuizID = @QuizID;
    DELETE FROM QUIZ WHERE QuizID = @QuizID;
END;
GO
