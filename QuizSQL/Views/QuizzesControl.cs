using Microsoft.Data.SqlClient;
using System.ComponentModel;
using System.Data;

namespace QuizSQL.Views
{
    public partial class QuizzesControl : UserControl
    {
        private int? selectedQuizId;

        public QuizzesControl()
        {
            InitializeComponent();
            DbHelper.StyleGrid(gridQuizzes);
            DbHelper.StyleGrid(gridAssigned);
            cmbStatusFilter.SelectedIndex = 0;

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            LoadQuizzes();
            LoadQuestionBankCombo();
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            LoadQuizzes();
        }

        private void GridQuizzes_SelectionChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            OnQuizSelected();
        }

        private void LoadQuizzes()
        {
            try
            {
                string status = cmbStatusFilter.SelectedItem?.ToString() ?? "All";
                string search = txtSearch.Text.Trim();

                string sql = "SELECT QuizID, Title, TotalMarks AS [Marks], Duration AS [Mins], Status, CreatedDate " +
                             "FROM QUIZ WHERE 1=1 ";
                var pList = new List<SqlParameter>();
                if (status != "All")
                {
                    sql += "AND Status = @Status ";
                    pList.Add(new SqlParameter("@Status", status));
                }
                if (!string.IsNullOrEmpty(search))
                {
                    sql += "AND (Title LIKE @Search OR Description LIKE @Search) ";
                    pList.Add(new SqlParameter("@Search", $"%{search}%"));
                }
                sql += "ORDER BY QuizID DESC";

                gridQuizzes.DataSource = DbHelper.Query(sql, pList.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadQuestionBankCombo()
        {
            try
            {
                var dt = DbHelper.Query("SELECT QuestionID, '#' + CAST(QuestionID AS VARCHAR) + ' (' + CAST(Marks AS VARCHAR) + ' pts) - ' + LEFT(QuestionText, 60) AS Label FROM QUESTION ORDER BY QuestionID DESC");
                cmbQuestionBank.DisplayMember = "Label";
                cmbQuestionBank.ValueMember = "QuestionID";
                cmbQuestionBank.DataSource = dt;
            }
            catch { }
        }

        private void OnQuizSelected()
        {
            if (gridQuizzes.CurrentRow == null) return;
            selectedQuizId = Convert.ToInt32(gridQuizzes.CurrentRow.Cells["QuizID"].Value);
            string title = Convert.ToString(gridQuizzes.CurrentRow.Cells["Title"].Value) ?? "";
            string status = Convert.ToString(gridQuizzes.CurrentRow.Cells["Status"].Value) ?? "Draft";
            int marks = Convert.ToInt32(gridQuizzes.CurrentRow.Cells["Marks"].Value);

            lblSelectedQuiz.Text = $"#{selectedQuizId} {title} ({marks} marks)";
            cmbQuizStatus.SelectedItem = status;
            btnDeleteDraft.Enabled = status == "Draft";
            LoadAssignedQuestions();
        }

        private void LoadAssignedQuestions()
        {
            if (selectedQuizId == null) return;
            var dt = DbHelper.Query(
                "SELECT QuestionOrder AS [Order], QuestionID, QuestionText AS [Question], CorrectOption AS [Key], Marks " +
                "FROM dbo.fn_GetQuizQuestions(@QuizID) ORDER BY QuestionOrder ASC",
                new SqlParameter("@QuizID", selectedQuizId.Value)
            );
            gridAssigned.DataSource = dt;
            numOrder.Value = dt.Rows.Count + 1;
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Enter a Quiz Title.");
                return;
            }
            try
            {
                int userId = DbHelper.CurrentSession?.UserID ?? 1;
                DbHelper.ExecuteProc(
                    "CreateQuiz",
                    new SqlParameter("@UserID", userId),
                    new SqlParameter("@Title", txtTitle.Text.Trim()),
                    new SqlParameter("@Description", txtDesc.Text.Trim()),
                    new SqlParameter("@TotalMarks", SqlDbType.Int) { Value = 0 },
                    new SqlParameter("@Duration", (int)numDuration.Value),
                    new SqlParameter("@Status", "Draft"),
                    new SqlParameter("@CreatedDate", DateTime.Today)
                );
                txtTitle.Clear();
                txtDesc.Clear();
                LoadQuizzes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Could not create quiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnUpdateStatus_Click(object? sender, EventArgs e)
        {
            if (selectedQuizId == null || cmbQuizStatus.SelectedItem == null) return;
            try
            {
                string nextStatus = cmbQuizStatus.SelectedItem.ToString()!;
                DbHelper.Execute(
                    "UPDATE QUIZ SET Status = @Status WHERE QuizID = @QuizID",
                    new SqlParameter("@Status", nextStatus),
                    new SqlParameter("@QuizID", selectedQuizId.Value)
                );
                LoadQuizzes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Status Rejected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeleteDraft_Click(object? sender, EventArgs e)
        {
            if (selectedQuizId == null) return;
            try
            {
                DbHelper.ExecuteProc("DeleteQuiz", new SqlParameter("@QuizID", selectedQuizId.Value));
                selectedQuizId = null;
                gridAssigned.DataSource = null;
                LoadQuizzes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAssign_Click(object? sender, EventArgs e)
        {
            if (selectedQuizId == null || cmbQuestionBank.SelectedValue == null) return;
            try
            {
                int qId = Convert.ToInt32(cmbQuestionBank.SelectedValue);
                DbHelper.ExecuteProc(
                    "AddQuestionToQuiz",
                    new SqlParameter("@QuizID", selectedQuizId.Value),
                    new SqlParameter("@QuestionID", qId),
                    new SqlParameter("@QuestionOrder", (int)numOrder.Value)
                );
                LoadQuizzes();
                LoadAssignedQuestions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Assign Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRemoveQuestion_Click(object? sender, EventArgs e)
        {
            if (selectedQuizId == null || gridAssigned.CurrentRow == null) return;
            try
            {
                int qId = Convert.ToInt32(gridAssigned.CurrentRow.Cells["QuestionID"].Value);
                DbHelper.Execute(
                    "DELETE FROM QUIZ_QUESTION WHERE QuizID = @QuizID AND QuestionID = @QuestionID",
                    new SqlParameter("@QuizID", selectedQuizId.Value),
                    new SqlParameter("@QuestionID", qId)
                );
                LoadQuizzes();
                LoadAssignedQuestions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Remove Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
