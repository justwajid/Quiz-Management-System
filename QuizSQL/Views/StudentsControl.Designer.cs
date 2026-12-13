namespace QuizSQL.Views
{
    partial class StudentsControl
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
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabStudents = new System.Windows.Forms.TabPage();
            this.splitStudents = new System.Windows.Forms.TableLayoutPanel();
            this.leftCard = new System.Windows.Forms.Panel();
            this.gridStudents = new System.Windows.Forms.DataGridView();
            this.rightCard = new System.Windows.Forms.Panel();
            this.gridHistory = new System.Windows.Forms.DataGridView();
            this.lblHistoryHeader = new System.Windows.Forms.Label();
            this.barStudents = new System.Windows.Forms.Panel();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnToggle = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.chkActiveOnly = new System.Windows.Forms.CheckBox();
            this.regCard = new System.Windows.Forms.Panel();
            this.btnAddSt = new System.Windows.Forms.Button();
            this.txtStClass = new System.Windows.Forms.TextBox();
            this.txtStEmail = new System.Windows.Forms.TextBox();
            this.txtStName = new System.Windows.Forms.TextBox();
            this.txtRoll = new System.Windows.Forms.TextBox();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.gridUsersCard = new System.Windows.Forms.Panel();
            this.gridUsers = new System.Windows.Forms.DataGridView();
            this.barUsers = new System.Windows.Forms.Panel();
            this.btnToggleUser = new System.Windows.Forms.Button();
            this.addUserCard = new System.Windows.Forms.Panel();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.cmbUserRole = new System.Windows.Forms.ComboBox();
            this.txtUserEmail = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.tabs.SuspendLayout();
            this.tabStudents.SuspendLayout();
            this.splitStudents.SuspendLayout();
            this.leftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).BeginInit();
            this.rightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).BeginInit();
            this.barStudents.SuspendLayout();
            this.regCard.SuspendLayout();
            this.tabUsers.SuspendLayout();
            this.gridUsersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).BeginInit();
            this.barUsers.SuspendLayout();
            this.addUserCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabStudents);
            this.tabs.Controls.Add(this.tabUsers);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(946, 615);
            this.tabs.TabIndex = 0;
            // 
            // tabStudents
            // 
            this.tabStudents.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.tabStudents.Controls.Add(this.splitStudents);
            this.tabStudents.Controls.Add(this.barStudents);
            this.tabStudents.Controls.Add(this.regCard);
            this.tabStudents.Location = new System.Drawing.Point(4, 28);
            this.tabStudents.Name = "tabStudents";
            this.tabStudents.Padding = new System.Windows.Forms.Padding(10);
            this.tabStudents.Size = new System.Drawing.Size(938, 583);
            this.tabStudents.TabIndex = 0;
            this.tabStudents.Text = "Students";
            // 
            // splitStudents
            // 
            this.splitStudents.ColumnCount = 2;
            this.splitStudents.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.splitStudents.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.splitStudents.Controls.Add(this.leftCard, 0, 0);
            this.splitStudents.Controls.Add(this.rightCard, 1, 0);
            this.splitStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitStudents.Location = new System.Drawing.Point(10, 130);
            this.splitStudents.Name = "splitStudents";
            this.splitStudents.RowCount = 1;
            this.splitStudents.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.splitStudents.Size = new System.Drawing.Size(918, 443);
            this.splitStudents.TabIndex = 2;
            // 
            // leftCard
            // 
            this.leftCard.BackColor = System.Drawing.Color.White;
            this.leftCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.leftCard.Controls.Add(this.gridStudents);
            this.leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftCard.Location = new System.Drawing.Point(0, 0);
            this.leftCard.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.leftCard.Name = "leftCard";
            this.leftCard.Padding = new System.Windows.Forms.Padding(10);
            this.leftCard.Size = new System.Drawing.Size(540, 443);
            this.leftCard.TabIndex = 0;
            // 
            // gridStudents
            // 
            this.gridStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridStudents.Location = new System.Drawing.Point(10, 10);
            this.gridStudents.Name = "gridStudents";
            this.gridStudents.Size = new System.Drawing.Size(518, 421);
            this.gridStudents.TabIndex = 0;
            this.gridStudents.SelectionChanged += new System.EventHandler(this.GridStudents_SelectionChanged);
            // 
            // rightCard
            // 
            this.rightCard.BackColor = System.Drawing.Color.White;
            this.rightCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rightCard.Controls.Add(this.gridHistory);
            this.rightCard.Controls.Add(this.lblHistoryHeader);
            this.rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightCard.Location = new System.Drawing.Point(550, 0);
            this.rightCard.Margin = new System.Windows.Forms.Padding(0);
            this.rightCard.Name = "rightCard";
            this.rightCard.Padding = new System.Windows.Forms.Padding(12);
            this.rightCard.Size = new System.Drawing.Size(368, 443);
            this.rightCard.TabIndex = 1;
            // 
            // gridHistory
            // 
            this.gridHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHistory.Location = new System.Drawing.Point(12, 42);
            this.gridHistory.Name = "gridHistory";
            this.gridHistory.Size = new System.Drawing.Size(342, 387);
            this.gridHistory.TabIndex = 1;
            // 
            // lblHistoryHeader
            // 
            this.lblHistoryHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistoryHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHistoryHeader.Location = new System.Drawing.Point(12, 12);
            this.lblHistoryHeader.Name = "lblHistoryHeader";
            this.lblHistoryHeader.Size = new System.Drawing.Size(342, 30);
            this.lblHistoryHeader.TabIndex = 0;
            this.lblHistoryHeader.Text = "Select a student to view exam history";
            // 
            // barStudents
            // 
            this.barStudents.Controls.Add(this.btnDelete);
            this.barStudents.Controls.Add(this.btnToggle);
            this.barStudents.Controls.Add(this.txtSearch);
            this.barStudents.Controls.Add(this.chkActiveOnly);
            this.barStudents.Dock = System.Windows.Forms.DockStyle.Top;
            this.barStudents.Location = new System.Drawing.Point(10, 86);
            this.barStudents.Name = "barStudents";
            this.barStudents.Size = new System.Drawing.Size(918, 44);
            this.barStudents.TabIndex = 1;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDelete.Location = new System.Drawing.Point(580, 9);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 28);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete Inactive";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.BtnDeleteStudent_Click);
            // 
            // btnToggle
            // 
            this.btnToggle.BackColor = System.Drawing.Color.White;
            this.btnToggle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnToggle.Location = new System.Drawing.Point(416, 9);
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new System.Drawing.Size(155, 28);
            this.btnToggle.TabIndex = 2;
            this.btnToggle.Text = "Toggle Active/Inactive";
            this.btnToggle.UseVisualStyleBackColor = false;
            this.btnToggle.Click += new System.EventHandler(this.BtnToggleStudent_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(160, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search roll no, name, or class...";
            this.txtSearch.Size = new System.Drawing.Size(240, 24);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.StudentFilter_Changed);
            // 
            // chkActiveOnly
            // 
            this.chkActiveOnly.AutoSize = true;
            this.chkActiveOnly.Location = new System.Drawing.Point(0, 12);
            this.chkActiveOnly.Name = "chkActiveOnly";
            this.chkActiveOnly.Size = new System.Drawing.Size(146, 21);
            this.chkActiveOnly.TabIndex = 0;
            this.chkActiveOnly.Text = "Active students only";
            this.chkActiveOnly.UseVisualStyleBackColor = true;
            this.chkActiveOnly.CheckedChanged += new System.EventHandler(this.StudentFilter_Changed);
            // 
            // regCard
            // 
            this.regCard.BackColor = System.Drawing.Color.White;
            this.regCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.regCard.Controls.Add(this.btnAddSt);
            this.regCard.Controls.Add(this.txtStClass);
            this.regCard.Controls.Add(this.txtStEmail);
            this.regCard.Controls.Add(this.txtStName);
            this.regCard.Controls.Add(this.txtRoll);
            this.regCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.regCard.Location = new System.Drawing.Point(10, 10);
            this.regCard.Name = "regCard";
            this.regCard.Padding = new System.Windows.Forms.Padding(12);
            this.regCard.Size = new System.Drawing.Size(918, 76);
            this.regCard.TabIndex = 0;
            // 
            // btnAddSt
            // 
            this.btnAddSt.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnAddSt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddSt.FlatAppearance.BorderSize = 0;
            this.btnAddSt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddSt.ForeColor = System.Drawing.Color.White;
            this.btnAddSt.Location = new System.Drawing.Point(686, 22);
            this.btnAddSt.Name = "btnAddSt";
            this.btnAddSt.Size = new System.Drawing.Size(145, 28);
            this.btnAddSt.TabIndex = 4;
            this.btnAddSt.Text = "+ Register Student";
            this.btnAddSt.UseVisualStyleBackColor = false;
            this.btnAddSt.Click += new System.EventHandler(this.BtnAddStudent_Click);
            // 
            // txtStClass
            // 
            this.txtStClass.Location = new System.Drawing.Point(576, 24);
            this.txtStClass.Name = "txtStClass";
            this.txtStClass.Size = new System.Drawing.Size(100, 24);
            this.txtStClass.TabIndex = 3;
            this.txtStClass.Text = "BSAI-3A";
            // 
            // txtStEmail
            // 
            this.txtStEmail.Location = new System.Drawing.Point(363, 24);
            this.txtStEmail.Name = "txtStEmail";
            this.txtStEmail.PlaceholderText = "Email";
            this.txtStEmail.Size = new System.Drawing.Size(205, 24);
            this.txtStEmail.TabIndex = 2;
            // 
            // txtStName
            // 
            this.txtStName.Location = new System.Drawing.Point(165, 24);
            this.txtStName.Name = "txtStName";
            this.txtStName.PlaceholderText = "Full Name";
            this.txtStName.Size = new System.Drawing.Size(190, 24);
            this.txtStName.TabIndex = 1;
            // 
            // txtRoll
            // 
            this.txtRoll.Location = new System.Drawing.Point(12, 24);
            this.txtRoll.Name = "txtRoll";
            this.txtRoll.PlaceholderText = "Roll No (2024-Arid-...)";
            this.txtRoll.Size = new System.Drawing.Size(145, 24);
            this.txtRoll.TabIndex = 0;
            // 
            // tabUsers
            // 
            this.tabUsers.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.tabUsers.Controls.Add(this.gridUsersCard);
            this.tabUsers.Controls.Add(this.barUsers);
            this.tabUsers.Controls.Add(this.addUserCard);
            this.tabUsers.Location = new System.Drawing.Point(4, 28);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(10);
            this.tabUsers.Size = new System.Drawing.Size(938, 583);
            this.tabUsers.TabIndex = 1;
            this.tabUsers.Text = "Faculty & Admins";
            // 
            // gridUsersCard
            // 
            this.gridUsersCard.BackColor = System.Drawing.Color.White;
            this.gridUsersCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridUsersCard.Controls.Add(this.gridUsers);
            this.gridUsersCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUsersCard.Location = new System.Drawing.Point(10, 128);
            this.gridUsersCard.Name = "gridUsersCard";
            this.gridUsersCard.Padding = new System.Windows.Forms.Padding(12);
            this.gridUsersCard.Size = new System.Drawing.Size(918, 445);
            this.gridUsersCard.TabIndex = 2;
            // 
            // gridUsers
            // 
            this.gridUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUsers.Location = new System.Drawing.Point(12, 12);
            this.gridUsers.Name = "gridUsers";
            this.gridUsers.Size = new System.Drawing.Size(892, 419);
            this.gridUsers.TabIndex = 0;
            // 
            // barUsers
            // 
            this.barUsers.Controls.Add(this.btnToggleUser);
            this.barUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.barUsers.Location = new System.Drawing.Point(10, 86);
            this.barUsers.Name = "barUsers";
            this.barUsers.Size = new System.Drawing.Size(918, 42);
            this.barUsers.TabIndex = 1;
            // 
            // btnToggleUser
            // 
            this.btnToggleUser.BackColor = System.Drawing.Color.White;
            this.btnToggleUser.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnToggleUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleUser.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnToggleUser.Location = new System.Drawing.Point(0, 8);
            this.btnToggleUser.Name = "btnToggleUser";
            this.btnToggleUser.Size = new System.Drawing.Size(160, 28);
            this.btnToggleUser.TabIndex = 0;
            this.btnToggleUser.Text = "Toggle Active/Inactive";
            this.btnToggleUser.UseVisualStyleBackColor = false;
            this.btnToggleUser.Click += new System.EventHandler(this.BtnToggleUser_Click);
            // 
            // addUserCard
            // 
            this.addUserCard.BackColor = System.Drawing.Color.White;
            this.addUserCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.addUserCard.Controls.Add(this.btnAddUser);
            this.addUserCard.Controls.Add(this.cmbUserRole);
            this.addUserCard.Controls.Add(this.txtUserEmail);
            this.addUserCard.Controls.Add(this.txtFullName);
            this.addUserCard.Controls.Add(this.txtPassword);
            this.addUserCard.Controls.Add(this.txtUsername);
            this.addUserCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.addUserCard.Location = new System.Drawing.Point(10, 10);
            this.addUserCard.Name = "addUserCard";
            this.addUserCard.Padding = new System.Windows.Forms.Padding(12);
            this.addUserCard.Size = new System.Drawing.Size(918, 76);
            this.addUserCard.TabIndex = 0;
            // 
            // btnAddUser
            // 
            this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnAddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddUser.FlatAppearance.BorderSize = 0;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddUser.ForeColor = System.Drawing.Color.White;
            this.btnAddUser.Location = new System.Drawing.Point(762, 22);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(115, 28);
            this.btnAddUser.TabIndex = 5;
            this.btnAddUser.Text = "+ Create User";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.BtnAddUser_Click);
            // 
            // cmbUserRole
            // 
            this.cmbUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserRole.FormattingEnabled = true;
            this.cmbUserRole.Items.AddRange(new object[] { "Teacher", "Admin" });
            this.cmbUserRole.Location = new System.Drawing.Point(659, 24);
            this.cmbUserRole.Name = "cmbUserRole";
            this.cmbUserRole.Size = new System.Drawing.Size(95, 25);
            this.cmbUserRole.TabIndex = 4;
            // 
            // txtUserEmail
            // 
            this.txtUserEmail.Location = new System.Drawing.Point(466, 24);
            this.txtUserEmail.Name = "txtUserEmail";
            this.txtUserEmail.PlaceholderText = "Email";
            this.txtUserEmail.Size = new System.Drawing.Size(185, 24);
            this.txtUserEmail.TabIndex = 3;
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(288, 24);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PlaceholderText = "Full Name";
            this.txtFullName.Size = new System.Drawing.Size(170, 24);
            this.txtFullName.TabIndex = 2;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(155, 24);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Password";
            this.txtPassword.Size = new System.Drawing.Size(125, 24);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(12, 24);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "Username";
            this.txtUsername.Size = new System.Drawing.Size(135, 24);
            this.txtUsername.TabIndex = 0;
            // 
            // StudentsControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.Add(this.tabs);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "StudentsControl";
            this.Size = new System.Drawing.Size(946, 615);
            this.tabs.ResumeLayout(false);
            this.tabStudents.ResumeLayout(false);
            this.splitStudents.ResumeLayout(false);
            this.leftCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridStudents)).EndInit();
            this.rightCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).EndInit();
            this.barStudents.ResumeLayout(false);
            this.barStudents.PerformLayout();
            this.regCard.ResumeLayout(false);
            this.regCard.PerformLayout();
            this.tabUsers.ResumeLayout(false);
            this.gridUsersCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).EndInit();
            this.barUsers.ResumeLayout(false);
            this.addUserCard.ResumeLayout(false);
            this.addUserCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabs = null!;
        private System.Windows.Forms.TabPage tabStudents = null!;
        private System.Windows.Forms.Panel regCard = null!;
        private System.Windows.Forms.TextBox txtRoll = null!;
        private System.Windows.Forms.TextBox txtStName = null!;
        private System.Windows.Forms.TextBox txtStEmail = null!;
        private System.Windows.Forms.TextBox txtStClass = null!;
        private System.Windows.Forms.Button btnAddSt = null!;
        private System.Windows.Forms.Panel barStudents = null!;
        private System.Windows.Forms.CheckBox chkActiveOnly = null!;
        private System.Windows.Forms.TextBox txtSearch = null!;
        private System.Windows.Forms.Button btnToggle = null!;
        private System.Windows.Forms.Button btnDelete = null!;
        private System.Windows.Forms.TableLayoutPanel splitStudents = null!;
        private System.Windows.Forms.Panel leftCard = null!;
        private System.Windows.Forms.DataGridView gridStudents = null!;
        private System.Windows.Forms.Panel rightCard = null!;
        private System.Windows.Forms.Label lblHistoryHeader = null!;
        private System.Windows.Forms.DataGridView gridHistory = null!;
        private System.Windows.Forms.TabPage tabUsers = null!;
        private System.Windows.Forms.Panel addUserCard = null!;
        private System.Windows.Forms.TextBox txtUsername = null!;
        private System.Windows.Forms.TextBox txtPassword = null!;
        private System.Windows.Forms.TextBox txtFullName = null!;
        private System.Windows.Forms.TextBox txtUserEmail = null!;
        private System.Windows.Forms.ComboBox cmbUserRole = null!;
        private System.Windows.Forms.Button btnAddUser = null!;
        private System.Windows.Forms.Panel barUsers = null!;
        private System.Windows.Forms.Button btnToggleUser = null!;
        private System.Windows.Forms.Panel gridUsersCard = null!;
        private System.Windows.Forms.DataGridView gridUsers = null!;
    }
}
