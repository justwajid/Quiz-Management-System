namespace QuizSQL
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.sidebar = new System.Windows.Forms.Panel();
            this.pnlSidebarNav = new System.Windows.Forms.Panel();
            this.btnNavResults = new System.Windows.Forms.Button();
            this.btnNavExam = new System.Windows.Forms.Button();
            this.btnNavStudents = new System.Windows.Forms.Button();
            this.btnNavQuestions = new System.Windows.Forms.Button();
            this.btnNavQuizzes = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.footer = new System.Windows.Forms.Panel();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.brandPanel = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.header = new System.Windows.Forms.Panel();
            this.lblHeaderUser = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.sidebar.SuspendLayout();
            this.pnlSidebarNav.SuspendLayout();
            this.footer.SuspendLayout();
            this.brandPanel.SuspendLayout();
            this.header.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.sidebar.Controls.Add(this.pnlSidebarNav);
            this.sidebar.Controls.Add(this.footer);
            this.sidebar.Controls.Add(this.brandPanel);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(230, 721);
            this.sidebar.TabIndex = 0;
            // 
            // pnlSidebarNav
            // 
            this.pnlSidebarNav.Controls.Add(this.btnNavResults);
            this.pnlSidebarNav.Controls.Add(this.btnNavExam);
            this.pnlSidebarNav.Controls.Add(this.btnNavStudents);
            this.pnlSidebarNav.Controls.Add(this.btnNavQuestions);
            this.pnlSidebarNav.Controls.Add(this.btnNavQuizzes);
            this.pnlSidebarNav.Controls.Add(this.btnNavDashboard);
            this.pnlSidebarNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSidebarNav.Location = new System.Drawing.Point(0, 58);
            this.pnlSidebarNav.Name = "pnlSidebarNav";
            this.pnlSidebarNav.Padding = new System.Windows.Forms.Padding(10);
            this.pnlSidebarNav.Size = new System.Drawing.Size(230, 559);
            this.pnlSidebarNav.TabIndex = 1;
            // 
            // btnNavResults
            // 
            this.btnNavResults.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnNavResults.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavResults.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavResults.FlatAppearance.BorderSize = 0;
            this.btnNavResults.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavResults.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNavResults.Location = new System.Drawing.Point(10, 210);
            this.btnNavResults.Name = "btnNavResults";
            this.btnNavResults.Size = new System.Drawing.Size(210, 40);
            this.btnNavResults.TabIndex = 5;
            this.btnNavResults.Tag = "results";
            this.btnNavResults.Text = "  Results";
            this.btnNavResults.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavResults.UseVisualStyleBackColor = false;
            this.btnNavResults.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavExam
            // 
            this.btnNavExam.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnNavExam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavExam.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavExam.FlatAppearance.BorderSize = 0;
            this.btnNavExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavExam.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNavExam.Location = new System.Drawing.Point(10, 170);
            this.btnNavExam.Name = "btnNavExam";
            this.btnNavExam.Size = new System.Drawing.Size(210, 40);
            this.btnNavExam.TabIndex = 4;
            this.btnNavExam.Tag = "exam";
            this.btnNavExam.Text = "  Exam Portal";
            this.btnNavExam.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavExam.UseVisualStyleBackColor = false;
            this.btnNavExam.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavStudents
            // 
            this.btnNavStudents.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnNavStudents.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavStudents.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavStudents.FlatAppearance.BorderSize = 0;
            this.btnNavStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavStudents.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNavStudents.Location = new System.Drawing.Point(10, 130);
            this.btnNavStudents.Name = "btnNavStudents";
            this.btnNavStudents.Size = new System.Drawing.Size(210, 40);
            this.btnNavStudents.TabIndex = 3;
            this.btnNavStudents.Tag = "students";
            this.btnNavStudents.Text = "  Students & Users";
            this.btnNavStudents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavStudents.UseVisualStyleBackColor = false;
            this.btnNavStudents.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavQuestions
            // 
            this.btnNavQuestions.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnNavQuestions.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavQuestions.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavQuestions.FlatAppearance.BorderSize = 0;
            this.btnNavQuestions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavQuestions.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNavQuestions.Location = new System.Drawing.Point(10, 90);
            this.btnNavQuestions.Name = "btnNavQuestions";
            this.btnNavQuestions.Size = new System.Drawing.Size(210, 40);
            this.btnNavQuestions.TabIndex = 2;
            this.btnNavQuestions.Tag = "questions";
            this.btnNavQuestions.Text = "  Question Bank";
            this.btnNavQuestions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavQuestions.UseVisualStyleBackColor = false;
            this.btnNavQuestions.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavQuizzes
            // 
            this.btnNavQuizzes.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnNavQuizzes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavQuizzes.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavQuizzes.FlatAppearance.BorderSize = 0;
            this.btnNavQuizzes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavQuizzes.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnNavQuizzes.Location = new System.Drawing.Point(10, 50);
            this.btnNavQuizzes.Name = "btnNavQuizzes";
            this.btnNavQuizzes.Size = new System.Drawing.Size(210, 40);
            this.btnNavQuizzes.TabIndex = 1;
            this.btnNavQuizzes.Tag = "quizzes";
            this.btnNavQuizzes.Text = "  Quizzes";
            this.btnNavQuizzes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavQuizzes.UseVisualStyleBackColor = false;
            this.btnNavQuizzes.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(10, 10);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(210, 40);
            this.btnNavDashboard.TabIndex = 0;
            this.btnNavDashboard.Tag = "dashboard";
            this.btnNavDashboard.Text = "  Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = false;
            this.btnNavDashboard.Click += new System.EventHandler(this.NavButton_Click);
            // 
            // footer
            // 
            this.footer.BackColor = System.Drawing.Color.FromArgb(10, 16, 30);
            this.footer.Controls.Add(this.btnSignOut);
            this.footer.Controls.Add(this.lblRole);
            this.footer.Controls.Add(this.lblName);
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Location = new System.Drawing.Point(0, 617);
            this.footer.Name = "footer";
            this.footer.Padding = new System.Windows.Forms.Padding(14);
            this.footer.Size = new System.Drawing.Size(230, 104);
            this.footer.TabIndex = 2;
            // 
            // btnSignOut
            // 
            this.btnSignOut.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FlatAppearance.BorderSize = 0;
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSignOut.ForeColor = System.Drawing.Color.White;
            this.btnSignOut.Location = new System.Drawing.Point(14, 60);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(202, 32);
            this.btnSignOut.TabIndex = 2;
            this.btnSignOut.Text = "Sign Out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            this.btnSignOut.Click += new System.EventHandler(this.BtnSignOut_Click);
            // 
            // lblRole
            // 
            this.lblRole.AutoEllipsis = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblRole.Location = new System.Drawing.Point(14, 34);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(202, 18);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Admin · admin.faculty";
            // 
            // lblName
            // 
            this.lblName.AutoEllipsis = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location = new System.Drawing.Point(14, 12);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(202, 20);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "User Name";
            // 
            // brandPanel
            // 
            this.brandPanel.Controls.Add(this.lblBrand);
            this.brandPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.brandPanel.Location = new System.Drawing.Point(0, 0);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Padding = new System.Windows.Forms.Padding(20, 16, 16, 12);
            this.brandPanel.Size = new System.Drawing.Size(230, 58);
            this.brandPanel.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(20, 16);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(194, 30);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "QuizSQL";
            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.White;
            this.header.Controls.Add(this.lblHeaderUser);
            this.header.Controls.Add(this.lblHeaderTitle);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(230, 0);
            this.header.Name = "header";
            this.header.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.header.Size = new System.Drawing.Size(994, 58);
            this.header.TabIndex = 1;
            // 
            // lblHeaderUser
            // 
            this.lblHeaderUser.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblHeaderUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHeaderUser.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblHeaderUser.Location = new System.Drawing.Point(630, 0);
            this.lblHeaderUser.Name = "lblHeaderUser";
            this.lblHeaderUser.Size = new System.Drawing.Size(340, 58);
            this.lblHeaderUser.TabIndex = 1;
            this.lblHeaderUser.Text = "User · Role";
            this.lblHeaderUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(320, 58);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Dashboard";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(230, 58);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(24);
            this.pnlContent.Size = new System.Drawing.Size(994, 663);
            this.pnlContent.TabIndex = 2;
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1224, 721);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.header);
            this.Controls.Add(this.sidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1024, 650);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QuizSQL";
            this.sidebar.ResumeLayout(false);
            this.pnlSidebarNav.ResumeLayout(false);
            this.footer.ResumeLayout(false);
            this.brandPanel.ResumeLayout(false);
            this.header.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel sidebar = null!;
        private System.Windows.Forms.Panel brandPanel = null!;
        private System.Windows.Forms.Label lblBrand = null!;
        private System.Windows.Forms.Panel footer = null!;
        private System.Windows.Forms.Label lblName = null!;
        private System.Windows.Forms.Label lblRole = null!;
        private System.Windows.Forms.Button btnSignOut = null!;
        private System.Windows.Forms.Panel pnlSidebarNav = null!;
        private System.Windows.Forms.Button btnNavDashboard = null!;
        private System.Windows.Forms.Button btnNavQuizzes = null!;
        private System.Windows.Forms.Button btnNavQuestions = null!;
        private System.Windows.Forms.Button btnNavStudents = null!;
        private System.Windows.Forms.Button btnNavExam = null!;
        private System.Windows.Forms.Button btnNavResults = null!;
        private System.Windows.Forms.Panel header = null!;
        private System.Windows.Forms.Label lblHeaderTitle = null!;
        private System.Windows.Forms.Label lblHeaderUser = null!;
        private System.Windows.Forms.Panel pnlContent = null!;
    }
}
