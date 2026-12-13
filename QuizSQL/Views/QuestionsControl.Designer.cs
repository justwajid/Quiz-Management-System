namespace QuizSQL.Views
{
    partial class QuestionsControl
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
            this.formCard = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtD = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtA = new System.Windows.Forms.TextBox();
            this.numMarks = new System.Windows.Forms.NumericUpDown();
            this.lblM = new System.Windows.Forms.Label();
            this.cmbCorrect = new System.Windows.Forms.ComboBox();
            this.txtPrompt = new System.Windows.Forms.TextBox();
            this.toolbar = new System.Windows.Forms.Panel();
            this.btnDelSel = new System.Windows.Forms.Button();
            this.btnEditSel = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbTeacher = new System.Windows.Forms.ComboBox();
            this.cmbFilterMode = new System.Windows.Forms.ComboBox();
            this.gridCard = new System.Windows.Forms.Panel();
            this.gridQuestions = new System.Windows.Forms.DataGridView();
            this.formCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMarks)).BeginInit();
            this.toolbar.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridQuestions)).BeginInit();
            this.SuspendLayout();
            // 
            // formCard
            // 
            this.formCard.BackColor = System.Drawing.Color.White;
            this.formCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.formCard.Controls.Add(this.btnClear);
            this.formCard.Controls.Add(this.btnSave);
            this.formCard.Controls.Add(this.txtD);
            this.formCard.Controls.Add(this.txtC);
            this.formCard.Controls.Add(this.txtB);
            this.formCard.Controls.Add(this.txtA);
            this.formCard.Controls.Add(this.numMarks);
            this.formCard.Controls.Add(this.lblM);
            this.formCard.Controls.Add(this.cmbCorrect);
            this.formCard.Controls.Add(this.txtPrompt);
            this.formCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.formCard.Location = new System.Drawing.Point(0, 0);
            this.formCard.Name = "formCard";
            this.formCard.Padding = new System.Windows.Forms.Padding(14);
            this.formCard.Size = new System.Drawing.Size(946, 148);
            this.formCard.TabIndex = 0;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnClear.Location = new System.Drawing.Point(164, 114);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 28);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Clear / New";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(14, 114);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(140, 28);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "+ Save Question";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // txtD
            // 
            this.txtD.Location = new System.Drawing.Point(444, 84);
            this.txtD.Name = "txtD";
            this.txtD.PlaceholderText = "Option D";
            this.txtD.Size = new System.Drawing.Size(414, 24);
            this.txtD.TabIndex = 7;
            // 
            // txtC
            // 
            this.txtC.Location = new System.Drawing.Point(14, 84);
            this.txtC.Name = "txtC";
            this.txtC.PlaceholderText = "Option C";
            this.txtC.Size = new System.Drawing.Size(420, 24);
            this.txtC.TabIndex = 6;
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(444, 52);
            this.txtB.Name = "txtB";
            this.txtB.PlaceholderText = "Option B";
            this.txtB.Size = new System.Drawing.Size(414, 24);
            this.txtB.TabIndex = 5;
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(14, 52);
            this.txtA.Name = "txtA";
            this.txtA.PlaceholderText = "Option A";
            this.txtA.Size = new System.Drawing.Size(420, 24);
            this.txtA.TabIndex = 4;
            // 
            // numMarks
            // 
            this.numMarks.Location = new System.Drawing.Point(798, 14);
            this.numMarks.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMarks.Name = "numMarks";
            this.numMarks.Size = new System.Drawing.Size(60, 24);
            this.numMarks.TabIndex = 3;
            this.numMarks.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblM
            // 
            this.lblM.AutoSize = true;
            this.lblM.Location = new System.Drawing.Point(750, 18);
            this.lblM.Name = "lblM";
            this.lblM.Size = new System.Drawing.Size(46, 17);
            this.lblM.TabIndex = 2;
            this.lblM.Text = "Marks:";
            // 
            // cmbCorrect
            // 
            this.cmbCorrect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCorrect.FormattingEnabled = true;
            this.cmbCorrect.Items.AddRange(new object[] { "Key: A", "Key: B", "Key: C", "Key: D" });
            this.cmbCorrect.Location = new System.Drawing.Point(646, 14);
            this.cmbCorrect.Name = "cmbCorrect";
            this.cmbCorrect.Size = new System.Drawing.Size(95, 25);
            this.cmbCorrect.TabIndex = 1;
            // 
            // txtPrompt
            // 
            this.txtPrompt.Location = new System.Drawing.Point(14, 14);
            this.txtPrompt.Name = "txtPrompt";
            this.txtPrompt.PlaceholderText = "Question statement...";
            this.txtPrompt.Size = new System.Drawing.Size(620, 24);
            this.txtPrompt.TabIndex = 0;
            // 
            // toolbar
            // 
            this.toolbar.Controls.Add(this.btnDelSel);
            this.toolbar.Controls.Add(this.btnEditSel);
            this.toolbar.Controls.Add(this.txtSearch);
            this.toolbar.Controls.Add(this.cmbTeacher);
            this.toolbar.Controls.Add(this.cmbFilterMode);
            this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbar.Location = new System.Drawing.Point(0, 148);
            this.toolbar.Name = "toolbar";
            this.toolbar.Size = new System.Drawing.Size(946, 46);
            this.toolbar.TabIndex = 1;
            // 
            // btnDelSel
            // 
            this.btnDelSel.BackColor = System.Drawing.Color.White;
            this.btnDelSel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDelSel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelSel.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDelSel.Location = new System.Drawing.Point(750, 9);
            this.btnDelSel.Name = "btnDelSel";
            this.btnDelSel.Size = new System.Drawing.Size(115, 28);
            this.btnDelSel.TabIndex = 4;
            this.btnDelSel.Text = "Delete Selected";
            this.btnDelSel.UseVisualStyleBackColor = false;
            this.btnDelSel.Click += new System.EventHandler(this.BtnDelSel_Click);
            // 
            // btnEditSel
            // 
            this.btnEditSel.BackColor = System.Drawing.Color.White;
            this.btnEditSel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnEditSel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditSel.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnEditSel.Location = new System.Drawing.Point(636, 9);
            this.btnEditSel.Name = "btnEditSel";
            this.btnEditSel.Size = new System.Drawing.Size(105, 28);
            this.btnEditSel.TabIndex = 3;
            this.btnEditSel.Text = "Edit Selected";
            this.btnEditSel.UseVisualStyleBackColor = false;
            this.btnEditSel.Click += new System.EventHandler(this.BtnEditSel_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(362, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search questions...";
            this.txtSearch.Size = new System.Drawing.Size(260, 24);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cmbTeacher
            // 
            this.cmbTeacher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTeacher.FormattingEnabled = true;
            this.cmbTeacher.Location = new System.Drawing.Point(150, 10);
            this.cmbTeacher.Name = "cmbTeacher";
            this.cmbTeacher.Size = new System.Drawing.Size(200, 25);
            this.cmbTeacher.TabIndex = 1;
            this.cmbTeacher.Visible = false;
            this.cmbTeacher.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cmbFilterMode
            // 
            this.cmbFilterMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterMode.FormattingEnabled = true;
            this.cmbFilterMode.Items.AddRange(new object[] { "All Questions", "By Teacher" });
            this.cmbFilterMode.Location = new System.Drawing.Point(0, 10);
            this.cmbFilterMode.Name = "cmbFilterMode";
            this.cmbFilterMode.Size = new System.Drawing.Size(140, 25);
            this.cmbFilterMode.TabIndex = 0;
            this.cmbFilterMode.SelectedIndexChanged += new System.EventHandler(this.CmbFilterMode_SelectedIndexChanged);
            // 
            // gridCard
            // 
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCard.Controls.Add(this.gridQuestions);
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Location = new System.Drawing.Point(0, 194);
            this.gridCard.Name = "gridCard";
            this.gridCard.Padding = new System.Windows.Forms.Padding(12);
            this.gridCard.Size = new System.Drawing.Size(946, 421);
            this.gridCard.TabIndex = 2;
            // 
            // gridQuestions
            // 
            this.gridQuestions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridQuestions.Location = new System.Drawing.Point(12, 12);
            this.gridQuestions.Name = "gridQuestions";
            this.gridQuestions.Size = new System.Drawing.Size(920, 395);
            this.gridQuestions.TabIndex = 0;
            // 
            // QuestionsControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.toolbar);
            this.Controls.Add(this.formCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "QuestionsControl";
            this.Size = new System.Drawing.Size(946, 615);
            this.formCard.ResumeLayout(false);
            this.formCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMarks)).EndInit();
            this.toolbar.ResumeLayout(false);
            this.toolbar.PerformLayout();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridQuestions)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel formCard = null!;
        private System.Windows.Forms.TextBox txtPrompt = null!;
        private System.Windows.Forms.ComboBox cmbCorrect = null!;
        private System.Windows.Forms.Label lblM = null!;
        private System.Windows.Forms.NumericUpDown numMarks = null!;
        private System.Windows.Forms.TextBox txtA = null!;
        private System.Windows.Forms.TextBox txtB = null!;
        private System.Windows.Forms.TextBox txtC = null!;
        private System.Windows.Forms.TextBox txtD = null!;
        private System.Windows.Forms.Button btnSave = null!;
        private System.Windows.Forms.Button btnClear = null!;
        private System.Windows.Forms.Panel toolbar = null!;
        private System.Windows.Forms.ComboBox cmbFilterMode = null!;
        private System.Windows.Forms.ComboBox cmbTeacher = null!;
        private System.Windows.Forms.TextBox txtSearch = null!;
        private System.Windows.Forms.Button btnEditSel = null!;
        private System.Windows.Forms.Button btnDelSel = null!;
        private System.Windows.Forms.Panel gridCard = null!;
        private System.Windows.Forms.DataGridView gridQuestions = null!;
    }
}
