namespace FdCorrectionTool
{
    partial class CorrectionEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblJobName = new System.Windows.Forms.Label();
            this.txtJobName = new System.Windows.Forms.TextBox();
            this.lblFdFrom = new System.Windows.Forms.Label();
            this.nudFdFrom = new System.Windows.Forms.NumericUpDown();
            this.lblFdTo = new System.Windows.Forms.Label();
            this.nudFdTo = new System.Windows.Forms.NumericUpDown();
            this.grpOverrides = new System.Windows.Forms.GroupBox();
            this.overrideTable = new System.Windows.Forms.TableLayoutPanel();
            this.chkCashier = new System.Windows.Forms.CheckBox();
            this.txtCashier = new System.Windows.Forms.TextBox();
            this.chkCashierInn = new System.Windows.Forms.CheckBox();
            this.txtCashierInn = new System.Windows.Forms.TextBox();
            this.chkSno = new System.Windows.Forms.CheckBox();
            this.nudSno = new System.Windows.Forms.NumericUpDown();
            this.chkCorrType = new System.Windows.Forms.CheckBox();
            this.nudCorrType = new System.Windows.Forms.NumericUpDown();
            this.chkOrderNum = new System.Windows.Forms.CheckBox();
            this.txtOrderNum = new System.Windows.Forms.TextBox();
            this.chkOrderDesc = new System.Windows.Forms.CheckBox();
            this.txtOrderDesc = new System.Windows.Forms.TextBox();
            this.chkOrderDate = new System.Windows.Forms.CheckBox();
            this.txtOrderDate = new System.Windows.Forms.TextBox();
            this.panelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudFdFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFdTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSno)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCorrType)).BeginInit();
            this.grpOverrides.SuspendLayout();
            this.overrideTable.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // tableLayout
            this.tableLayout.ColumnCount = 2;
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayout.Height = 90;
            this.tableLayout.RowCount = 3;
            this.tableLayout.Controls.Add(this.lblJobName, 0, 0); this.tableLayout.Controls.Add(this.txtJobName, 1, 0);
            this.tableLayout.Controls.Add(this.lblFdFrom, 0, 1); this.tableLayout.Controls.Add(this.nudFdFrom, 1, 1);
            this.tableLayout.Controls.Add(this.lblFdTo, 0, 2); this.tableLayout.Controls.Add(this.nudFdTo, 1, 2);
            this.lblJobName.Text = "Job Name:"; this.lblJobName.AutoSize = true; this.lblJobName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtJobName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFdFrom.Text = "FD From:"; this.lblFdFrom.AutoSize = true; this.lblFdFrom.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudFdFrom.Minimum = 1; this.nudFdFrom.Maximum = 9999999; this.nudFdFrom.Width = 100;
            this.lblFdTo.Text = "FD To:"; this.lblFdTo.AutoSize = true; this.lblFdTo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudFdTo.Minimum = 1; this.nudFdTo.Maximum = 9999999; this.nudFdTo.Width = 100;
            // grpOverrides
            this.grpOverrides.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOverrides.Text = "Overrides";
            this.grpOverrides.Controls.Add(this.overrideTable);
            // overrideTable
            this.overrideTable.ColumnCount = 2;
            this.overrideTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.overrideTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.overrideTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.overrideTable.RowCount = 7;
            this.overrideTable.Controls.Add(this.chkCashier, 0, 0); this.overrideTable.Controls.Add(this.txtCashier, 1, 0);
            this.overrideTable.Controls.Add(this.chkCashierInn, 0, 1); this.overrideTable.Controls.Add(this.txtCashierInn, 1, 1);
            this.overrideTable.Controls.Add(this.chkSno, 0, 2); this.overrideTable.Controls.Add(this.nudSno, 1, 2);
            this.overrideTable.Controls.Add(this.chkCorrType, 0, 3); this.overrideTable.Controls.Add(this.nudCorrType, 1, 3);
            this.overrideTable.Controls.Add(this.chkOrderNum, 0, 4); this.overrideTable.Controls.Add(this.txtOrderNum, 1, 4);
            this.overrideTable.Controls.Add(this.chkOrderDesc, 0, 5); this.overrideTable.Controls.Add(this.txtOrderDesc, 1, 5);
            this.overrideTable.Controls.Add(this.chkOrderDate, 0, 6); this.overrideTable.Controls.Add(this.txtOrderDate, 1, 6);
            // checkboxes and inputs
            this.chkCashier.Text = "Cashier:"; this.chkCashier.AutoSize = true;
            this.txtCashier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkCashierInn.Text = "Cashier INN:"; this.chkCashierInn.AutoSize = true;
            this.txtCashierInn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkSno.Text = "SNO:"; this.chkSno.AutoSize = true;
            this.nudSno.Minimum = 0; this.nudSno.Maximum = 100;
            this.chkCorrType.Text = "Correction Type:"; this.chkCorrType.AutoSize = true;
            this.nudCorrType.Minimum = 0; this.nudCorrType.Maximum = 10;
            this.chkOrderNum.Text = "Order Number:"; this.chkOrderNum.AutoSize = true;
            this.txtOrderNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkOrderDesc.Text = "Order Description:"; this.chkOrderDesc.AutoSize = true;
            this.txtOrderDesc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkOrderDate.Text = "Order Date:"; this.chkOrderDate.AutoSize = true;
            this.txtOrderDate.Dock = System.Windows.Forms.DockStyle.Fill;
            // buttons
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panelButtons.Height = 35;
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Controls.Add(this.btnSave);
            this.btnSave.Text = "Save"; this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnCancel.Text = "Cancel"; this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // CorrectionEditorForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 460);
            this.Controls.Add(this.grpOverrides);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.tableLayout);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.Name = "CorrectionEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Correction Job Editor";
            ((System.ComponentModel.ISupportInitialize)(this.nudFdFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFdTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSno)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCorrType)).EndInit();
            this.grpOverrides.ResumeLayout(false);
            this.overrideTable.ResumeLayout(false);
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.Label lblJobName;
        private System.Windows.Forms.TextBox txtJobName;
        private System.Windows.Forms.Label lblFdFrom;
        private System.Windows.Forms.NumericUpDown nudFdFrom;
        private System.Windows.Forms.Label lblFdTo;
        private System.Windows.Forms.NumericUpDown nudFdTo;
        private System.Windows.Forms.GroupBox grpOverrides;
        private System.Windows.Forms.TableLayoutPanel overrideTable;
        private System.Windows.Forms.CheckBox chkCashier;
        private System.Windows.Forms.TextBox txtCashier;
        private System.Windows.Forms.CheckBox chkCashierInn;
        private System.Windows.Forms.TextBox txtCashierInn;
        private System.Windows.Forms.CheckBox chkSno;
        private System.Windows.Forms.NumericUpDown nudSno;
        private System.Windows.Forms.CheckBox chkCorrType;
        private System.Windows.Forms.NumericUpDown nudCorrType;
        private System.Windows.Forms.CheckBox chkOrderNum;
        private System.Windows.Forms.TextBox txtOrderNum;
        private System.Windows.Forms.CheckBox chkOrderDesc;
        private System.Windows.Forms.TextBox txtOrderDesc;
        private System.Windows.Forms.CheckBox chkOrderDate;
        private System.Windows.Forms.TextBox txtOrderDate;
        private System.Windows.Forms.FlowLayoutPanel panelButtons;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
