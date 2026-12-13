namespace QuizSQL
{
    partial class LoginForm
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
            this.leftPanel = new System.Windows.Forms.Panel();
            this.lblPoints = new System.Windows.Forms.Label();
            this.lblDesc = new System.Windows.Forms.Label();
            this.lblHeadline = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.pnlConnection = new System.Windows.Forms.Panel();
            this.btnApplyConn = new System.Windows.Forms.Button();
            this.txtConnString = new System.Windows.Forms.TextBox();
            this.lblConnTitle = new System.Windows.Forms.Label();
            this.card = new System.Windows.Forms.Panel();
            this.lnkConn = new System.Windows.Forms.LinkLabel();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.btnSignIn = new System.Windows.Forms.Button();
            this.chkShowSecret = new System.Windows.Forms.CheckBox();
            this.txtSecret = new System.Windows.Forms.TextBox();
            this.lblSec = new System.Windows.Forms.Label();
            this.txtIdentifier = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.leftPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.pnlConnection.SuspendLayout();
            this.card.SuspendLayout();
            this.SuspendLayout();
            // 
            // leftPanel
            // 
            this.leftPanel.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.leftPanel.Controls.Add(this.lblPoints);
            this.leftPanel.Controls.Add(this.lblDesc);
            this.leftPanel.Controls.Add(this.lblHeadline);
            this.leftPanel.Controls.Add(this.lblBrand);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Padding = new System.Windows.Forms.Padding(36);
            this.leftPanel.Size = new System.Drawing.Size(370, 521);
            this.leftPanel.TabIndex = 0;
            // 
            // lblPoints
            // 
            this.lblPoints.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblPoints.Location = new System.Drawing.Point(36, 305);
            this.lblPoints.Name = "lblPoints";
            this.lblPoints.Size = new System.Drawing.Size(300, 180);
            this.lblPoints.TabIndex = 3;
            this.lblPoints.Text = "01. Automatic Role Routing\r\nEnter your staff username or student roll number.\r\n\r\n02. Structured Question & Exam Builder\r\nAuthor questions and publish timed exams.\r\n\r\n03. Instant Grading & Breakdown\r\nImmediate scores and item-level accuracy.";
            // 
            // lblDesc
            // 
            this.lblDesc.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblDesc.Location = new System.Drawing.Point(36, 215);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(300, 60);
            this.lblDesc.TabIndex = 2;
            this.lblDesc.Text = "Sign in once with your assigned credentials. Administrators, faculty, and students are routed automatically to their workspace.";
            // 
            // lblHeadline
            // 
            this.lblHeadline.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblHeadline.ForeColor = System.Drawing.Color.White;
            this.lblHeadline.Location = new System.Drawing.Point(36, 130);
            this.lblHeadline.Name = "lblHeadline";
            this.lblHeadline.Size = new System.Drawing.Size(300, 75);
            this.lblHeadline.TabIndex = 1;
            this.lblHeadline.Text = "Academic assessment,\nunified in one portal.";
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(36, 36);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(96, 30);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "QuizSQL";
            // 
            // rightPanel
            // 
            this.rightPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.rightPanel.Controls.Add(this.pnlConnection);
            this.rightPanel.Controls.Add(this.card);
            this.rightPanel.Controls.Add(this.lblSub);
            this.rightPanel.Controls.Add(this.lblTitle);
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Location = new System.Drawing.Point(370, 0);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.Size = new System.Drawing.Size(534, 521);
            this.rightPanel.TabIndex = 1;
            // 
            // pnlConnection
            // 
            this.pnlConnection.BackColor = System.Drawing.Color.White;
            this.pnlConnection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlConnection.Controls.Add(this.btnApplyConn);
            this.pnlConnection.Controls.Add(this.txtConnString);
            this.pnlConnection.Controls.Add(this.lblConnTitle);
            this.pnlConnection.Location = new System.Drawing.Point(65, 412);
            this.pnlConnection.Name = "pnlConnection";
            this.pnlConnection.Size = new System.Drawing.Size(410, 92);
            this.pnlConnection.TabIndex = 3;
            this.pnlConnection.Visible = false;
            // 
            // btnApplyConn
            // 
            this.btnApplyConn.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnApplyConn.FlatAppearance.BorderSize = 0;
            this.btnApplyConn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyConn.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnApplyConn.ForeColor = System.Drawing.Color.White;
            this.btnApplyConn.Location = new System.Drawing.Point(296, 56);
            this.btnApplyConn.Name = "btnApplyConn";
            this.btnApplyConn.Size = new System.Drawing.Size(100, 26);
            this.btnApplyConn.TabIndex = 2;
            this.btnApplyConn.Text = "Apply & Test";
            this.btnApplyConn.UseVisualStyleBackColor = false;
            this.btnApplyConn.Click += new System.EventHandler(this.BtnApplyConn_Click);
            // 
            // txtConnString
            // 
            this.txtConnString.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.txtConnString.Location = new System.Drawing.Point(12, 28);
            this.txtConnString.Name = "txtConnString";
            this.txtConnString.Size = new System.Drawing.Size(384, 21);
            this.txtConnString.TabIndex = 1;
            // 
            // lblConnTitle
            // 
            this.lblConnTitle.AutoSize = true;
            this.lblConnTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblConnTitle.Location = new System.Drawing.Point(12, 8);
            this.lblConnTitle.Name = "lblConnTitle";
            this.lblConnTitle.Size = new System.Drawing.Size(172, 15);
            this.lblConnTitle.TabIndex = 0;
            this.lblConnTitle.Text = "SQL Server Connection String:";
            // 
            // card
            // 
            this.card.BackColor = System.Drawing.Color.White;
            this.card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.card.Controls.Add(this.lnkConn);
            this.card.Controls.Add(this.lblDbStatus);
            this.card.Controls.Add(this.btnSignIn);
            this.card.Controls.Add(this.chkShowSecret);
            this.card.Controls.Add(this.txtSecret);
            this.card.Controls.Add(this.lblSec);
            this.card.Controls.Add(this.txtIdentifier);
            this.card.Controls.Add(this.lblId);
            this.card.Controls.Add(this.lblError);
            this.card.Location = new System.Drawing.Point(65, 122);
            this.card.Name = "card";
            this.card.Size = new System.Drawing.Size(410, 278);
            this.card.TabIndex = 2;
            // 
            // lnkConn
            // 
            this.lnkConn.AutoSize = true;
            this.lnkConn.LinkColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lnkConn.Location = new System.Drawing.Point(290, 242);
            this.lnkConn.Name = "lnkConn";
            this.lnkConn.Size = new System.Drawing.Size(94, 15);
            this.lnkConn.TabIndex = 8;
            this.lnkConn.TabStop = true;
            this.lnkConn.Text = "SQL Connection";
            this.lnkConn.Click += new System.EventHandler(this.LnkConn_Click);
            // 
            // lblDbStatus
            // 
            this.lblDbStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDbStatus.Location = new System.Drawing.Point(24, 242);
            this.lblDbStatus.Name = "lblDbStatus";
            this.lblDbStatus.Size = new System.Drawing.Size(250, 20);
            this.lblDbStatus.TabIndex = 7;
            this.lblDbStatus.Text = "Checking SQL Server...";
            // 
            // btnSignIn
            // 
            this.btnSignIn.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.btnSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignIn.FlatAppearance.BorderSize = 0;
            this.btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSignIn.ForeColor = System.Drawing.Color.White;
            this.btnSignIn.Location = new System.Drawing.Point(24, 192);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(360, 38);
            this.btnSignIn.TabIndex = 6;
            this.btnSignIn.Text = "Sign In";
            this.btnSignIn.UseVisualStyleBackColor = false;
            this.btnSignIn.Click += new System.EventHandler(this.BtnSignIn_Click);
            // 
            // chkShowSecret
            // 
            this.chkShowSecret.AutoSize = true;
            this.chkShowSecret.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.chkShowSecret.Location = new System.Drawing.Point(24, 156);
            this.chkShowSecret.Name = "chkShowSecret";
            this.chkShowSecret.Size = new System.Drawing.Size(145, 19);
            this.chkShowSecret.TabIndex = 5;
            this.chkShowSecret.Text = "Show password / email";
            this.chkShowSecret.CheckedChanged += new System.EventHandler(this.ChkShowSecret_CheckedChanged);
            // 
            // txtSecret
            // 
            this.txtSecret.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSecret.Location = new System.Drawing.Point(24, 118);
            this.txtSecret.Name = "txtSecret";
            this.txtSecret.PlaceholderText = "Password (Staff) or Email (Student)";
            this.txtSecret.Size = new System.Drawing.Size(360, 25);
            this.txtSecret.TabIndex = 4;
            this.txtSecret.UseSystemPasswordChar = true;
            // 
            // lblSec
            // 
            this.lblSec.AutoSize = true;
            this.lblSec.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSec.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSec.Location = new System.Drawing.Point(24, 94);
            this.lblSec.Name = "lblSec";
            this.lblSec.Size = new System.Drawing.Size(173, 15);
            this.lblSec.TabIndex = 3;
            this.lblSec.Text = "Password or Registered Email";
            // 
            // txtIdentifier
            // 
            this.txtIdentifier.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtIdentifier.Location = new System.Drawing.Point(24, 48);
            this.txtIdentifier.Name = "txtIdentifier";
            this.txtIdentifier.PlaceholderText = "e.g. admin.faculty or 2024-Arid-0147";
            this.txtIdentifier.Size = new System.Drawing.Size(360, 25);
            this.txtIdentifier.TabIndex = 2;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblId.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblId.Location = new System.Drawing.Point(24, 24);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(160, 15);
            this.lblId.TabIndex = 1;
            this.lblId.Text = "Username or Roll Number";
            // 
            // lblError
            // 
            this.lblError.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.lblError.Location = new System.Drawing.Point(24, 14);
            this.lblError.Name = "lblError";
            this.lblError.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblError.Size = new System.Drawing.Size(360, 32);
            this.lblError.TabIndex = 0;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblError.Visible = false;
            // 
            // lblSub
            // 
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(65, 86);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(410, 22);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Use your staff username & password, or your student roll number & email.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitle.Location = new System.Drawing.Point(65, 52);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(222, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Sign in to your account";
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnSignIn;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(904, 521);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QuizSQL — Sign In";
            this.leftPanel.ResumeLayout(false);
            this.leftPanel.PerformLayout();
            this.rightPanel.ResumeLayout(false);
            this.rightPanel.PerformLayout();
            this.pnlConnection.ResumeLayout(false);
            this.pnlConnection.PerformLayout();
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel leftPanel = null!;
        private System.Windows.Forms.Label lblBrand = null!;
        private System.Windows.Forms.Label lblHeadline = null!;
        private System.Windows.Forms.Label lblDesc = null!;
        private System.Windows.Forms.Label lblPoints = null!;
        private System.Windows.Forms.Panel rightPanel = null!;
        private System.Windows.Forms.Label lblTitle = null!;
        private System.Windows.Forms.Label lblSub = null!;
        private System.Windows.Forms.Panel card = null!;
        private System.Windows.Forms.Label lblError = null!;
        private System.Windows.Forms.Label lblId = null!;
        private System.Windows.Forms.TextBox txtIdentifier = null!;
        private System.Windows.Forms.Label lblSec = null!;
        private System.Windows.Forms.TextBox txtSecret = null!;
        private System.Windows.Forms.CheckBox chkShowSecret = null!;
        private System.Windows.Forms.Button btnSignIn = null!;
        private System.Windows.Forms.Label lblDbStatus = null!;
        private System.Windows.Forms.LinkLabel lnkConn = null!;
        private System.Windows.Forms.Panel pnlConnection = null!;
        private System.Windows.Forms.Label lblConnTitle = null!;
        private System.Windows.Forms.TextBox txtConnString = null!;
        private System.Windows.Forms.Button btnApplyConn = null!;
    }
}
