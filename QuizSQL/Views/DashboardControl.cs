using System.ComponentModel;

namespace QuizSQL.Views
{
    public partial class DashboardControl : UserControl
    {
        private readonly MainForm? mainForm;

        public DashboardControl() : this(null)
        {
        }

        public DashboardControl(MainForm? mainForm)
        {
            this.mainForm = mainForm;
            InitializeComponent();
            DbHelper.StyleGrid(gridSummary);
            DbHelper.StyleGrid(gridRecent);

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            LoadData();
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnManage_Click(object? sender, EventArgs e)
        {
            mainForm?.NavigateTo("quizzes");
        }

        private void LoadData()
        {
            try
            {
                int activeQuizzes = Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM QUIZ WHERE Status = 'Active'") ?? 0);
                int totalQuizzes = Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM QUIZ") ?? 0);
                int activeStudents = Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM dbo.fn_GetActiveStudents()") ?? 0);
                int questions = Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM QUESTION") ?? 0);

                var resStats = DbHelper.Query(
                    "SELECT COUNT(*) AS Total, ISNULL(SUM(CASE WHEN ResultStatus = 'Pass' THEN 1 ELSE 0 END), 0) AS Passed FROM RESULT"
                );
                int totalRes = Convert.ToInt32(resStats.Rows[0]["Total"]);
                int passedRes = Convert.ToInt32(resStats.Rows[0]["Passed"]);
                int passRate = totalRes > 0 ? (int)Math.Round((double)passedRes / totalRes * 100) : 0;

                lblActiveQuizzes.Text = activeQuizzes.ToString();
                lblQuizzesSub.Text = $"{totalQuizzes} total created";
                lblActiveStudents.Text = activeStudents.ToString();
                lblQuestions.Text = questions.ToString();
                lblPassRate.Text = $"{passRate}%";
                lblSubmissionsSub.Text = $"{totalRes} graded submissions";

                gridSummary.DataSource = DbHelper.Query(
                    "SELECT QuizTitle AS [Quiz], TotalAttempts AS [Attempts], PassedAttempts AS [Pass], FailedAttempts AS [Fail], AveragePercentage AS [Avg %] " +
                    "FROM dbo.fn_GetQuizPerformanceSummary() ORDER BY QuizID DESC"
                );

                gridRecent.DataSource = DbHelper.Query(
                    "SELECT TOP 10 s.FullName AS [Student], q.Title AS [Quiz], " +
                    "CAST(r.ObtainedMarks AS VARCHAR) + '/' + CAST(r.TotalMarks AS VARCHAR) AS [Marks], " +
                    "r.Percentage AS [%], r.ResultStatus AS [Outcome] " +
                    "FROM RESULT r " +
                    "JOIN QUIZ_ATTEMPT qa ON r.AttemptID = qa.AttemptID " +
                    "JOIN QUIZ q ON qa.QuizID = q.QuizID " +
                    "JOIN STUDENT s ON qa.StudentID = s.StudentID " +
                    "ORDER BY r.ResultDate DESC"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load dashboard: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
