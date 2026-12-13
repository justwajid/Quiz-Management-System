using System.ComponentModel;
using Microsoft.Data.SqlClient;

namespace QuizSQL.Views
{
    public partial class QuestionsControl : UserControl
    {
        private int? editingQuestionId = null;

        public QuestionsControl()
        {
            InitializeComponent();
            DbHelper.StyleGrid(gridQuestions);
            cmbCorrect.SelectedIndex = 0;
            cmbFilterMode.SelectedIndex = 0;

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            LoadTeachers();
            LoadQuestions();
        }

        private void CmbFilterMode_SelectedIndexChanged(object? sender, EventArgs e)
        {
            cmbTeacher.Visible = cmbFilterMode.SelectedIndex == 1;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            LoadQuestions();
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            LoadQuestions();
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearForm();
        }

        private void LoadTeachers()
        {
            try
            {
                var dt = DbHelper.Query("SELECT UserID, FullName + ' (' + Role + ')' AS Name FROM [USER] ORDER BY UserID");
                cmbTeacher.DisplayMember = "Name";
                cmbTeacher.ValueMember = "UserID";
                cmbTeacher.DataSource = dt;
            }
            catch { }
        }

        private void LoadQuestions()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                if (cmbFilterMode.SelectedIndex == 1 && cmbTeacher.SelectedValue != null)
                {
                    int uid = Convert.ToInt32(cmbTeacher.SelectedValue);
                    string sql = "SELECT QuestionID, QuestionText AS [Question], CorrectOption AS [Key], Marks, UsageCount AS [Quiz Usage] " +
                                 "FROM dbo.fn_GetTeacherQuestionBank(@UserID) " +
                                 (string.IsNullOrEmpty(search) ? "" : "WHERE QuestionText LIKE @Search ") +
                                 "ORDER BY QuestionID DESC";
                    var p = string.IsNullOrEmpty(search)
                        ? new[] { new SqlParameter("@UserID", uid) }
                        : new[] { new SqlParameter("@UserID", uid), new SqlParameter("@Search", $"%{search}%") };
                    gridQuestions.DataSource = DbHelper.Query(sql, p);
                }
                else
                {
                    string sql = "SELECT QuestionID, QuestionText AS [Question], OptionA, OptionB, OptionC, OptionD, CorrectOption AS [Key], Marks " +
                                 "FROM QUESTION " +
                                 (string.IsNullOrEmpty(search) ? "" : "WHERE QuestionText LIKE @Search ") +
                                 "ORDER BY QuestionID DESC";
                    gridQuestions.DataSource = string.IsNullOrEmpty(search)
                        ? DbHelper.Query(sql)
                        : DbHelper.Query(sql, new SqlParameter("@Search", $"%{search}%"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            editingQuestionId = null;
            txtPrompt.Clear();
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            txtD.Clear();
            cmbCorrect.SelectedIndex = 0;
            numMarks.Value = 2;
            btnSave.Text = "+ Save Question";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrompt.Text) || string.IsNullOrWhiteSpace(txtA.Text) ||
                string.IsNullOrWhiteSpace(txtB.Text) || string.IsNullOrWhiteSpace(txtC.Text) ||
                string.IsNullOrWhiteSpace(txtD.Text))
            {
                MessageBox.Show("Please fill the question prompt and all four options.");
                return;
            }

            string correct = new[] { "A", "B", "C", "D" }[cmbCorrect.SelectedIndex];
            try
            {
                if (editingQuestionId == null)
                {
                    int uid = DbHelper.CurrentSession?.UserID ?? 1;
                    DbHelper.ExecuteProc(
                        "AddQuestion",
                        new SqlParameter("@UserID", uid),
                        new SqlParameter("@QuestionText", txtPrompt.Text.Trim()),
                        new SqlParameter("@OptionA", txtA.Text.Trim()),
                        new SqlParameter("@OptionB", txtB.Text.Trim()),
                        new SqlParameter("@OptionC", txtC.Text.Trim()),
                        new SqlParameter("@OptionD", txtD.Text.Trim()),
                        new SqlParameter("@CorrectOption", correct),
                        new SqlParameter("@Marks", (int)numMarks.Value)
                    );
                }
                else
                {
                    DbHelper.Execute(
                        "UPDATE QUESTION SET QuestionText=@Q, OptionA=@A, OptionB=@B, OptionC=@C, OptionD=@D, CorrectOption=@Key, Marks=@M WHERE QuestionID=@Id",
                        new SqlParameter("@Q", txtPrompt.Text.Trim()),
                        new SqlParameter("@A", txtA.Text.Trim()),
                        new SqlParameter("@B", txtB.Text.Trim()),
                        new SqlParameter("@C", txtC.Text.Trim()),
                        new SqlParameter("@D", txtD.Text.Trim()),
                        new SqlParameter("@Key", correct),
                        new SqlParameter("@M", (int)numMarks.Value),
                        new SqlParameter("@Id", editingQuestionId.Value)
                    );
                }
                ClearForm();
                LoadQuestions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEditSel_Click(object? sender, EventArgs e)
        {
            if (gridQuestions.CurrentRow == null) return;
            int id = Convert.ToInt32(gridQuestions.CurrentRow.Cells["QuestionID"].Value);
            var dt = DbHelper.Query("SELECT * FROM QUESTION WHERE QuestionID = @Id", new SqlParameter("@Id", id));
            if (dt.Rows.Count == 0) return;
            var r = dt.Rows[0];

            editingQuestionId = id;
            txtPrompt.Text = Convert.ToString(r["QuestionText"]) ?? "";
            txtA.Text = Convert.ToString(r["OptionA"]) ?? "";
            txtB.Text = Convert.ToString(r["OptionB"]) ?? "";
            txtC.Text = Convert.ToString(r["OptionC"]) ?? "";
            txtD.Text = Convert.ToString(r["OptionD"]) ?? "";
            string key = Convert.ToString(r["CorrectOption"]) ?? "A";
            cmbCorrect.SelectedIndex = key switch { "B" => 1, "C" => 2, "D" => 3, _ => 0 };
            numMarks.Value = Convert.ToInt32(r["Marks"]);
            btnSave.Text = $"Update #{id}";
        }

        private void BtnDelSel_Click(object? sender, EventArgs e)
        {
            if (gridQuestions.CurrentRow == null) return;
            int id = Convert.ToInt32(gridQuestions.CurrentRow.Cells["QuestionID"].Value);
            try
            {
                DbHelper.Execute("DELETE FROM QUESTION WHERE QuestionID = @Id", new SqlParameter("@Id", id));
                LoadQuestions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
