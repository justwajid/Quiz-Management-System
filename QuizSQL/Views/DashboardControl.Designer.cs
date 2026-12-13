namespace QuizSQL.Views
{
    partial class DashboardControl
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
            this.topBar = new System.Windows.Forms.Panel();
            this.btnManage = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.kpiPanel = new System.Windows.Forms.TableLayoutPanel();
            this.cardKpi1 = new System.Windows.Forms.Panel();
            this.lblQuizzesSub = new System.Windows.Forms.Label();
            this.lblActiveQuizzes = new System.Windows.Forms.Label();
            this.lblKpi1Title = new System.Windows.Forms.Label();
            this.cardKpi2 = new System.Windows.Forms.Panel();
            this.lblStSub = new System.Windows.Forms.Label();
            this.lblActiveStudents = new System.Windows.Forms.Label();
            this.lblKpi2Title = new System.Windows.Forms.Label();
            this.cardKpi3 = new System.Windows.Forms.Panel();
            this.lblQSub = new System.Windows.Forms.Label();
            this.lblQuestions = new System.Windows.Forms.Label();
            this.lblKpi3Title = new System.Windows.Forms.Label();
            this.cardKpi4 = new System.Windows.Forms.Panel();
            this.lblSubmissionsSub = new System.Windows.Forms.Label();
            this.lblPassRate = new System.Windows.Forms.Label();
            this.lblKpi4Title = new System.Windows.Forms.Label();
            this.gridsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.leftCard = new System.Windows.Forms.Panel();
            this.gridSummary = new System.Windows.Forms.DataGridView();
            this.lblLeftTitle = new System.Windows.Forms.Label();
            this.rightCard = new System.Windows.Forms.Panel();
            this.gridRecent = new System.Windows.Forms.DataGridView();
            this.lblRightTitle = new System.Windows.Forms.Label();
            this.topBar.SuspendLayout();
            this.kpiPanel.SuspendLayout();
            this.cardKpi1.SuspendLayout();
            this.cardKpi2.SuspendLayout();
            this.cardKpi3.SuspendLayout();
            this.cardKpi4.SuspendLayout();
            this.gridsPanel.SuspendLayout();
            this.leftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSummary)).BeginInit();
            this.rightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecent)).BeginInit();
            this.SuspendLayout();
            // 
            // topBar
            // 
            this.topBar.Controls.Add(this.btnManage);
            this.topBar.Controls.Add(this.btnRefresh);
            this.topBar.Controls.Add(this.lblSub);
            this.topBar.Controls.Add(this.lblTitle);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(946, 58);
            this.topBar.TabIndex = 0;
            // 
            // btnManage
            // 
            this.btnManage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnManage.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnManage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManage.FlatAppearance.BorderSize = 0;
            this.btnManage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnManage.ForeColor = System.Drawing.Color.White;
            this.btnManage.Location = new System.Drawing.Point(801, 10);
            this.btnManage.Name = "btnManage";
            this.btnManage.Size = new System.Drawing.Size(145, 34);
            this.btnManage.TabIndex = 3;
            this.btnManage.Text = "+ Manage Quizzes";
            this.btnManage.UseVisualStyleBackColor = false;
            this.btnManage.Click += new System.EventHandler(this.BtnManage_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnRefresh.Location = new System.Drawing.Point(699, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(92, 34);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(0, 30);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(417, 17);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Assessment performance, active quizzes, and recent student grading activity.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(202, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Academic Overview";
            // 
            // kpiPanel
            // 
            this.kpiPanel.ColumnCount = 4;
            this.kpiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.kpiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.kpiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.kpiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.kpiPanel.Controls.Add(this.cardKpi1, 0, 0);
            this.kpiPanel.Controls.Add(this.cardKpi2, 1, 0);
            this.kpiPanel.Controls.Add(this.cardKpi3, 2, 0);
            this.kpiPanel.Controls.Add(this.cardKpi4, 3, 0);
            this.kpiPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.kpiPanel.Location = new System.Drawing.Point(0, 58);
            this.kpiPanel.Name = "kpiPanel";
            this.kpiPanel.Padding = new System.Windows.Forms.Padding(0, 8, 0, 12);
            this.kpiPanel.RowCount = 1;
            this.kpiPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kpiPanel.Size = new System.Drawing.Size(946, 112);
            this.kpiPanel.TabIndex = 1;
            // 
            // cardKpi1
            // 
            this.cardKpi1.BackColor = System.Drawing.Color.White;
            this.cardKpi1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardKpi1.Controls.Add(this.lblQuizzesSub);
            this.cardKpi1.Controls.Add(this.lblActiveQuizzes);
            this.cardKpi1.Controls.Add(this.lblKpi1Title);
            this.cardKpi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardKpi1.Location = new System.Drawing.Point(0, 8);
            this.cardKpi1.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardKpi1.Name = "cardKpi1";
            this.cardKpi1.Size = new System.Drawing.Size(224, 92);
            this.cardKpi1.TabIndex = 0;
            // 
            // lblQuizzesSub
            // 
            this.lblQuizzesSub.AutoSize = true;
            this.lblQuizzesSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblQuizzesSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblQuizzesSub.Location = new System.Drawing.Point(14, 68);
            this.lblQuizzesSub.Name = "lblQuizzesSub";
            this.lblQuizzesSub.Size = new System.Drawing.Size(80, 15);
            this.lblQuizzesSub.TabIndex = 2;
            this.lblQuizzesSub.Text = "0 total created";
            // 
            // lblActiveQuizzes
            // 
            this.lblActiveQuizzes.AutoSize = true;
            this.lblActiveQuizzes.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblActiveQuizzes.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblActiveQuizzes.Location = new System.Drawing.Point(12, 32);
            this.lblActiveQuizzes.Name = "lblActiveQuizzes";
            this.lblActiveQuizzes.Size = new System.Drawing.Size(34, 32);
            this.lblActiveQuizzes.TabIndex = 1;
            this.lblActiveQuizzes.Text = "--";
            // 
            // lblKpi1Title
            // 
            this.lblKpi1Title.AutoSize = true;
            this.lblKpi1Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi1Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpi1Title.Location = new System.Drawing.Point(14, 10);
            this.lblKpi1Title.Name = "lblKpi1Title";
            this.lblKpi1Title.Size = new System.Drawing.Size(92, 15);
            this.lblKpi1Title.TabIndex = 0;
            this.lblKpi1Title.Text = "Active Quizzes";
            // 
            // cardKpi2
            // 
            this.cardKpi2.BackColor = System.Drawing.Color.White;
            this.cardKpi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardKpi2.Controls.Add(this.lblStSub);
            this.cardKpi2.Controls.Add(this.lblActiveStudents);
            this.cardKpi2.Controls.Add(this.lblKpi2Title);
            this.cardKpi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardKpi2.Location = new System.Drawing.Point(236, 8);
            this.cardKpi2.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardKpi2.Name = "cardKpi2";
            this.cardKpi2.Size = new System.Drawing.Size(224, 92);
            this.cardKpi2.TabIndex = 1;
            // 
            // lblStSub
            // 
            this.lblStSub.AutoSize = true;
            this.lblStSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStSub.Location = new System.Drawing.Point(14, 68);
            this.lblStSub.Name = "lblStSub";
            this.lblStSub.Size = new System.Drawing.Size(102, 15);
            this.lblStSub.TabIndex = 2;
            this.lblStSub.Text = "Enrolled in roster";
            // 
            // lblActiveStudents
            // 
            this.lblActiveStudents.AutoSize = true;
            this.lblActiveStudents.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblActiveStudents.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblActiveStudents.Location = new System.Drawing.Point(12, 32);
            this.lblActiveStudents.Name = "lblActiveStudents";
            this.lblActiveStudents.Size = new System.Drawing.Size(34, 32);
            this.lblActiveStudents.TabIndex = 1;
            this.lblActiveStudents.Text = "--";
            // 
            // lblKpi2Title
            // 
            this.lblKpi2Title.AutoSize = true;
            this.lblKpi2Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi2Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpi2Title.Location = new System.Drawing.Point(14, 10);
            this.lblKpi2Title.Name = "lblKpi2Title";
            this.lblKpi2Title.Size = new System.Drawing.Size(96, 15);
            this.lblKpi2Title.TabIndex = 0;
            this.lblKpi2Title.Text = "Active Students";
            // 
            // cardKpi3
            // 
            this.cardKpi3.BackColor = System.Drawing.Color.White;
            this.cardKpi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardKpi3.Controls.Add(this.lblQSub);
            this.cardKpi3.Controls.Add(this.lblQuestions);
            this.cardKpi3.Controls.Add(this.lblKpi3Title);
            this.cardKpi3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardKpi3.Location = new System.Drawing.Point(472, 8);
            this.cardKpi3.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardKpi3.Name = "cardKpi3";
            this.cardKpi3.Size = new System.Drawing.Size(224, 92);
            this.cardKpi3.TabIndex = 2;
            // 
            // lblQSub
            // 
            this.lblQSub.AutoSize = true;
            this.lblQSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblQSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblQSub.Location = new System.Drawing.Point(14, 68);
            this.lblQSub.Name = "lblQSub";
            this.lblQSub.Size = new System.Drawing.Size(121, 15);
            this.lblQSub.TabIndex = 2;
            this.lblQSub.Text = "Multiple-choice items";
            // 
            // lblQuestions
            // 
            this.lblQuestions.AutoSize = true;
            this.lblQuestions.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblQuestions.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblQuestions.Location = new System.Drawing.Point(12, 32);
            this.lblQuestions.Name = "lblQuestions";
            this.lblQuestions.Size = new System.Drawing.Size(34, 32);
            this.lblQuestions.TabIndex = 1;
            this.lblQuestions.Text = "--";
            // 
            // lblKpi3Title
            // 
            this.lblKpi3Title.AutoSize = true;
            this.lblKpi3Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi3Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpi3Title.Location = new System.Drawing.Point(14, 10);
            this.lblKpi3Title.Name = "lblKpi3Title";
            this.lblKpi3Title.Size = new System.Drawing.Size(91, 15);
            this.lblKpi3Title.TabIndex = 0;
            this.lblKpi3Title.Text = "Question Bank";
            // 
            // cardKpi4
            // 
            this.cardKpi4.BackColor = System.Drawing.Color.White;
            this.cardKpi4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardKpi4.Controls.Add(this.lblSubmissionsSub);
            this.cardKpi4.Controls.Add(this.lblPassRate);
            this.cardKpi4.Controls.Add(this.lblKpi4Title);
            this.cardKpi4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardKpi4.Location = new System.Drawing.Point(708, 8);
            this.cardKpi4.Margin = new System.Windows.Forms.Padding(0);
            this.cardKpi4.Name = "cardKpi4";
            this.cardKpi4.Size = new System.Drawing.Size(238, 92);
            this.cardKpi4.TabIndex = 3;
            // 
            // lblSubmissionsSub
            // 
            this.lblSubmissionsSub.AutoSize = true;
            this.lblSubmissionsSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubmissionsSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubmissionsSub.Location = new System.Drawing.Point(14, 68);
            this.lblSubmissionsSub.Name = "lblSubmissionsSub";
            this.lblSubmissionsSub.Size = new System.Drawing.Size(113, 15);
            this.lblSubmissionsSub.TabIndex = 2;
            this.lblSubmissionsSub.Text = "0 graded submissions";
            // 
            // lblPassRate
            // 
            this.lblPassRate.AutoSize = true;
            this.lblPassRate.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPassRate.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblPassRate.Location = new System.Drawing.Point(12, 32);
            this.lblPassRate.Name = "lblPassRate";
            this.lblPassRate.Size = new System.Drawing.Size(34, 32);
            this.lblPassRate.TabIndex = 1;
            this.lblPassRate.Text = "--";
            // 
            // lblKpi4Title
            // 
            this.lblKpi4Title.AutoSize = true;
            this.lblKpi4Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpi4Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblKpi4Title.Location = new System.Drawing.Point(14, 10);
            this.lblKpi4Title.Name = "lblKpi4Title";
            this.lblKpi4Title.Size = new System.Drawing.Size(108, 15);
            this.lblKpi4Title.TabIndex = 0;
            this.lblKpi4Title.Text = "Overall Pass Rate";
            // 
            // gridsPanel
            // 
            this.gridsPanel.ColumnCount = 2;
            this.gridsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.gridsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.gridsPanel.Controls.Add(this.leftCard, 0, 0);
            this.gridsPanel.Controls.Add(this.rightCard, 1, 0);
            this.gridsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridsPanel.Location = new System.Drawing.Point(0, 170);
            this.gridsPanel.Name = "gridsPanel";
            this.gridsPanel.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.gridsPanel.RowCount = 1;
            this.gridsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.gridsPanel.Size = new System.Drawing.Size(946, 445);
            this.gridsPanel.TabIndex = 2;
            // 
            // leftCard
            // 
            this.leftCard.BackColor = System.Drawing.Color.White;
            this.leftCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.leftCard.Controls.Add(this.gridSummary);
            this.leftCard.Controls.Add(this.lblLeftTitle);
            this.leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftCard.Location = new System.Drawing.Point(0, 6);
            this.leftCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.leftCard.Name = "leftCard";
            this.leftCard.Padding = new System.Windows.Forms.Padding(12);
            this.leftCard.Size = new System.Drawing.Size(536, 439);
            this.leftCard.TabIndex = 0;
            // 
            // gridSummary
            // 
            this.gridSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSummary.Location = new System.Drawing.Point(12, 42);
            this.gridSummary.Name = "gridSummary";
            this.gridSummary.Size = new System.Drawing.Size(510, 383);
            this.gridSummary.TabIndex = 1;
            // 
            // lblLeftTitle
            // 
            this.lblLeftTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLeftTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLeftTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblLeftTitle.Location = new System.Drawing.Point(12, 12);
            this.lblLeftTitle.Name = "lblLeftTitle";
            this.lblLeftTitle.Size = new System.Drawing.Size(510, 30);
            this.lblLeftTitle.TabIndex = 0;
            this.lblLeftTitle.Text = "Quiz Performance Summary";
            // 
            // rightCard
            // 
            this.rightCard.BackColor = System.Drawing.Color.White;
            this.rightCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rightCard.Controls.Add(this.gridRecent);
            this.rightCard.Controls.Add(this.lblRightTitle);
            this.rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightCard.Location = new System.Drawing.Point(548, 6);
            this.rightCard.Margin = new System.Windows.Forms.Padding(0);
            this.rightCard.Name = "rightCard";
            this.rightCard.Padding = new System.Windows.Forms.Padding(12);
            this.rightCard.Size = new System.Drawing.Size(398, 439);
            this.rightCard.TabIndex = 1;
            // 
            // gridRecent
            // 
            this.gridRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRecent.Location = new System.Drawing.Point(12, 42);
            this.gridRecent.Name = "gridRecent";
            this.gridRecent.Size = new System.Drawing.Size(372, 383);
            this.gridRecent.TabIndex = 1;
            // 
            // lblRightTitle
            // 
            this.lblRightTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRightTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRightTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblRightTitle.Location = new System.Drawing.Point(12, 12);
            this.lblRightTitle.Name = "lblRightTitle";
            this.lblRightTitle.Size = new System.Drawing.Size(372, 30);
            this.lblRightTitle.TabIndex = 0;
            this.lblRightTitle.Text = "Recent Graded Results";
            // 
            // DashboardControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.Add(this.gridsPanel);
            this.Controls.Add(this.kpiPanel);
            this.Controls.Add(this.topBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "DashboardControl";
            this.Size = new System.Drawing.Size(946, 615);
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.kpiPanel.ResumeLayout(false);
            this.cardKpi1.ResumeLayout(false);
            this.cardKpi1.PerformLayout();
            this.cardKpi2.ResumeLayout(false);
            this.cardKpi2.PerformLayout();
            this.cardKpi3.ResumeLayout(false);
            this.cardKpi3.PerformLayout();
            this.cardKpi4.ResumeLayout(false);
            this.cardKpi4.PerformLayout();
            this.gridsPanel.ResumeLayout(false);
            this.leftCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSummary)).EndInit();
            this.rightCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRecent)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel topBar = null!;
        private System.Windows.Forms.Label lblTitle = null!;
        private System.Windows.Forms.Label lblSub = null!;
        private System.Windows.Forms.Button btnRefresh = null!;
        private System.Windows.Forms.Button btnManage = null!;
        private System.Windows.Forms.TableLayoutPanel kpiPanel = null!;
        private System.Windows.Forms.Panel cardKpi1 = null!;
        private System.Windows.Forms.Label lblKpi1Title = null!;
        private System.Windows.Forms.Label lblActiveQuizzes = null!;
        private System.Windows.Forms.Label lblQuizzesSub = null!;
        private System.Windows.Forms.Panel cardKpi2 = null!;
        private System.Windows.Forms.Label lblKpi2Title = null!;
        private System.Windows.Forms.Label lblActiveStudents = null!;
        private System.Windows.Forms.Label lblStSub = null!;
        private System.Windows.Forms.Panel cardKpi3 = null!;
        private System.Windows.Forms.Label lblKpi3Title = null!;
        private System.Windows.Forms.Label lblQuestions = null!;
        private System.Windows.Forms.Label lblQSub = null!;
        private System.Windows.Forms.Panel cardKpi4 = null!;
        private System.Windows.Forms.Label lblKpi4Title = null!;
        private System.Windows.Forms.Label lblPassRate = null!;
        private System.Windows.Forms.Label lblSubmissionsSub = null!;
        private System.Windows.Forms.TableLayoutPanel gridsPanel = null!;
        private System.Windows.Forms.Panel leftCard = null!;
        private System.Windows.Forms.Label lblLeftTitle = null!;
        private System.Windows.Forms.DataGridView gridSummary = null!;
        private System.Windows.Forms.Panel rightCard = null!;
        private System.Windows.Forms.Label lblRightTitle = null!;
        private System.Windows.Forms.DataGridView gridRecent = null!;
    }
}
