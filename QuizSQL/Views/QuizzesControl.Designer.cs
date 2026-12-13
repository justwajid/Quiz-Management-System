namespace QuizSQL.Views
{
    partial class QuizzesControl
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
            this.createBox = new System.Windows.Forms.Panel();
            this.btnCreate = new System.Windows.Forms.Button();
            this.numDuration = new System.Windows.Forms.NumericUpDown();
            this.lblDur = new System.Windows.Forms.Label();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblNew = new System.Windows.Forms.Label();
            this.filterBar = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.split = new System.Windows.Forms.TableLayoutPanel();
            this.leftCard = new System.Windows.Forms.Panel();
            this.gridQuizzes = new System.Windows.Forms.DataGridView();
            this.lblList = new System.Windows.Forms.Label();
            this.rightCard = new System.Windows.Forms.Panel();
            this.gridAssigned = new System.Windows.Forms.DataGridView();
            this.bottomAssignActions = new System.Windows.Forms.Panel();
            this.btnRemoveQuestion = new System.Windows.Forms.Button();
            this.assignBar = new System.Windows.Forms.Panel();
            this.btnAssign = new System.Windows.Forms.Button();
            this.numOrder = new System.Windows.Forms.NumericUpDown();
            this.lblOrd = new System.Windows.Forms.Label();
            this.cmbQuestionBank = new System.Windows.Forms.ComboBox();
            this.lblAssign = new System.Windows.Forms.Label();
            this.statusBar = new System.Windows.Forms.Panel();
            this.btnDeleteDraft = new System.Windows.Forms.Button();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.cmbQuizStatus = new System.Windows.Forms.ComboBox();
            this.lblSt = new System.Windows.Forms.Label();
            this.lblSelectedQuiz = new System.Windows.Forms.Label();
            this.createBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
            this.filterBar.SuspendLayout();
            this.split.SuspendLayout();
            this.leftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridQuizzes)).BeginInit();
            this.rightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridAssigned)).BeginInit();
            this.bottomAssignActions.SuspendLayout();
            this.assignBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOrder)).BeginInit();
            this.statusBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // createBox
            // 
            this.createBox.BackColor = System.Drawing.Color.White;
            this.createBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.createBox.Controls.Add(this.btnCreate);
            this.createBox.Controls.Add(this.numDuration);
            this.createBox.Controls.Add(this.lblDur);
            this.createBox.Controls.Add(this.txtDesc);
            this.createBox.Controls.Add(this.txtTitle);
            this.createBox.Controls.Add(this.lblNew);
            this.createBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.createBox.Location = new System.Drawing.Point(0, 0);
            this.createBox.Name = "createBox";
            this.createBox.Padding = new System.Windows.Forms.Padding(14);
            this.createBox.Size = new System.Drawing.Size(946, 86);
            this.createBox.TabIndex = 0;
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnCreate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(704, 34);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(125, 30);
            this.btnCreate.TabIndex = 5;
            this.btnCreate.Text = "+ Create Draft";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.BtnCreate_Click);
            // 
            // numDuration
            // 
            this.numDuration.Location = new System.Drawing.Point(618, 36);
            this.numDuration.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            this.numDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDuration.Name = "numDuration";
            this.numDuration.Size = new System.Drawing.Size(70, 24);
            this.numDuration.TabIndex = 4;
            this.numDuration.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblDur
            // 
            this.lblDur.AutoSize = true;
            this.lblDur.Location = new System.Drawing.Point(574, 40);
            this.lblDur.Name = "lblDur";
            this.lblDur.Size = new System.Drawing.Size(39, 17);
            this.lblDur.TabIndex = 3;
            this.lblDur.Text = "Mins:";
            // 
            // txtDesc
            // 
            this.txtDesc.Location = new System.Drawing.Point(284, 36);
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.PlaceholderText = "Optional description";
            this.txtDesc.Size = new System.Drawing.Size(280, 24);
            this.txtDesc.TabIndex = 2;
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(14, 36);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.PlaceholderText = "Quiz Title (e.g. SQL Joins)";
            this.txtTitle.Size = new System.Drawing.Size(260, 24);
            this.txtTitle.TabIndex = 1;
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = true;
            this.lblNew.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNew.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblNew.Location = new System.Drawing.Point(14, 8);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(151, 17);
            this.lblNew.TabIndex = 0;
            this.lblNew.Text = "Create New Quiz (Draft)";
            // 
            // filterBar
            // 
            this.filterBar.Controls.Add(this.txtSearch);
            this.filterBar.Controls.Add(this.cmbStatusFilter);
            this.filterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterBar.Location = new System.Drawing.Point(0, 86);
            this.filterBar.Name = "filterBar";
            this.filterBar.Size = new System.Drawing.Size(946, 46);
            this.filterBar.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(152, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search quizzes...";
            this.txtSearch.Size = new System.Drawing.Size(240, 24);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Items.AddRange(new object[] { "All", "Draft", "Active", "Closed" });
            this.cmbStatusFilter.Location = new System.Drawing.Point(0, 10);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(140, 25);
            this.cmbStatusFilter.TabIndex = 0;
            this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // split
            // 
            this.split.ColumnCount = 2;
            this.split.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.split.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.split.Controls.Add(this.leftCard, 0, 0);
            this.split.Controls.Add(this.rightCard, 1, 0);
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Location = new System.Drawing.Point(0, 132);
            this.split.Name = "split";
            this.split.RowCount = 1;
            this.split.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.split.Size = new System.Drawing.Size(946, 483);
            this.split.TabIndex = 2;
            // 
            // leftCard
            // 
            this.leftCard.BackColor = System.Drawing.Color.White;
            this.leftCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.leftCard.Controls.Add(this.gridQuizzes);
            this.leftCard.Controls.Add(this.lblList);
            this.leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftCard.Location = new System.Drawing.Point(0, 0);
            this.leftCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.leftCard.Name = "leftCard";
            this.leftCard.Padding = new System.Windows.Forms.Padding(12);
            this.leftCard.Size = new System.Drawing.Size(461, 483);
            this.leftCard.TabIndex = 0;
            // 
            // gridQuizzes
            // 
            this.gridQuizzes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridQuizzes.Location = new System.Drawing.Point(12, 38);
            this.gridQuizzes.Name = "gridQuizzes";
            this.gridQuizzes.Size = new System.Drawing.Size(435, 431);
            this.gridQuizzes.TabIndex = 1;
            this.gridQuizzes.SelectionChanged += new System.EventHandler(this.GridQuizzes_SelectionChanged);
            // 
            // lblList
            // 
            this.lblList.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblList.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblList.Location = new System.Drawing.Point(12, 12);
            this.lblList.Name = "lblList";
            this.lblList.Size = new System.Drawing.Size(435, 26);
            this.lblList.TabIndex = 0;
            this.lblList.Text = "Quizzes (Select a row to configure)";
            // 
            // rightCard
            // 
            this.rightCard.BackColor = System.Drawing.Color.White;
            this.rightCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rightCard.Controls.Add(this.gridAssigned);
            this.rightCard.Controls.Add(this.bottomAssignActions);
            this.rightCard.Controls.Add(this.assignBar);
            this.rightCard.Controls.Add(this.statusBar);
            this.rightCard.Controls.Add(this.lblSelectedQuiz);
            this.rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightCard.Location = new System.Drawing.Point(473, 0);
            this.rightCard.Margin = new System.Windows.Forms.Padding(0);
            this.rightCard.Name = "rightCard";
            this.rightCard.Padding = new System.Windows.Forms.Padding(14);
            this.rightCard.Size = new System.Drawing.Size(473, 483);
            this.rightCard.TabIndex = 1;
            // 
            // gridAssigned
            // 
            this.gridAssigned.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridAssigned.Location = new System.Drawing.Point(14, 150);
            this.gridAssigned.Name = "gridAssigned";
            this.gridAssigned.Size = new System.Drawing.Size(443, 279);
            this.gridAssigned.TabIndex = 4;
            // 
            // bottomAssignActions
            // 
            this.bottomAssignActions.Controls.Add(this.btnRemoveQuestion);
            this.bottomAssignActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomAssignActions.Location = new System.Drawing.Point(14, 429);
            this.bottomAssignActions.Name = "bottomAssignActions";
            this.bottomAssignActions.Size = new System.Drawing.Size(443, 38);
            this.bottomAssignActions.TabIndex = 3;
            // 
            // btnRemoveQuestion
            // 
            this.btnRemoveQuestion.BackColor = System.Drawing.Color.White;
            this.btnRemoveQuestion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnRemoveQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveQuestion.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnRemoveQuestion.Location = new System.Drawing.Point(0, 6);
            this.btnRemoveQuestion.Name = "btnRemoveQuestion";
            this.btnRemoveQuestion.Size = new System.Drawing.Size(185, 28);
            this.btnRemoveQuestion.TabIndex = 0;
            this.btnRemoveQuestion.Text = "Remove Selected Question";
            this.btnRemoveQuestion.UseVisualStyleBackColor = false;
            this.btnRemoveQuestion.Click += new System.EventHandler(this.BtnRemoveQuestion_Click);
            // 
            // assignBar
            // 
            this.assignBar.Controls.Add(this.btnAssign);
            this.assignBar.Controls.Add(this.numOrder);
            this.assignBar.Controls.Add(this.lblOrd);
            this.assignBar.Controls.Add(this.cmbQuestionBank);
            this.assignBar.Controls.Add(this.lblAssign);
            this.assignBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.assignBar.Location = new System.Drawing.Point(14, 86);
            this.assignBar.Name = "assignBar";
            this.assignBar.Size = new System.Drawing.Size(443, 64);
            this.assignBar.TabIndex = 2;
            // 
            // btnAssign
            // 
            this.btnAssign.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnAssign.FlatAppearance.BorderSize = 0;
            this.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssign.ForeColor = System.Drawing.Color.White;
            this.btnAssign.Location = new System.Drawing.Point(366, 25);
            this.btnAssign.Name = "btnAssign";
            this.btnAssign.Size = new System.Drawing.Size(76, 27);
            this.btnAssign.TabIndex = 4;
            this.btnAssign.Text = "Assign";
            this.btnAssign.UseVisualStyleBackColor = false;
            this.btnAssign.Click += new System.EventHandler(this.BtnAssign_Click);
            // 
            // numOrder
            // 
            this.numOrder.Location = new System.Drawing.Point(306, 26);
            this.numOrder.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            this.numOrder.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numOrder.Name = "numOrder";
            this.numOrder.Size = new System.Drawing.Size(54, 24);
            this.numOrder.TabIndex = 3;
            this.numOrder.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblOrd
            // 
            this.lblOrd.AutoSize = true;
            this.lblOrd.Location = new System.Drawing.Point(260, 30);
            this.lblOrd.Name = "lblOrd";
            this.lblOrd.Size = new System.Drawing.Size(44, 17);
            this.lblOrd.TabIndex = 2;
            this.lblOrd.Text = "Order:";
            // 
            // cmbQuestionBank
            // 
            this.cmbQuestionBank.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuestionBank.FormattingEnabled = true;
            this.cmbQuestionBank.Location = new System.Drawing.Point(0, 26);
            this.cmbQuestionBank.Name = "cmbQuestionBank";
            this.cmbQuestionBank.Size = new System.Drawing.Size(252, 25);
            this.cmbQuestionBank.TabIndex = 1;
            // 
            // lblAssign
            // 
            this.lblAssign.AutoSize = true;
            this.lblAssign.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAssign.Location = new System.Drawing.Point(0, 4);
            this.lblAssign.Name = "lblAssign";
            this.lblAssign.Size = new System.Drawing.Size(166, 15);
            this.lblAssign.TabIndex = 0;
            this.lblAssign.Text = "Assign Question from Bank:";
            // 
            // statusBar
            // 
            this.statusBar.Controls.Add(this.btnDeleteDraft);
            this.statusBar.Controls.Add(this.btnUpdateStatus);
            this.statusBar.Controls.Add(this.cmbQuizStatus);
            this.statusBar.Controls.Add(this.lblSt);
            this.statusBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.statusBar.Location = new System.Drawing.Point(14, 42);
            this.statusBar.Name = "statusBar";
            this.statusBar.Size = new System.Drawing.Size(443, 44);
            this.statusBar.TabIndex = 1;
            // 
            // btnDeleteDraft
            // 
            this.btnDeleteDraft.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDeleteDraft.FlatAppearance.BorderSize = 0;
            this.btnDeleteDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteDraft.ForeColor = System.Drawing.Color.White;
            this.btnDeleteDraft.Location = new System.Drawing.Point(290, 7);
            this.btnDeleteDraft.Name = "btnDeleteDraft";
            this.btnDeleteDraft.Size = new System.Drawing.Size(98, 28);
            this.btnDeleteDraft.TabIndex = 3;
            this.btnDeleteDraft.Text = "Delete Draft";
            this.btnDeleteDraft.UseVisualStyleBackColor = false;
            this.btnDeleteDraft.Click += new System.EventHandler(this.BtnDeleteDraft_Click);
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnUpdateStatus.FlatAppearance.BorderSize = 0;
            this.btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStatus.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStatus.Location = new System.Drawing.Point(174, 7);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(105, 28);
            this.btnUpdateStatus.TabIndex = 2;
            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.UseVisualStyleBackColor = false;
            this.btnUpdateStatus.Click += new System.EventHandler(this.BtnUpdateStatus_Click);
            // 
            // cmbQuizStatus
            // 
            this.cmbQuizStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuizStatus.FormattingEnabled = true;
            this.cmbQuizStatus.Items.AddRange(new object[] { "Draft", "Active", "Closed" });
            this.cmbQuizStatus.Location = new System.Drawing.Point(54, 8);
            this.cmbQuizStatus.Name = "cmbQuizStatus";
            this.cmbQuizStatus.Size = new System.Drawing.Size(110, 25);
            this.cmbQuizStatus.TabIndex = 1;
            // 
            // lblSt
            // 
            this.lblSt.AutoSize = true;
            this.lblSt.Location = new System.Drawing.Point(0, 12);
            this.lblSt.Name = "lblSt";
            this.lblSt.Size = new System.Drawing.Size(47, 17);
            this.lblSt.TabIndex = 0;
            this.lblSt.Text = "Status:";
            // 
            // lblSelectedQuiz
            // 
            this.lblSelectedQuiz.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSelectedQuiz.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectedQuiz.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSelectedQuiz.Location = new System.Drawing.Point(14, 14);
            this.lblSelectedQuiz.Name = "lblSelectedQuiz";
            this.lblSelectedQuiz.Size = new System.Drawing.Size(443, 28);
            this.lblSelectedQuiz.TabIndex = 0;
            this.lblSelectedQuiz.Text = "Select a quiz to manage status & questions";
            // 
            // QuizzesControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.Add(this.split);
            this.Controls.Add(this.filterBar);
            this.Controls.Add(this.createBox);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "QuizzesControl";
            this.Size = new System.Drawing.Size(946, 615);
            this.createBox.ResumeLayout(false);
            this.createBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
            this.filterBar.ResumeLayout(false);
            this.filterBar.PerformLayout();
            this.split.ResumeLayout(false);
            this.leftCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridQuizzes)).EndInit();
            this.rightCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridAssigned)).EndInit();
            this.bottomAssignActions.ResumeLayout(false);
            this.assignBar.ResumeLayout(false);
            this.assignBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOrder)).EndInit();
            this.statusBar.ResumeLayout(false);
            this.statusBar.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel createBox = null!;
        private System.Windows.Forms.Label lblNew = null!;
        private System.Windows.Forms.TextBox txtTitle = null!;
        private System.Windows.Forms.TextBox txtDesc = null!;
        private System.Windows.Forms.Label lblDur = null!;
        private System.Windows.Forms.NumericUpDown numDuration = null!;
        private System.Windows.Forms.Button btnCreate = null!;
        private System.Windows.Forms.Panel filterBar = null!;
        private System.Windows.Forms.ComboBox cmbStatusFilter = null!;
        private System.Windows.Forms.TextBox txtSearch = null!;
        private System.Windows.Forms.TableLayoutPanel split = null!;
        private System.Windows.Forms.Panel leftCard = null!;
        private System.Windows.Forms.Label lblList = null!;
        private System.Windows.Forms.DataGridView gridQuizzes = null!;
        private System.Windows.Forms.Panel rightCard = null!;
        private System.Windows.Forms.Label lblSelectedQuiz = null!;
        private System.Windows.Forms.Panel statusBar = null!;
        private System.Windows.Forms.Label lblSt = null!;
        private System.Windows.Forms.ComboBox cmbQuizStatus = null!;
        private System.Windows.Forms.Button btnUpdateStatus = null!;
        private System.Windows.Forms.Button btnDeleteDraft = null!;
        private System.Windows.Forms.Panel assignBar = null!;
        private System.Windows.Forms.Label lblAssign = null!;
        private System.Windows.Forms.ComboBox cmbQuestionBank = null!;
        private System.Windows.Forms.Label lblOrd = null!;
        private System.Windows.Forms.NumericUpDown numOrder = null!;
        private System.Windows.Forms.Button btnAssign = null!;
        private System.Windows.Forms.Panel bottomAssignActions = null!;
        private System.Windows.Forms.Button btnRemoveQuestion = null!;
        private System.Windows.Forms.DataGridView gridAssigned = null!;
    }
}
