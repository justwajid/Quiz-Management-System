namespace QuizSQL.Views
{
    partial class ResultsControl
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
            this.toolbar = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.split = new System.Windows.Forms.TableLayoutPanel();
            this.leftCard = new System.Windows.Forms.Panel();
            this.gridResults = new System.Windows.Forms.DataGridView();
            this.rightCard = new System.Windows.Forms.Panel();
            this.gridBreakdown = new System.Windows.Forms.DataGridView();
            this.lblBreakdownTitle = new System.Windows.Forms.Label();
            this.toolbar.SuspendLayout();
            this.split.SuspendLayout();
            this.leftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).BeginInit();
            this.rightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBreakdown)).BeginInit();
            this.SuspendLayout();
            // 
            // toolbar
            // 
            this.toolbar.Controls.Add(this.btnRefresh);
            this.toolbar.Controls.Add(this.txtSearch);
            this.toolbar.Controls.Add(this.cmbStatus);
            this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbar.Location = new System.Drawing.Point(0, 0);
            this.toolbar.Name = "toolbar";
            this.toolbar.Size = new System.Drawing.Size(946, 48);
            this.toolbar.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnRefresh.Location = new System.Drawing.Point(406, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(92, 28);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.FilterChanged);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(132, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search student or quiz...";
            this.txtSearch.Size = new System.Drawing.Size(260, 24);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] { "All", "Pass", "Fail" });
            this.cmbStatus.Location = new System.Drawing.Point(0, 10);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(120, 25);
            this.cmbStatus.TabIndex = 0;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // split
            // 
            this.split.ColumnCount = 2;
            this.split.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.split.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.split.Controls.Add(this.leftCard, 0, 0);
            this.split.Controls.Add(this.rightCard, 1, 0);
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Location = new System.Drawing.Point(0, 48);
            this.split.Name = "split";
            this.split.RowCount = 1;
            this.split.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.split.Size = new System.Drawing.Size(946, 567);
            this.split.TabIndex = 1;
            // 
            // leftCard
            // 
            this.leftCard.BackColor = System.Drawing.Color.White;
            this.leftCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.leftCard.Controls.Add(this.gridResults);
            this.leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftCard.Location = new System.Drawing.Point(0, 0);
            this.leftCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.leftCard.Name = "leftCard";
            this.leftCard.Padding = new System.Windows.Forms.Padding(12);
            this.leftCard.Size = new System.Drawing.Size(536, 567);
            this.leftCard.TabIndex = 0;
            // 
            // gridResults
            // 
            this.gridResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridResults.Location = new System.Drawing.Point(12, 12);
            this.gridResults.Name = "gridResults";
            this.gridResults.Size = new System.Drawing.Size(510, 541);
            this.gridResults.TabIndex = 0;
            this.gridResults.SelectionChanged += new System.EventHandler(this.GridResults_SelectionChanged);
            // 
            // rightCard
            // 
            this.rightCard.BackColor = System.Drawing.Color.White;
            this.rightCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rightCard.Controls.Add(this.gridBreakdown);
            this.rightCard.Controls.Add(this.lblBreakdownTitle);
            this.rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightCard.Location = new System.Drawing.Point(548, 0);
            this.rightCard.Margin = new System.Windows.Forms.Padding(0);
            this.rightCard.Name = "rightCard";
            this.rightCard.Padding = new System.Windows.Forms.Padding(12);
            this.rightCard.Size = new System.Drawing.Size(398, 567);
            this.rightCard.TabIndex = 1;
            // 
            // gridBreakdown
            // 
            this.gridBreakdown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridBreakdown.Location = new System.Drawing.Point(12, 42);
            this.gridBreakdown.Name = "gridBreakdown";
            this.gridBreakdown.Size = new System.Drawing.Size(372, 511);
            this.gridBreakdown.TabIndex = 1;
            // 
            // lblBreakdownTitle
            // 
            this.lblBreakdownTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBreakdownTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBreakdownTitle.Location = new System.Drawing.Point(12, 12);
            this.lblBreakdownTitle.Name = "lblBreakdownTitle";
            this.lblBreakdownTitle.Size = new System.Drawing.Size(372, 30);
            this.lblBreakdownTitle.TabIndex = 0;
            this.lblBreakdownTitle.Text = "Select a result to inspect answer breakdown";
            // 
            // ResultsControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.Controls.Add(this.split);
            this.Controls.Add(this.toolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "ResultsControl";
            this.Size = new System.Drawing.Size(946, 615);
            this.toolbar.ResumeLayout(false);
            this.toolbar.PerformLayout();
            this.split.ResumeLayout(false);
            this.leftCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).EndInit();
            this.rightCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridBreakdown)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel toolbar = null!;
        private System.Windows.Forms.ComboBox cmbStatus = null!;
        private System.Windows.Forms.TextBox txtSearch = null!;
        private System.Windows.Forms.Button btnRefresh = null!;
        private System.Windows.Forms.TableLayoutPanel split = null!;
        private System.Windows.Forms.Panel leftCard = null!;
        private System.Windows.Forms.DataGridView gridResults = null!;
        private System.Windows.Forms.Panel rightCard = null!;
        private System.Windows.Forms.Label lblBreakdownTitle = null!;
        private System.Windows.Forms.DataGridView gridBreakdown = null!;
    }
}
