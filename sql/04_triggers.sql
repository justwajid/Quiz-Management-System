-- ============================================================================
-- Quiz Management System - 10 Simple SQL Server Triggers
-- ============================================================================
USE quiz_management_system;
GO

-- 1. Automatically recalculate QUIZ.TotalMarks when a question is added to a quiz
CREATE TRIGGER trg_QuizQuestion_UpdateTotalMarks_Insert
ON QUIZ_QUESTION
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE qz
    SET TotalMarks = ISNULL((
        SELECT SUM(q.Marks)
        FROM QUIZ_QUESTION qq
        JOIN QUESTION q ON qq.QuestionID = q.QuestionID
        WHERE qq.QuizID = qz.QuizID
    ), 0)
    FROM QUIZ qz
    WHERE qz.QuizID IN (SELECT DISTINCT QuizID FROM inserted);
END;
GO

-- 2. Automatically recalculate QUIZ.TotalMarks when a question is removed from a quiz
CREATE TRIGGER trg_QuizQuestion_UpdateTotalMarks_Delete
ON QUIZ_QUESTION
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE qz
    SET TotalMarks = ISNULL((
        SELECT SUM(q.Marks)
        FROM QUIZ_QUESTION qq
        JOIN QUESTION q ON qq.QuestionID = q.QuestionID
        WHERE qq.QuizID = qz.QuizID
    ), 0)
    FROM QUIZ qz
    WHERE qz.QuizID IN (SELECT DISTINCT QuizID FROM deleted);
END;
GO

-- 3. Update QUIZ.TotalMarks for affected quizzes when a question's Marks value changes
CREATE TRIGGER trg_Question_UpdateQuizMarks_Update
ON QUESTION
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF UPDATE(Marks)
    BEGIN
        UPDATE qz
        SET TotalMarks = ISNULL((
            SELECT SUM(q.Marks)
            FROM QUIZ_QUESTION qq
            JOIN QUESTION q ON qq.QuestionID = q.QuestionID
            WHERE qq.QuizID = qz.QuizID
        ), 0)
        FROM QUIZ qz
        WHERE qz.QuizID IN (
            SELECT DISTINCT qq.QuizID
            FROM QUIZ_QUESTION qq
            JOIN inserted i ON qq.QuestionID = i.QuestionID
        );
    END
END;
GO

-- 4. Prevent activating a quiz that has zero questions assigned
CREATE TRIGGER trg_Quiz_RequireQuestionsBeforeActive
ON QUIZ
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        WHERE i.Status = 'Active'
          AND NOT EXISTS (SELECT 1 FROM QUIZ_QUESTION qq WHERE qq.QuizID = i.QuizID)
    )
    BEGIN
        RAISERROR('Cannot activate a quiz without at least one assigned question.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- 5. Prevent deleting any quiz that is not in Draft status
CREATE TRIGGER trg_Quiz_PreventDeleteNonDraft
ON QUIZ
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM deleted WHERE Status <> 'Draft')
    BEGIN
        RAISERROR('Only quizzes in Draft status can be deleted.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- 6. Automatically deactivate associated STUDENT rows when a USER is set to Inactive
CREATE TRIGGER trg_User_SyncStudentStatus_Update
ON [USER]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF UPDATE(Status)
    BEGIN
        UPDATE s
        SET s.Status = 'Inactive'
        FROM STUDENT s
        JOIN inserted i ON s.UserID = i.UserID
        WHERE i.Status = 'Inactive';
    END
END;
GO

-- 7. Prevent deleting an Active student record (must be deactivated first)
CREATE TRIGGER trg_Student_PreventDeleteIfActive
ON STUDENT
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM deleted WHERE Status = 'Active')
    BEGIN
        RAISERROR('Cannot delete an Active student. Set status to Inactive first.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- 8. Prevent modifying a QUIZ_ATTEMPT once it has been Submitted
CREATE TRIGGER trg_QuizAttempt_PreventModifySubmitted
ON QUIZ_ATTEMPT
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM deleted WHERE Status = 'Submitted')
    BEGIN
        RAISERROR('Submitted quiz attempts are locked and cannot be modified.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- 9. Block inserting, updating, or deleting answers after an attempt is Submitted
CREATE TRIGGER trg_AttemptAnswer_BlockIfSubmitted
ON ATTEMPT_ANSWER
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM QUIZ_ATTEMPT qa
        WHERE qa.Status = 'Submitted'
          AND (
              qa.AttemptID IN (SELECT AttemptID FROM inserted)
              OR qa.AttemptID IN (SELECT AttemptID FROM deleted)
          )
    )
    BEGIN
        RAISERROR('Cannot alter answers for an already submitted quiz attempt.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- 10. Validate RESULT marks, answer counts, and percentage bounds
CREATE TRIGGER trg_Result_ValidateMarksAndPercentage
ON RESULT
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE ObtainedMarks < 0
           OR ObtainedMarks > TotalMarks
           OR CorrectAnswers < 0
           OR CorrectAnswers > TotalQuestions
           OR Percentage < 0.00
           OR Percentage > 100.00
    )
    BEGIN
        RAISERROR('Invalid result metrics: marks or percentage values are out of range.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO
