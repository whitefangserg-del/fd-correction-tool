namespace FdCorrectionTool
{
    partial class SourceForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblComPort = new System.Windows.Forms.Label();
            this.txtComPort = new System.Windows.Forms.TextBox();
            this.lblIpAddress = new System.Windows.Forms.Label();
            this.txtIpAddress = new System.Windows.Forms.TextBox();
            this.lblIpPort = new System.Windows.Forms.Label();
            this.nudIpPort = new System.Windows.Forms.NumericUpDown();
            this.lblDevicePassword = new System.Windows.Forms.Label();
            this.nudDevicePassword = new System.Windows.Forms.NumericUpDown();
            this.lblUserPassword = new System.Windows.Forms.Label();
            this.nudUserPassword = new System.Windows.Forms.NumericUpDown();
            this.lblSysAdminPassword = new System.Windows.Forms.Label();
            this.nudSysAdminPassword = new System.Windows.Forms.NumericUpDown();
            this.chkAtolAbility = new System.Windows.Forms.CheckBox();
            this.chkUsingCustomSno = new System.Windows.Forms.CheckBox();
            this.chkOverrideRetailAddress = new System.Windows.Forms.CheckBox();
            this.chkOverrideRetailPlace = new System.Windows.Forms.CheckBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelButtons = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.nudIpPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDevicePassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUserPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSysAdminPassword)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // tableLayoutPanel1
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(8, 8);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 9;
            this.tableLayoutPanel1.Size = new System.Drawing.Size(464, 300);
            this.tableLayoutPanel1.TabIndex = 0;
            this.tableLayoutPanel1.Controls.Add(this.lblComPort, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtComPort, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblIpAddress, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtIpAddress, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblIpPort, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.nudIpPort, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblDevicePassword, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.nudDevicePassword, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblUserPassword, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.nudUserPassword, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblSysAdminPassword, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.nudSysAdminPassword, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.chkAtolAbility, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.chkUsingCustomSno, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.chkOverrideRetailAddress, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.chkOverrideRetailPlace, 1, 8);
            // labels
            this.lblComPort.Text = "COM Port:"; this.lblComPort.AutoSize = true; this.lblComPort.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblIpAddress.Text = "IP Address:"; this.lblIpAddress.AutoSize = true; this.lblIpAddress.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblIpPort.Text = "IP Port:"; this.lblIpPort.AutoSize = true; this.lblIpPort.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDevicePassword.Text = "Device Password:"; this.lblDevicePassword.AutoSize = true; this.lblDevicePassword.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblUserPassword.Text = "User Password:"; this.lblUserPassword.AutoSize = true; this.lblUserPassword.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSysAdminPassword.Text = "SysAdmin Password:"; this.lblSysAdminPassword.AutoSize = true; this.lblSysAdminPassword.Anchor = System.Windows.Forms.AnchorStyles.Left;
            // textboxes
            this.txtComPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIpAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            // numerics
            this.nudIpPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudIpPort.Maximum = 65535; this.nudIpPort.Minimum = 1;
            this.nudDevicePassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudDevicePassword.Maximum = 999999;
            this.nudUserPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudUserPassword.Maximum = 999999;
            this.nudSysAdminPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudSysAdminPassword.Maximum = 999999;
            // checkboxes
            this.chkAtolAbility.Text = "ATOL mode"; this.chkAtolAbility.AutoSize = true;
            this.chkUsingCustomSno.Text = "Use custom SNO"; this.chkUsingCustomSno.AutoSize = true;
            this.chkOverrideRetailAddress.Text = "Override retail address"; this.chkOverrideRetailAddress.AutoSize = true;
            this.chkOverrideRetailPlace.Text = "Override retail place"; this.chkOverrideRetailPlace.AutoSize = true;
            // buttons
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.panelButtons.AutoSize = false;
            this.panelButtons.MinimumSize = new System.Drawing.Size(0, 35);
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Controls.Add(this.btnOk);
            this.btnOk.Text = "OK"; this.btnOk.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            this.btnCancel.Text = "Cancel"; this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // SourceForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 350);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.panelButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.Name = "SourceForm";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Source Settings";
            ((System.ComponentModel.ISupportInitialize)(this.nudIpPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDevicePassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUserPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSysAdminPassword)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblComPort;
        private System.Windows.Forms.TextBox txtComPort;
        private System.Windows.Forms.Label lblIpAddress;
        private System.Windows.Forms.TextBox txtIpAddress;
        private System.Windows.Forms.Label lblIpPort;
        private System.Windows.Forms.NumericUpDown nudIpPort;
        private System.Windows.Forms.Label lblDevicePassword;
        private System.Windows.Forms.NumericUpDown nudDevicePassword;
        private System.Windows.Forms.Label lblUserPassword;
        private System.Windows.Forms.NumericUpDown nudUserPassword;
        private System.Windows.Forms.Label lblSysAdminPassword;
        private System.Windows.Forms.NumericUpDown nudSysAdminPassword;
        private System.Windows.Forms.CheckBox chkAtolAbility;
        private System.Windows.Forms.CheckBox chkUsingCustomSno;
        private System.Windows.Forms.CheckBox chkOverrideRetailAddress;
        private System.Windows.Forms.CheckBox chkOverrideRetailPlace;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.FlowLayoutPanel panelButtons;
    }
}
