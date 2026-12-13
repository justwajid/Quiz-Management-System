using System.ComponentModel;
using Microsoft.Data.SqlClient;

namespace QuizSQL.Views
{
    public partial class StudentsControl : UserControl
    {
        public StudentsControl()
        {
            InitializeComponent();
            DbHelper.StyleGrid(gridStudents);
            DbHelper.StyleGrid(gridHistory);
            DbHelper.StyleGrid(gridUsers);
            cmbUserRole.SelectedIndex = 0;

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            if (DbHelper.CurrentSession?.Role != "Admin")
            {
                tabs.TabPages.Remove(tabUsers);
            }

            LoadStudents();
            if (DbHelper.CurrentSession?.Role == "Admin")
            {
                LoadUsers();
            }
        }

        private void StudentFilter_Changed(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            LoadStudents();
        }

        private void GridStudents_SelectionChanged(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            LoadSelectedStudentHistory();
        }

        private void LoadStudents()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string baseQuery = chkActiveOnly.Checked
                    ? "SELECT StudentID, RollNumber, FullName, Email, Class, 'Active' AS Status FROM dbo.fn_GetActiveStudents() "
                    : "SELECT StudentID, RollNumber, FullName, Email, Class, Status FROM STUDENT ";

                if (!string.IsNullOrEmpty(search))
                {
                    baseQuery += "WHERE RollNumber LIKE @S OR FullName LIKE @S OR Class LIKE @S ";
                    baseQuery += "ORDER BY StudentID DESC";
                    gridStudents.DataSource = DbHelper.Query(baseQuery, new SqlParameter("@S", $"%{search}%"));
                }
                else
                {
                    baseQuery += "ORDER BY StudentID DESC";
                    gridStudents.DataSource = DbHelper.Query(baseQuery);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSelectedStudentHistory()
        {
            if (gridStudents.CurrentRow == null) return;
            int stId = Convert.ToInt32(gridStudents.CurrentRow.Cells["StudentID"].Value);
            string name = Convert.ToString(gridStudents.CurrentRow.Cells["FullName"].Value) ?? "";

            int attempts = Convert.ToInt32(DbHelper.Scalar(
                "SELECT dbo.fn_GetStudentTotalAttempts(@StudentID)",
                new SqlParameter("@StudentID", stId)
            ) ?? 0);

            lblHistoryHeader.Text = $"{name} · {attempts} attempt(s)";
            gridHistory.DataSource = DbHelper.Query(
                "SELECT QuizTitle AS [Quiz], ObtainedMarks AS [Obtained], TotalMarks AS [Total], Percentage AS [%], ResultStatus AS [Outcome] " +
                "FROM dbo.fn_GetStudentDetailedResults(@StudentID) ORDER BY ResultDate DESC",
                new SqlParameter("@StudentID", stId)
            );
        }

        private void BtnAddStudent_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoll.Text) || string.IsNullOrWhiteSpace(txtStName.Text) ||
                string.IsNullOrWhiteSpace(txtStEmail.Text) || string.IsNullOrWhiteSpace(txtStClass.Text))
            {
                MessageBox.Show("All student fields are required.");
                return;
            }
            try
            {
                int uid = DbHelper.CurrentSession?.UserID ?? 1;
                DbHelper.ExecuteProc(
                    "AddStudent",
                    new SqlParameter("@UserID", uid),
                    new SqlParameter("@RollNumber", txtRoll.Text.Trim()),
                    new SqlParameter("@FullName", txtStName.Text.Trim()),
                    new SqlParameter("@Email", txtStEmail.Text.Trim()),
                    new SqlParameter("@Class", txtStClass.Text.Trim()),
                    new SqlParameter("@RegistrationDate", DateTime.Today),
                    new SqlParameter("@Status", "Active")
                );
                txtRoll.Clear();
                txtStName.Clear();
                txtStEmail.Clear();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Register Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnToggleStudent_Click(object? sender, EventArgs e)
        {
            if (gridStudents.CurrentRow == null) return;
            int id = Convert.ToInt32(gridStudents.CurrentRow.Cells["StudentID"].Value);
            string cur = Convert.ToString(gridStudents.CurrentRow.Cells["Status"].Value) ?? "Active";
            string next = cur == "Active" ? "Inactive" : "Active";
            try
            {
                DbHelper.ExecuteProc(
                    "UpdateStudentStatus",
                    new SqlParameter("@StudentID", id),
                    new SqlParameter("@Status", next)
                );
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDeleteStudent_Click(object? sender, EventArgs e)
        {
            if (gridStudents.CurrentRow == null) return;
            int id = Convert.ToInt32(gridStudents.CurrentRow.Cells["StudentID"].Value);
            try
            {
                DbHelper.Execute("DELETE FROM STUDENT WHERE StudentID = @Id", new SqlParameter("@Id", id));
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadUsers()
        {
            gridUsers.DataSource = DbHelper.Query(
                "SELECT UserID, Username, FullName, Email, Role, Status FROM [USER] ORDER BY UserID DESC"
            );
        }

        private void BtnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || txtPassword.Text.Length < 4 ||
                string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUserEmail.Text))
            {
                MessageBox.Show("Username, Password (min 4 chars), Full Name, and Email are required.");
                return;
            }
            try
            {
                DbHelper.ExecuteProc(
                    "AddUser",
                    new SqlParameter("@Username", txtUsername.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text),
                    new SqlParameter("@FullName", txtFullName.Text.Trim()),
                    new SqlParameter("@Email", txtUserEmail.Text.Trim()),
                    new SqlParameter("@Role", cmbUserRole.SelectedItem?.ToString() ?? "Teacher"),
                    new SqlParameter("@Status", "Active")
                );
                txtUsername.Clear();
                txtPassword.Clear();
                txtFullName.Clear();
                txtUserEmail.Clear();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Create User Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnToggleUser_Click(object? sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null) return;
            int id = Convert.ToInt32(gridUsers.CurrentRow.Cells["UserID"].Value);
            string cur = Convert.ToString(gridUsers.CurrentRow.Cells["Status"].Value) ?? "Active";
            string next = cur == "Active" ? "Inactive" : "Active";
            try
            {
                DbHelper.Execute(
                    "UPDATE [USER] SET Status = @Status WHERE UserID = @Id",
                    new SqlParameter("@Status", next),
                    new SqlParameter("@Id", id)
                );
                LoadUsers();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
