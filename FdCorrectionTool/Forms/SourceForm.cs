using System;
using System.Windows.Forms;

namespace FdCorrectionTool
{
    /// <summary>Settings form for source (fiscal printer) configuration.</summary>
    public partial class SourceForm : Form
    {
        public SourceForm()
        {
            InitializeComponent();
            LoadValues();
        }

        private void LoadValues()
        {
            txtComPort.Text = AppSettings.ComPort;
            txtIpAddress.Text = AppSettings.IpAddress;
            nudIpPort.Value = AppSettings.IpPort;
            nudDevicePassword.Value = AppSettings.DevicePassword;
            nudUserPassword.Value = AppSettings.UserPassword;
            nudSysAdminPassword.Value = AppSettings.SysAdminPassword;
            chkAtolAbility.Checked = AppSettings.AtolAbility;
            chkUsingCustomSno.Checked = AppSettings.UsingCustomSno;
            chkOverrideRetailAddress.Checked = AppSettings.OverrideRetailAddress;
            chkOverrideRetailPlace.Checked = AppSettings.OverrideRetailPlace;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            AppSettings.ComPort = txtComPort.Text;
            AppSettings.IpAddress = txtIpAddress.Text;
            AppSettings.IpPort = (int)nudIpPort.Value;
            AppSettings.DevicePassword = (int)nudDevicePassword.Value;
            AppSettings.UserPassword = (int)nudUserPassword.Value;
            AppSettings.SysAdminPassword = (int)nudSysAdminPassword.Value;
            AppSettings.AtolAbility = chkAtolAbility.Checked;
            AppSettings.UsingCustomSno = chkUsingCustomSno.Checked;
            AppSettings.OverrideRetailAddress = chkOverrideRetailAddress.Checked;
            AppSettings.OverrideRetailPlace = chkOverrideRetailPlace.Checked;
            AppSettings.SaveSettings();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
