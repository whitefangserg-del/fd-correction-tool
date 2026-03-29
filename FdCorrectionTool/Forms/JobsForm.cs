using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace FdCorrectionTool
{
    /// <summary>Form showing all correction jobs with ability to run/dry-run/delete them.</summary>
    public partial class JobsForm : Form
    {
        private readonly JobRepository _repo;
        private FiscalPrinter? _printer;
        private CancellationTokenSource? _cts;

        public JobsForm(JobRepository repo, FiscalPrinter? printer = null)
        {
            InitializeComponent();
            _repo = repo;
            _printer = printer;
            RefreshList();
        }

        private void RefreshList()
        {
            listViewJobs.Items.Clear();
            foreach (var j in _repo.GetAllJobs())
            {
                var lvi = new ListViewItem(j.Id.ToString());
                lvi.SubItems.Add(j.Name);
                lvi.SubItems.Add($"{j.FdFrom} - {j.FdTo}");
                lvi.SubItems.Add(j.Status.ToString());
                lvi.SubItems.Add(j.CreatedAt.ToString("g"));
                lvi.Tag = j;
                listViewJobs.Items.Add(lvi);
            }
        }

        private CorrectionJob? SelectedJob()
        {
            if (listViewJobs.SelectedItems.Count == 0) return null;
            return listViewJobs.SelectedItems[0].Tag as CorrectionJob;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var job = SelectedJob();
            if (job == null) return;
            var full = _repo.GetJobWithItems(job.Id);
            if (full == null) return;
            using var dlg = new CorrectionEditorForm(_repo, full);
            if (dlg.ShowDialog(this) == DialogResult.OK) RefreshList();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var job = SelectedJob();
            if (job == null) return;
            if (MessageBox.Show($"Delete job '{job.Name}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _repo.DeleteJob(job.Id);
                RefreshList();
            }
        }

        private void btnDryRun_Click(object sender, EventArgs e)
        {
            var job = SelectedJob();
            if (job == null) return;
            if (_printer == null) { MessageBox.Show("No printer connected."); return; }
            var full = _repo.GetJobWithItems(job.Id);
            if (full == null) return;
            RunPipeline(full, dryRun: true);
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            var job = SelectedJob();
            if (job == null) return;
            if (_printer == null) { MessageBox.Show("No printer connected."); return; }
            var full = _repo.GetJobWithItems(job.Id);
            if (full == null) return;
            if (MessageBox.Show($"Execute job '{job.Name}'? This will fiscalize receipts.", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            RunPipeline(full, dryRun: false);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }

        private void RunPipeline(CorrectionJob job, bool dryRun)
        {
            txtLog.Clear();
            progressBar.Value = 0;
            progressBar.Maximum = job.Items.Count > 0 ? job.Items.Count : 1;
            btnExecute.Enabled = false;
            btnDryRun.Enabled = false;
            btnCancel.Enabled = true;
            _cts = new CancellationTokenSource();

            var pipeline = new CorrectionPipeline(_printer!, _repo);
            pipeline.LogMessage += msg => Invoke(() => txtLog.AppendText(msg + Environment.NewLine));
            pipeline.Progress += (done, total) => Invoke(() => { progressBar.Value = done; });

            System.Threading.Tasks.Task.Run(async () =>
            {
                try
                {
                    if (dryRun) await pipeline.DryRunAsync(job, _cts.Token);
                    else await pipeline.ExecuteAsync(job, _cts.Token);
                }
                finally
                {
                    Invoke(() =>
                    {
                        btnExecute.Enabled = true;
                        btnDryRun.Enabled = true;
                        btnCancel.Enabled = false;
                        RefreshList();
                    });
                }
            });
        }
    }
}
