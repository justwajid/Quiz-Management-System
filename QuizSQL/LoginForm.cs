using System.ComponentModel;
using Microsoft.Data.SqlClient;

namespace QuizSQL
{
    public partial class LoginForm : Form
    {
        private bool connPanelOpen = false;

        public LoginForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            txtConnString.Text = DbHelper.ConnectionString;
            CheckDbConnection();
        }

        private void ChkShowSecret_CheckedChanged(object? sender, EventArgs e)
        {
            txtSecret.UseSystemPasswordChar = !chkShowSecret.Checked;
        }

        private void LnkConn_Click(object? sender, EventArgs e)
        {
            connPanelOpen = !connPanelOpen;
            pnlConnection.Visible = connPanelOpen;
        }

        private void BtnApplyConn_Click(object? sender, EventArgs e)
        {
            DbHelper.ConnectionString = txtConnString.Text.Trim();
            CheckDbConnection();
        }

        private void CheckDbConnection()
        {
            var (ok, message) = DbHelper.TestConnection();
            if (ok)
            {
                lblDbStatus.Text = "SQL Server Connected";
                lblDbStatus.ForeColor = DbHelper.EmeraldText;
                lblError.Visible = false;
            }
            else
            {
                lblDbStatus.Text = "SQL Server Offline (click SQL Connection)";
                lblDbStatus.ForeColor = DbHelper.RedText;
                ShowError("SQL connection failed: " + message);
            }
        }

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }

        private void BtnSignIn_Click(object? sender, EventArgs e)
        {
            lblError.Visible = false;
            string id = txtIdentifier.Text.Trim();
            string secret = txtSecret.Text.Trim();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(secret))
            {
                ShowError("Enter both Username/Roll Number and Password/Email.");
                return;
            }

            try
            {
                // 1. Check Admin / Teacher in [USER] table
                var userTable = DbHelper.Query(
                    "SELECT UserID, Username, Password, FullName, Email, Role, Status " +
                    "FROM [USER] WHERE Username = @Id OR Email = @Id",
                    new SqlParameter("@Id", id)
                );

                if (userTable.Rows.Count > 0)
                {
                    var row = userTable.Rows[0];
                    string dbPass = Convert.ToString(row["Password"]) ?? "";
                    string status = Convert.ToString(row["Status"]) ?? "";

                    if (!string.Equals(dbPass, secret, StringComparison.Ordinal))
                    {
                        ShowError("Invalid password. Please try again.");
                        return;
                    }
                    if (!string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
                    {
                        ShowError("This account is Inactive.");
                        return;
                    }

                    DbHelper.CurrentSession = new UserSession
                    {
                        Role = Convert.ToString(row["Role"]) ?? "Teacher",
                        UserID = Convert.ToInt32(row["UserID"]),
                        Username = Convert.ToString(row["Username"]) ?? "",
                        FullName = Convert.ToString(row["FullName"]) ?? "",
                        Email = Convert.ToString(row["Email"]) ?? ""
                    };

                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                // 2. Check Student in STUDENT table (RollNumber + Email)
                var studentTable = DbHelper.Query(
                    "SELECT StudentID, RollNumber, FullName, Email, Status " +
                    "FROM STUDENT WHERE RollNumber = @Roll AND Email = @Email",
                    new SqlParameter("@Roll", id),
                    new SqlParameter("@Email", secret)
                );

                if (studentTable.Rows.Count > 0)
                {
                    var row = studentTable.Rows[0];
                    string status = Convert.ToString(row["Status"]) ?? "";
                    if (!string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
                    {
                        ShowError("This student account is Inactive.");
                        return;
                    }

                    DbHelper.CurrentSession = new UserSession
                    {
                        Role = "Student",
                        StudentID = Convert.ToInt32(row["StudentID"]),
                        RollNumber = Convert.ToString(row["RollNumber"]) ?? "",
                        FullName = Convert.ToString(row["FullName"]) ?? "",
                        Email = Convert.ToString(row["Email"]) ?? ""
                    };

                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                ShowError("Invalid login credentials.");
            }
            catch (Exception ex)
            {
                ShowError("Login error: " + ex.Message);
            }
        }
    }
}
