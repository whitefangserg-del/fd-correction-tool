using System;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace FdCorrectionTool
{
    /// <summary>Form to create or edit a correction job and its overrides.</summary>
    public partial class CorrectionEditorForm : Form
    {
        private readonly JobRepository _repo;
        private CorrectionJob? _job;

        public CorrectionEditorForm(JobRepository repo, CorrectionJob? existingJob = null)
        {
            InitializeComponent();
            _repo = repo;
            _job = existingJob;
            if (_job != null) LoadJob(_job);
        }

        private void LoadJob(CorrectionJob job)
        {
            txtJobName.Text = job.Name;
            nudFdFrom.Value = job.FdFrom;
            nudFdTo.Value = job.FdTo;
            var ov = JsonConvert.DeserializeObject<ReceiptOverrides>(job.OverridesJson) ?? new ReceiptOverrides();
            chkCashier.Checked = ov.Cashier.Enabled;
            txtCashier.Text = ov.Cashier.Value ?? "";
            chkCashierInn.Checked = ov.CashierInn.Enabled;
            txtCashierInn.Text = ov.CashierInn.Value ?? "";
            chkSno.Checked = ov.Sno.Enabled;
            nudSno.Value = ov.Sno.Value;
            chkCorrType.Checked = ov.CorrectionType.Enabled;
            nudCorrType.Value = ov.CorrectionType.Value;
            chkOrderNum.Checked = ov.CorrectionOrderNumber.Enabled;
            txtOrderNum.Text = ov.CorrectionOrderNumber.Value ?? "";
            chkOrderDesc.Checked = ov.CorrectionOrderDescription.Enabled;
            txtOrderDesc.Text = ov.CorrectionOrderDescription.Value ?? "";
            chkOrderDate.Checked = ov.CorrectionOrderDate.Enabled;
            txtOrderDate.Text = ov.CorrectionOrderDate.Value ?? "";
        }

        private ReceiptOverrides BuildOverrides()
        {
            return new ReceiptOverrides
            {
                Cashier = new Override<string>(chkCashier.Checked, txtCashier.Text),
                CashierInn = new Override<string>(chkCashierInn.Checked, txtCashierInn.Text),
                Sno = new Override<int>(chkSno.Checked, (int)nudSno.Value),
                CorrectionType = new Override<int>(chkCorrType.Checked, (int)nudCorrType.Value),
                CorrectionOrderNumber = new Override<string>(chkOrderNum.Checked, txtOrderNum.Text),
                CorrectionOrderDescription = new Override<string>(chkOrderDesc.Checked, txtOrderDesc.Text),
                CorrectionOrderDate = new Override<string>(chkOrderDate.Checked, txtOrderDate.Text)
            };
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var name = txtJobName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Please enter a job name."); return; }

            var ov = BuildOverrides();
            var ovJson = JsonConvert.SerializeObject(ov);

            if (_job == null)
            {
                _job = new CorrectionJob
                {
                    Name = name,
                    FdFrom = (int)nudFdFrom.Value,
                    FdTo = (int)nudFdTo.Value,
                    OverridesJson = ovJson,
                    Status = JobStatus.Draft
                };
                _repo.InsertJob(_job);
            }
            else
            {
                _job.Name = name;
                _job.FdFrom = (int)nudFdFrom.Value;
                _job.FdTo = (int)nudFdTo.Value;
                _job.OverridesJson = ovJson;
                _repo.UpdateJobStatus(_job.Id, _job.Status);
            }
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
