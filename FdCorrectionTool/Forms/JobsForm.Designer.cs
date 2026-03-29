namespace FdCorrectionTool
{
    partial class JobsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.listViewJobs = new System.Windows.Forms.ListView();
            this.colId = new System.Windows.Forms.ColumnHeader();
            this.colName = new System.Windows.Forms.ColumnHeader();
            this.colFdRange = new System.Windows.Forms.ColumnHeader();
            this.colStatus = new System.Windows.Forms.ColumnHeader();
            this.colCreated = new System.Windows.Forms.ColumnHeader();
            this.panelRight = new System.Windows.Forms.Panel();
            this.txtLog = new System.Windows.Forms.RichTextBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDryRun = new System.Windows.Forms.Button();
            this.btnExecute = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelToolbar.SuspendLayout();
            this.SuspendLayout();
            // splitContainer1
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 35);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Panel1.Controls.Add(this.listViewJobs);
            this.splitContainer1.Panel2.Controls.Add(this.panelRight);
            this.splitContainer1.Size = new System.Drawing.Size(900, 565);
            this.splitContainer1.SplitterDistance = 400;
            this.splitContainer1.TabIndex = 1;
            // listViewJobs
            this.listViewJobs.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colId, this.colName, this.colFdRange, this.colStatus, this.colCreated });
            this.listViewJobs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewJobs.FullRowSelect = true;
            this.listViewJobs.GridLines = true;
            this.listViewJobs.View = System.Windows.Forms.View.Details;
            this.colId.Text = "ID"; this.colId.Width = 45;
            this.colName.Text = "Name"; this.colName.Width = 160;
            this.colFdRange.Text = "FD Range"; this.colFdRange.Width = 100;
            this.colStatus.Text = "Status"; this.colStatus.Width = 110;
            this.colCreated.Text = "Created"; this.colCreated.Width = 120;
            // panelRight
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Controls.Add(this.txtLog);
            this.panelRight.Controls.Add(this.progressBar);
            // txtLog
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Both;
            // progressBar
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBar.Height = 16;
            // panelToolbar
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Height = 35;
            this.panelToolbar.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnEdit, this.btnDelete, this.btnDryRun, this.btnExecute, this.btnCancel });
            this.btnEdit.Text = "Edit"; this.btnEdit.Location = new System.Drawing.Point(4, 6); this.btnEdit.Width = 70;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnDelete.Text = "Delete"; this.btnDelete.Location = new System.Drawing.Point(80, 6); this.btnDelete.Width = 70;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnDryRun.Text = "Dry Run"; this.btnDryRun.Location = new System.Drawing.Point(160, 6); this.btnDryRun.Width = 80;
            this.btnDryRun.Click += new System.EventHandler(this.btnDryRun_Click);
            this.btnExecute.Text = "Execute"; this.btnExecute.Location = new System.Drawing.Point(250, 6); this.btnExecute.Width = 80;
            this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
            this.btnCancel.Text = "Stop"; this.btnCancel.Location = new System.Drawing.Point(340, 6); this.btnCancel.Width = 70;
            this.btnCancel.Enabled = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // JobsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.panelToolbar);
            this.Name = "JobsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Correction Jobs";
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.panelToolbar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListView listViewJobs;
        private System.Windows.Forms.ColumnHeader colId;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colFdRange;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colCreated;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnDryRun;
        private System.Windows.Forms.Button btnExecute;
        private System.Windows.Forms.Button btnCancel;
    }
}
