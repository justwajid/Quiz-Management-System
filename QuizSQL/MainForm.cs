using System.ComponentModel;

namespace QuizSQL
{
    public partial class MainForm : Form
    {
        public bool SignedOut { get; private set; } = false;
        private readonly Dictionary<string, Button> navButtons = new();

        public MainForm()
        {
            InitializeComponent();

            header.Paint += (_, e) =>
            {
                using var pen = new Pen(DbHelper.BorderGray);
                e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            var session = DbHelper.CurrentSession;
            if (session == null) return;

            Text = $"QuizSQL — {session.FullName} ({session.Role})";
            lblName.Text = session.FullName;
            lblRole.Text = $"{session.Role} · {(string.IsNullOrEmpty(session.Username) ? session.RollNumber : session.Username)}";
            lblHeaderUser.Text = $"{session.FullName} · {session.Role}";

            navButtons["dashboard"] = btnNavDashboard;
            navButtons["quizzes"] = btnNavQuizzes;
            navButtons["questions"] = btnNavQuestions;
            navButtons["students"] = btnNavStudents;
            navButtons["exam"] = btnNavExam;
            navButtons["results"] = btnNavResults;

            if (session.Role == "Student")
            {
                btnNavDashboard.Visible = false;
                btnNavQuizzes.Visible = false;
                btnNavQuestions.Visible = false;
                btnNavStudents.Visible = false;
                btnNavExam.Visible = true;
                btnNavResults.Text = "  My Results";
                NavigateTo("exam");
            }
            else
            {
                btnNavExam.Visible = false;
                btnNavStudents.Text = session.Role == "Admin" ? "  Students & Users" : "  Students";
                NavigateTo("dashboard");
            }
        }

        private void NavButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is string key)
            {
                NavigateTo(key);
            }
        }

        private void BtnSignOut_Click(object? sender, EventArgs e)
        {
            SignedOut = true;
            DbHelper.CurrentSession = null;
            Close();
        }

        public void NavigateTo(string key)
        {
            foreach (var kvp in navButtons)
            {
                bool active = kvp.Key == key;
                kvp.Value.BackColor = active ? DbHelper.IndigoPrimary : DbHelper.SlateDark;
                kvp.Value.ForeColor = active ? Color.White : Color.FromArgb(203, 213, 225);
                kvp.Value.Font = new Font("Segoe UI", 9.5f, active ? FontStyle.Bold : FontStyle.Regular);
            }

            if (navButtons.TryGetValue(key, out var activeBtn))
            {
                lblHeaderTitle.Text = activeBtn.Text.Trim();
            }

            pnlContent.Controls.Clear();
            Control view = key switch
            {
                "dashboard" => new Views.DashboardControl(this),
                "quizzes" => new Views.QuizzesControl(),
                "questions" => new Views.QuestionsControl(),
                "students" => new Views.StudentsControl(),
                "exam" => new Views.ExamPortalControl(this),
                "results" => new Views.ResultsControl(),
                _ => new Views.DashboardControl(this)
            };
            view.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(view);
        }
    }
}
