namespace QuizSQL.Views
{
    partial class ExamPortalControl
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
            this.components = new System.ComponentModel.Container();
            this.pnlLobby = new System.Windows.Forms.Panel();
            this.resumeCard = new System.Windows.Forms.Panel();
            this.gridInProgress = new System.Windows.Forms.DataGridView();
            this.topResume = new System.Windows.Forms.Panel();
            this.btnResume = new System.Windows.Forms.Button();
            this.lblRes = new System.Windows.Forms.Label();
            this.lobbySpacer = new System.Windows.Forms.Panel();
            this.startCard = new System.Windows.Forms.Panel();
            this.btnStart = new System.Windows.Forms.Button();
            this.cmbQuizzes = new System.Windows.Forms.ComboBox();
            this.lblQuiz = new System.Windows.Forms.Label();
            this.lblStart = new System.Windows.Forms.Label();
            this.pnlExam = new System.Windows.Forms.Panel();
            this.questionCard = new System.Windows.Forms.Panel();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.rbD = new System.Windows.Forms.RadioButton();
            this.rbC = new System.Windows.Forms.RadioButton();
            this.rbB = new System.Windows.Forms.RadioButton();
            this.rbA = new System.Windows.Forms.RadioButton();
            this.lblQuestionText = new System.Windows.Forms.Label();
            this.lblQuestionMeta = new System.Windows.Forms.Label();
            this.examSpacer = new System.Windows.Forms.Panel();
            this.headerCard = new System.Windows.Forms.Panel();
            this.progressExam = new System.Windows.Forms.ProgressBar();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblExamTitle = new System.Windows.Forms.Label();
            this.pnlCompleted = new System.Windows.Forms.Panel();
            this.completedCard = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewAll = new System.Windows.Forms.Button();
            this.lblResultSummary = new System.Windows.Forms.Label();
            this.lblDone = new System.Windows.Forms.Label();
            this.countdownTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlLobby.SuspendLayout();
            this.resumeCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridInProgress)).BeginInit();
            this.topResume.SuspendLayout();
            this.startCard.SuspendLayout();
            this.pnlExam.SuspendLayout();
            this.questionCard.SuspendLayout();
            this.headerCard.SuspendLayout();
            this.pnlCompleted.SuspendLayout();
            this.completedCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLobby
            // 
            this.pnlLobby.Controls.Add(this.resumeCard);
            this.pnlLobby.Controls.Add(this.lobbySpacer);
            this.pnlLobby.Controls.Add(this.startCard);
            this.pnlLobby.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLobby.Location = new System.Drawing.Point(0, 0);
            this.pnlLobby.Name = "pnlLobby";
            this.pnlLobby.Size = new System.Drawing.Size(946, 615);
            this.pnlLobby.TabIndex = 0;
            // 
            // resumeCard
            // 
            this.resumeCard.BackColor = System.Drawing.Color.White;
            this.resumeCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.resumeCard.Controls.Add(this.gridInProgress);
            this.resumeCard.Controls.Add(this.topResume);
            this.resumeCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resumeCard.Location = new System.Drawing.Point(0, 164);
            this.resumeCard.Name = "resumeCard";
            this.resumeCard.Padding = new System.Windows.Forms.Padding(16);
            this.resumeCard.Size = new System.Drawing.Size(946, 451);
            this.resumeCard.TabIndex = 2;
            // 
            // gridInProgress
            // 
            this.gridInProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridInProgress.Location = new System.Drawing.Point(16, 56);
            this.gridInProgress.Name = "gridInProgress";
            this.gridInProgress.Size = new System.Drawing.Size(912, 377);
            this.gridInProgress.TabIndex = 1;
            // 
            // topResume
            // 
            this.topResume.Controls.Add(this.btnResume);
            this.topResume.Controls.Add(this.lblRes);
            this.topResume.Dock = System.Windows.Forms.DockStyle.Top;
            this.topResume.Location = new System.Drawing.Point(16, 16);
            this.topResume.Name = "topResume";
            this.topResume.Size = new System.Drawing.Size(912, 40);
            this.topResume.TabIndex = 0;
            // 
            // btnResume
            // 
            this.btnResume.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnResume.FlatAppearance.BorderSize = 0;
            this.btnResume.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResume.ForeColor = System.Drawing.Color.White;
            this.btnResume.Location = new System.Drawing.Point(210, 4);
            this.btnResume.Name = "btnResume";
            this.btnResume.Size = new System.Drawing.Size(185, 30);
            this.btnResume.TabIndex = 1;
            this.btnResume.Text = "Resume Selected Attempt";
            this.btnResume.UseVisualStyleBackColor = false;
            this.btnResume.Click += new System.EventHandler(this.BtnResume_Click);
            // 
            // lblRes
            // 
            this.lblRes.AutoSize = true;
            this.lblRes.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRes.Location = new System.Drawing.Point(0, 8);
            this.lblRes.Name = "lblRes";
            this.lblRes.Size = new System.Drawing.Size(156, 19);
            this.lblRes.TabIndex = 0;
            this.lblRes.Text = "In-Progress Attempts";
            // 
            // lobbySpacer
            // 
            this.lobbySpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.lobbySpacer.Location = new System.Drawing.Point(0, 148);
            this.lobbySpacer.Name = "lobbySpacer";
            this.lobbySpacer.Size = new System.Drawing.Size(946, 16);
            this.lobbySpacer.TabIndex = 1;
            // 
            // startCard
            // 
            this.startCard.BackColor = System.Drawing.Color.White;
            this.startCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.startCard.Controls.Add(this.btnStart);
            this.startCard.Controls.Add(this.cmbQuizzes);
            this.startCard.Controls.Add(this.lblQuiz);
            this.startCard.Controls.Add(this.lblStart);
            this.startCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.startCard.Location = new System.Drawing.Point(0, 0);
            this.startCard.Name = "startCard";
            this.startCard.Padding = new System.Windows.Forms.Padding(20);
            this.startCard.Size = new System.Drawing.Size(946, 148);
            this.startCard.TabIndex = 0;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(456, 73);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(165, 32);
            this.btnStart.TabIndex = 3;
            this.btnStart.Text = "Start Quiz Attempt";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.BtnStart_Click);
            // 
            // cmbQuizzes
            // 
            this.cmbQuizzes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuizzes.FormattingEnabled = true;
            this.cmbQuizzes.Location = new System.Drawing.Point(20, 76);
            this.cmbQuizzes.Name = "cmbQuizzes";
            this.cmbQuizzes.Size = new System.Drawing.Size(420, 25);
            this.cmbQuizzes.TabIndex = 2;
            // 
            // lblQuiz
            // 
            this.lblQuiz.AutoSize = true;
            this.lblQuiz.Location = new System.Drawing.Point(20, 54);
            this.lblQuiz.Name = "lblQuiz";
            this.lblQuiz.Size = new System.Drawing.Size(123, 17);
            this.lblQuiz.TabIndex = 1;
            this.lblQuiz.Text = "Select Active Quiz:";
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStart.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblStart.Location = new System.Drawing.Point(20, 16);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(192, 21);
            this.lblStart.TabIndex = 0;
            this.lblStart.Text = "Start New Quiz Attempt";
            // 
            // pnlExam
            // 
            this.pnlExam.Controls.Add(this.questionCard);
            this.pnlExam.Controls.Add(this.examSpacer);
            this.pnlExam.Controls.Add(this.headerCard);
            this.pnlExam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlExam.Location = new System.Drawing.Point(0, 0);
            this.pnlExam.Name = "pnlExam";
            this.pnlExam.Size = new System.Drawing.Size(946, 615);
            this.pnlExam.TabIndex = 1;
            // 
            // questionCard
            // 
            this.questionCard.BackColor = System.Drawing.Color.White;
            this.questionCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.questionCard.Controls.Add(this.btnNext);
            this.questionCard.Controls.Add(this.btnPrev);
            this.questionCard.Controls.Add(this.rbD);
            this.questionCard.Controls.Add(this.rbC);
            this.questionCard.Controls.Add(this.rbB);
            this.questionCard.Controls.Add(this.rbA);
            this.questionCard.Controls.Add(this.lblQuestionText);
            this.questionCard.Controls.Add(this.lblQuestionMeta);
            this.questionCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.questionCard.Location = new System.Drawing.Point(0, 92);
            this.questionCard.Name = "questionCard";
            this.questionCard.Padding = new System.Windows.Forms.Padding(26);
            this.questionCard.Size = new System.Drawing.Size(946, 523);
            this.questionCard.TabIndex = 2;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(155, 355);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(115, 34);
            this.btnNext.TabIndex = 7;
            this.btnNext.Text = "Next →";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.BtnNext_Click);
            // 
            // btnPrev
            // 
            this.btnPrev.BackColor = System.Drawing.Color.White;
            this.btnPrev.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnPrev.Location = new System.Drawing.Point(26, 355);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(115, 34);
            this.btnPrev.TabIndex = 6;
            this.btnPrev.Text = "← Previous";
            this.btnPrev.UseVisualStyleBackColor = false;
            this.btnPrev.Click += new System.EventHandler(this.BtnPrev_Click);
            // 
            // rbD
            // 
            this.rbD.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbD.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rbD.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.rbD.Location = new System.Drawing.Point(26, 280);
            this.rbD.Name = "rbD";
            this.rbD.Size = new System.Drawing.Size(760, 38);
            this.rbD.TabIndex = 5;
            this.rbD.Tag = "D";
            this.rbD.Text = "D. Option D";
            this.rbD.UseVisualStyleBackColor = true;
            this.rbD.CheckedChanged += new System.EventHandler(this.Option_CheckedChanged);
            // 
            // rbC
            // 
            this.rbC.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbC.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rbC.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.rbC.Location = new System.Drawing.Point(26, 230);
            this.rbC.Name = "rbC";
            this.rbC.Size = new System.Drawing.Size(760, 38);
            this.rbC.TabIndex = 4;
            this.rbC.Tag = "C";
            this.rbC.Text = "C. Option C";
            this.rbC.UseVisualStyleBackColor = true;
            this.rbC.CheckedChanged += new System.EventHandler(this.Option_CheckedChanged);
            // 
            // rbB
            // 
            this.rbB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbB.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rbB.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.rbB.Location = new System.Drawing.Point(26, 180);
            this.rbB.Name = "rbB";
            this.rbB.Size = new System.Drawing.Size(760, 38);
            this.rbB.TabIndex = 3;
            this.rbB.Tag = "B";
            this.rbB.Text = "B. Option B";
            this.rbB.UseVisualStyleBackColor = true;
            this.rbB.CheckedChanged += new System.EventHandler(this.Option_CheckedChanged);
            // 
            // rbA
            // 
            this.rbA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbA.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rbA.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.rbA.Location = new System.Drawing.Point(26, 130);
            this.rbA.Name = "rbA";
            this.rbA.Size = new System.Drawing.Size(760, 38);
            this.rbA.TabIndex = 2;
            this.rbA.Tag = "A";
            this.rbA.Text = "A. Option A";
            this.rbA.UseVisualStyleBackColor = true;
            this.rbA.CheckedChanged += new System.EventHandler(this.Option_CheckedChanged);
            // 
            // lblQuestionText
            // 
            this.lblQuestionText.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblQuestionText.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblQuestionText.Location = new System.Drawing.Point(26, 54);
            this.lblQuestionText.Name = "lblQuestionText";
            this.lblQuestionText.Size = new System.Drawing.Size(760, 62);
            this.lblQuestionText.TabIndex = 1;
            this.lblQuestionText.Text = "Question statement appears here...";
            // 
            // lblQuestionMeta
            // 
            this.lblQuestionMeta.AutoSize = true;
            this.lblQuestionMeta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblQuestionMeta.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblQuestionMeta.Location = new System.Drawing.Point(26, 22);
            this.lblQuestionMeta.Name = "lblQuestionMeta";
            this.lblQuestionMeta.Size = new System.Drawing.Size(102, 17);
            this.lblQuestionMeta.TabIndex = 0;
            this.lblQuestionMeta.Text = "Question 1 of 1";
            // 
            // examSpacer
            // 
            this.examSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.examSpacer.Location = new System.Drawing.Point(0, 76);
            this.examSpacer.Name = "examSpacer";
            this.examSpacer.Size = new System.Drawing.Size(946, 16);
            this.examSpacer.TabIndex = 1;
            // 
            // headerCard
            // 
            this.headerCard.BackColor = System.Drawing.Color.White;
            this.headerCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.headerCard.Controls.Add(this.progressExam);
            this.headerCard.Controls.Add(this.btnSubmit);
            this.headerCard.Controls.Add(this.lblTimer);
            this.headerCard.Controls.Add(this.lblExamTitle);
            this.headerCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerCard.Location = new System.Drawing.Point(0, 0);
            this.headerCard.Name = "headerCard";
            this.headerCard.Padding = new System.Windows.Forms.Padding(18);
            this.headerCard.Size = new System.Drawing.Size(946, 76);
            this.headerCard.TabIndex = 0;
            // 
            // progressExam
            // 
            this.progressExam.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressExam.Location = new System.Drawing.Point(18, 50);
            this.progressExam.Name = "progressExam";
            this.progressExam.Size = new System.Drawing.Size(908, 6);
            this.progressExam.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressExam.TabIndex = 3;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(804, 14);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(125, 34);
            this.btnSubmit.TabIndex = 2;
            this.btnSubmit.Text = "Submit Quiz";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.BtnSubmit_Click);
            // 
            // lblTimer
            // 
            this.lblTimer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTimer.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.lblTimer.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTimer.Location = new System.Drawing.Point(701, 16);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(90, 30);
            this.lblTimer.TabIndex = 1;
            this.lblTimer.Text = "15:00";
            this.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblExamTitle
            // 
            this.lblExamTitle.AutoSize = true;
            this.lblExamTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblExamTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblExamTitle.Location = new System.Drawing.Point(18, 14);
            this.lblExamTitle.Name = "lblExamTitle";
            this.lblExamTitle.Size = new System.Drawing.Size(54, 25);
            this.lblExamTitle.TabIndex = 0;
            this.lblExamTitle.Text = "Exam";
            // 
            // pnlCompleted
            // 
            this.pnlCompleted.Controls.Add(this.completedCard);
            this.pnlCompleted.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCompleted.Location = new System.Drawing.Point(0, 0);
            this.pnlCompleted.Name = "pnlCompleted";
            this.pnlCompleted.Size = new System.Drawing.Size(946, 615);
            this.pnlCompleted.TabIndex = 2;
            // 
            // completedCard
            // 
            this.completedCard.BackColor = System.Drawing.Color.White;
            this.completedCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.completedCard.Controls.Add(this.btnBack);
            this.completedCard.Controls.Add(this.btnViewAll);
            this.completedCard.Controls.Add(this.lblResultSummary);
            this.completedCard.Controls.Add(this.lblDone);
            this.completedCard.Location = new System.Drawing.Point(40, 40);
            this.completedCard.Name = "completedCard";
            this.completedCard.Padding = new System.Windows.Forms.Padding(26);
            this.completedCard.Size = new System.Drawing.Size(520, 270);
            this.completedCard.TabIndex = 0;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnBack.Location = new System.Drawing.Point(186, 198);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(135, 36);
            this.btnBack.TabIndex = 3;
            this.btnBack.Text = "Back to Lobby";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);
            // 
            // btnViewAll
            // 
            this.btnViewAll.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnViewAll.FlatAppearance.BorderSize = 0;
            this.btnViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnViewAll.ForeColor = System.Drawing.Color.White;
            this.btnViewAll.Location = new System.Drawing.Point(24, 198);
            this.btnViewAll.Name = "btnViewAll";
            this.btnViewAll.Size = new System.Drawing.Size(150, 36);
            this.btnViewAll.TabIndex = 2;
            this.btnViewAll.Text = "View All Results";
            this.btnViewAll.UseVisualStyleBackColor = false;
            this.btnViewAll.Click += new System.EventHandler(this.BtnViewAll_Click);
            // 
            // lblResultSummary
            // 
            this.lblResultSummary.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblResultSummary.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblResultSummary.Location = new System.Drawing.Point(24, 70);
            this.lblResultSummary.Name = "lblResultSummary";
            this.lblResultSummary.Size = new System.Drawing.Size(460, 110);
            this.lblResultSummary.TabIndex = 1;
            this.lblResultSummary.Text = "Result details...";
            // 
            // lblDone
            // 
            this.lblDone.AutoSize = true;
            this.lblDone.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblDone.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblDone.Location = new System.Drawing.Point(24, 24);
            this.lblDone.Name = "lblDone";
            this.lblDone.Size = new System.Drawing.Size(268, 28);
            this.lblDone.TabIndex = 0;
            this.lblDone.Text = "Quiz Submitted Successfully";
            // 
            // countdownTimer
            // 
            this.countdownTimer.Interval = 1000;
            this.countdownTimer.Tick += new System.EventHandler(this.CountdownTimer_Tick);
            // 
            // ExamPortalControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.Add(this.pnlCompleted);
            this.Controls.Add(this.pnlExam);
            this.Controls.Add(this.pnlLobby);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "ExamPortalControl";
            this.Size = new System.Drawing.Size(946, 615);
            this.pnlLobby.ResumeLayout(false);
            this.resumeCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridInProgress)).EndInit();
            this.topResume.ResumeLayout(false);
            this.topResume.PerformLayout();
            this.startCard.ResumeLayout(false);
            this.startCard.PerformLayout();
            this.pnlExam.ResumeLayout(false);
            this.questionCard.ResumeLayout(false);
            this.questionCard.PerformLayout();
            this.headerCard.ResumeLayout(false);
            this.headerCard.PerformLayout();
            this.pnlCompleted.ResumeLayout(false);
            this.completedCard.ResumeLayout(false);
            this.completedCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlLobby = null!;
        private System.Windows.Forms.Panel startCard = null!;
        private System.Windows.Forms.Label lblStart = null!;
        private System.Windows.Forms.Label lblQuiz = null!;
        private System.Windows.Forms.ComboBox cmbQuizzes = null!;
        private System.Windows.Forms.Button btnStart = null!;
        private System.Windows.Forms.Panel lobbySpacer = null!;
        private System.Windows.Forms.Panel resumeCard = null!;
        private System.Windows.Forms.Panel topResume = null!;
        private System.Windows.Forms.Label lblRes = null!;
        private System.Windows.Forms.Button btnResume = null!;
        private System.Windows.Forms.DataGridView gridInProgress = null!;
        private System.Windows.Forms.Panel pnlExam = null!;
        private System.Windows.Forms.Panel headerCard = null!;
        private System.Windows.Forms.Label lblExamTitle = null!;
        private System.Windows.Forms.Label lblTimer = null!;
        private System.Windows.Forms.Button btnSubmit = null!;
        private System.Windows.Forms.ProgressBar progressExam = null!;
        private System.Windows.Forms.Panel examSpacer = null!;
        private System.Windows.Forms.Panel questionCard = null!;
        private System.Windows.Forms.Label lblQuestionMeta = null!;
        private System.Windows.Forms.Label lblQuestionText = null!;
        private System.Windows.Forms.RadioButton rbA = null!;
        private System.Windows.Forms.RadioButton rbB = null!;
        private System.Windows.Forms.RadioButton rbC = null!;
        private System.Windows.Forms.RadioButton rbD = null!;
        private System.Windows.Forms.Button btnPrev = null!;
        private System.Windows.Forms.Button btnNext = null!;
        private System.Windows.Forms.Panel pnlCompleted = null!;
        private System.Windows.Forms.Panel completedCard = null!;
        private System.Windows.Forms.Label lblDone = null!;
        private System.Windows.Forms.Label lblResultSummary = null!;
        private System.Windows.Forms.Button btnViewAll = null!;
        private System.Windows.Forms.Button btnBack = null!;
        private System.Windows.Forms.Timer countdownTimer = null!;
    }
}
