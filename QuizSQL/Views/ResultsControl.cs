using System.ComponentModel;
using Microsoft.Data.SqlClient;

namespace QuizSQL.Views
{
    public partial class ResultsControl : UserControl
    {
        public ResultsControl()
        {
            InitializeComponent();
            DbHelper.StyleGrid(gridResults);
            DbHelper.StyleGrid(gridBreakdown);
            cmbStatus.SelectedIndex = 0;

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            LoadResults();
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            LoadResults();
        }

        private void GridResults_SelectionChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            LoadBreakdown();
        }

        private void LoadResults()
        {
            try
            {
                var session = DbHelper.CurrentSession;
                string status = cmbStatus.SelectedItem?.ToString() ?? "All";
                string search = txtSearch.Text.Trim();

                string sql =
                    "SELECT r.AttemptID, s.RollNumber, s.FullName AS [Student], q.Title AS [Quiz], " +
                    "CAST(r.ObtainedMarks AS VARCHAR) + '/' + CAST(r.TotalMarks AS VARCHAR) AS [Marks], " +
                    "r.Percentage AS [%], r.ResultStatus AS [Outcome], r.ResultDate " +
                    "FROM RESULT r " +
                    "JOIN QUIZ_ATTEMPT qa ON r.AttemptID = qa.AttemptID " +
                    "JOIN QUIZ q ON qa.QuizID = q.QuizID " +
                    "JOIN STUDENT s ON qa.StudentID = s.StudentID " +
                    "WHERE 1=1 ";

                var pList = new List<SqlParameter>();
                if (session?.Role == "Student" && session.StudentID.HasValue)
                {
                    sql += "AND s.StudentID = @StudentID ";
                    pList.Add(new SqlParameter("@StudentID", session.StudentID.Value));
                }
                if (status != "All")
                {
                    sql += "AND r.ResultStatus = @Status ";
                    pList.Add(new SqlParameter("@Status", status));
                }
                if (!string.IsNullOrEmpty(search))
                {
                    sql += "AND (s.FullName LIKE @Search OR s.RollNumber LIKE @Search OR q.Title LIKE @Search) ";
                    pList.Add(new SqlParameter("@Search", $"%{search}%"));
                }
                sql += "ORDER BY r.ResultDate DESC";

                gridResults.DataSource = DbHelper.Query(sql, pList.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBreakdown()
        {
            if (gridResults.CurrentRow == null) return;
            int attemptId = Convert.ToInt32(gridResults.CurrentRow.Cells["AttemptID"].Value);
            string quizTitle = Convert.ToString(gridResults.CurrentRow.Cells["Quiz"].Value) ?? "";

            int correctCount = Convert.ToInt32(DbHelper.Scalar(
                "SELECT dbo.fn_GetCorrectAnswersCount(@Id)",
                new SqlParameter("@Id", attemptId)
            ) ?? 0);

            lblBreakdownTitle.Text = $"{quizTitle} · {correctCount} correct";
            gridBreakdown.DataSource = DbHelper.Query(
                "SELECT q.QuestionText AS [Question], aa.SelectedOption AS [Picked], q.CorrectOption AS [Key], aa.MarksObtained AS [Marks] " +
                "FROM ATTEMPT_ANSWER aa JOIN QUESTION q ON aa.QuestionID = q.QuestionID " +
                "WHERE aa.AttemptID = @Id ORDER BY aa.AnswerID ASC",
                new SqlParameter("@Id", attemptId)
            );
        }
    }
}
