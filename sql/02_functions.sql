-- ============================================================================
-- Quiz Management System - SQL Server Functions (10 Functions)
-- ============================================================================
USE quiz_management_system;
GO

-- 1. Scalar: Total attempts by a student
CREATE FUNCTION dbo.fn_GetStudentTotalAttempts (@StudentID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Total INT;
    SELECT @Total = COUNT(*) FROM QUIZ_ATTEMPT WHERE StudentID = @StudentID;
    RETURN ISNULL(@Total, 0);
END;
GO

-- 2. Scalar: Total marks configured for a quiz
CREATE FUNCTION dbo.fn_GetQuizTotalMarks (@QuizID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Marks INT;
    SELECT @Marks = TotalMarks FROM QUIZ WHERE QuizID = @QuizID;
    RETURN ISNULL(@Marks, 0);
END;
GO

-- 3. Scalar: Percentage calculation
CREATE FUNCTION dbo.fn_CalculatePercentage (@ObtainedMarks INT, @TotalMarks INT)
RETURNS DECIMAL(5,2)
AS
BEGIN
    IF @TotalMarks <= 0
        RETURN 0.00;
    RETURN CAST((CAST(@ObtainedMarks AS FLOAT) / @TotalMarks) * 100 AS DECIMAL(5,2));
END;
GO

-- 4. Scalar: Count of correct answers in an attempt
CREATE FUNCTION dbo.fn_GetCorrectAnswersCount (@AttemptID INT)
RETURNS INT
AS
BEGIN
    DECLARE @Count INT;
    SELECT @Count = SUM(IsCorrect) FROM ATTEMPT_ANSWER WHERE AttemptID = @AttemptID;
    RETURN ISNULL(@Count, 0);
END;
GO

-- 5. Inline TVF: Student quiz attempts
CREATE FUNCTION dbo.fn_GetStudentQuizAttempts (@StudentID INT)
RETURNS TABLE
AS
RETURN
(
    SELECT qa.AttemptID, q.Title, qa.StartTime, qa.SubmitTime, qa.Status
    FROM QUIZ_ATTEMPT qa
    JOIN QUIZ q ON qa.QuizID = q.QuizID
    WHERE qa.StudentID = @StudentID
);
GO

-- 6. Inline TVF: Ordered questions for a quiz
CREATE FUNCTION dbo.fn_GetQuizQuestions (@QuizID INT)
RETURNS TABLE
AS
RETURN
(
    SELECT qq.QuestionOrder, q.QuestionID, q.QuestionText, q.OptionA, q.OptionB, q.OptionC, q.OptionD, q.CorrectOption, q.Marks
    FROM QUIZ_QUESTION qq
    JOIN QUESTION q ON qq.QuestionID = q.QuestionID
    WHERE qq.QuizID = @QuizID
);
GO

-- 7. Inline TVF: Active students directory
CREATE FUNCTION dbo.fn_GetActiveStudents ()
RETURNS TABLE
AS
RETURN
(
    SELECT StudentID, RollNumber, FullName, Email, Class, RegistrationDate
    FROM STUDENT
    WHERE Status = 'Active'
);
GO

-- 8. Multi-statement TVF: Detailed results for a student
CREATE FUNCTION dbo.fn_GetStudentDetailedResults (@StudentID INT)
RETURNS @ResultTable TABLE
(
    ResultID INT,
    QuizTitle VARCHAR(150),
    TotalQuestions INT,
    CorrectAnswers INT,
    ObtainedMarks INT,
    TotalMarks INT,
    Percentage DECIMAL(5,2),
    ResultStatus VARCHAR(10),
    ResultDate DATETIME
)
AS
BEGIN
    INSERT INTO @ResultTable
    SELECT r.ResultID, q.Title, r.TotalQuestions, r.CorrectAnswers, r.ObtainedMarks, r.TotalMarks, r.Percentage, r.ResultStatus, r.ResultDate
    FROM RESULT r
    JOIN QUIZ_ATTEMPT qa ON r.AttemptID = qa.AttemptID
    JOIN QUIZ q ON qa.QuizID = q.QuizID
    WHERE qa.StudentID = @StudentID;
    RETURN;
END;
GO

-- 9. Multi-statement TVF: Quiz performance summary
CREATE FUNCTION dbo.fn_GetQuizPerformanceSummary ()
RETURNS @SummaryTable TABLE
(
    QuizID INT,
    QuizTitle VARCHAR(150),
    TotalAttempts INT,
    PassedAttempts INT,
    FailedAttempts INT,
    AveragePercentage DECIMAL(5,2)
)
AS
BEGIN
    INSERT INTO @SummaryTable
    SELECT q.QuizID, q.Title,
           COUNT(qa.AttemptID),
           SUM(CASE WHEN r.ResultStatus = 'Pass' THEN 1 ELSE 0 END),
           SUM(CASE WHEN r.ResultStatus = 'Fail' THEN 1 ELSE 0 END),
           AVG(r.Percentage)
    FROM QUIZ q
    LEFT JOIN QUIZ_ATTEMPT qa ON q.QuizID = qa.QuizID AND qa.Status = 'Submitted'
    LEFT JOIN RESULT r ON qa.AttemptID = r.AttemptID
    GROUP BY q.QuizID, q.Title;
    RETURN;
END;
GO

-- 10. Multi-statement TVF: Teacher question bank with usage count
CREATE FUNCTION dbo.fn_GetTeacherQuestionBank (@UserID INT)
RETURNS @QuestionTable TABLE
(
    QuestionID INT,
    QuestionText VARCHAR(500),
    CorrectOption CHAR(1),
    Marks INT,
    UsageCount INT
)
AS
BEGIN
    INSERT INTO @QuestionTable
    SELECT q.QuestionID, q.QuestionText, q.CorrectOption, q.Marks, COUNT(qq.QuizID)
    FROM QUESTION q
    LEFT JOIN QUIZ_QUESTION qq ON q.QuestionID = qq.QuestionID
    WHERE q.UserID = @UserID
    GROUP BY q.QuestionID, q.QuestionText, q.CorrectOption, q.Marks;
    RETURN;
END;
GO
