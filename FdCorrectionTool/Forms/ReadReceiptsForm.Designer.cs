namespace FdCorrectionTool
{
    partial class ReadReceiptsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblFrom = new System.Windows.Forms.Label();
            this.nudFdFrom = new System.Windows.Forms.NumericUpDown();
            this.lblTo = new System.Windows.Forms.Label();
            this.nudFdTo = new System.Windows.Forms.NumericUpDown();
            this.btnRead = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.listViewReceipts = new System.Windows.Forms.ListView();
            this.colFdNum = new System.Windows.Forms.ColumnHeader();
            this.colDocType = new System.Windows.Forms.ColumnHeader();
            this.colDocTime = new System.Windows.Forms.ColumnHeader();
            this.colSumm = new System.Windows.Forms.ColumnHeader();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblJobName = new System.Windows.Forms.Label();
            this.txtJobName = new System.Windows.Forms.TextBox();
            this.btnCreateJob = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudFdFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFdTo)).BeginInit();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // panelTop
            this.panelTop.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblFrom, this.nudFdFrom, this.lblTo, this.nudFdTo, this.btnRead, this.btnCancel });
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 40;
            // controls in top panel
            this.lblFrom.Text = "From FD:"; this.lblFrom.Location = new System.Drawing.Point(8, 12); this.lblFrom.AutoSize = true;
            this.nudFdFrom.Location = new System.Drawing.Point(70, 8); this.nudFdFrom.Width = 80;
            this.nudFdFrom.Minimum = 1; this.nudFdFrom.Maximum = 9999999;
            this.lblTo.Text = "To FD:"; this.lblTo.Location = new System.Drawing.Point(160, 12); this.lblTo.AutoSize = true;
            this.nudFdTo.Location = new System.Drawing.Point(210, 8); this.nudFdTo.Width = 80;
            this.nudFdTo.Minimum = 1; this.nudFdTo.Maximum = 9999999;
            this.btnRead.Text = "Read"; this.btnRead.Location = new System.Drawing.Point(300, 8);
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            this.btnCancel.Text = "Stop"; this.btnCancel.Location = new System.Drawing.Point(380, 8);
            this.btnCancel.Enabled = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // listViewReceipts
            this.listViewReceipts.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colFdNum, this.colDocType, this.colDocTime, this.colSumm });
            this.listViewReceipts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewReceipts.FullRowSelect = true;
            this.listViewReceipts.GridLines = true;
            this.listViewReceipts.View = System.Windows.Forms.View.Details;
            this.colFdNum.Text = "FD#"; this.colFdNum.Width = 70;
            this.colDocType.Text = "Type"; this.colDocType.Width = 80;
            this.colDocTime.Text = "Time"; this.colDocTime.Width = 130;
            this.colSumm.Text = "Sum"; this.colSumm.Width = 100;
            // progressBar
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBar.Height = 16;
            // panelBottom
            this.panelBottom.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblJobName, this.txtJobName, this.btnCreateJob });
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Height = 40;
            this.lblJobName.Text = "Job name:"; this.lblJobName.Location = new System.Drawing.Point(8, 12); this.lblJobName.AutoSize = true;
            this.txtJobName.Location = new System.Drawing.Point(80, 8); this.txtJobName.Width = 280;
            this.btnCreateJob.Text = "Create Job"; this.btnCreateJob.Location = new System.Drawing.Point(370, 8);
            this.btnCreateJob.Click += new System.EventHandler(this.btnCreateJob_Click);
            // ReadReceiptsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 500);
            this.Controls.Add(this.listViewReceipts);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Name = "ReadReceiptsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Read Receipts from FN";
            ((System.ComponentModel.ISupportInitialize)(this.nudFdFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFdTo)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.NumericUpDown nudFdFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.NumericUpDown nudFdTo;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ListView listViewReceipts;
        private System.Windows.Forms.ColumnHeader colFdNum;
        private System.Windows.Forms.ColumnHeader colDocType;
        private System.Windows.Forms.ColumnHeader colDocTime;
        private System.Windows.Forms.ColumnHeader colSumm;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblJobName;
        private System.Windows.Forms.TextBox txtJobName;
        private System.Windows.Forms.Button btnCreateJob;
    }
}
