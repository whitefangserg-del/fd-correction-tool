using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace FdCorrectionTool
{
    /// <summary>Form to read fiscal documents from printer and add them to a job.</summary>
    public partial class ReadReceiptsForm : Form
    {
        private readonly FiscalPrinter _printer;
        private readonly JobRepository _repo;
        private readonly List<FiscalPrinter.FnReadedDocument> _readDocs = new();
        private CancellationTokenSource? _cts;

        public ReadReceiptsForm(FiscalPrinter printer, JobRepository repo)
        {
            InitializeComponent();
            _printer = printer;
            _repo = repo;
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            int from = (int)nudFdFrom.Value;
            int to = (int)nudFdTo.Value;
            if (from > to) { MessageBox.Show("FD From must be ≤ FD To."); return; }

            _readDocs.Clear();
            listViewReceipts.Items.Clear();
            progressBar.Value = 0;
            progressBar.Maximum = to - from + 1;
            btnRead.Enabled = false;
            btnCancel.Enabled = true;
            _cts = new CancellationTokenSource();

            System.Threading.Tasks.Task.Run(() =>
            {
                for (int fd = from; fd <= to; fd++)
                {
                    if (_cts.Token.IsCancellationRequested) break;
                    try
                    {
                        var doc = _printer.ReadFD(fd, true);
                        if (doc.Equals(FiscalPrinter.FnReadedDocument.EmptyFD)) continue;
                        Invoke(() =>
                        {
                            _readDocs.Add(doc);
                            var lvi = new ListViewItem(doc.Number.ToString());
                            lvi.SubItems.Add(doc.Type.ToString());
                            lvi.SubItems.Add(doc.Time.ToString("g"));
                            lvi.SubItems.Add(doc.Summ.ToString("F2"));
                            lvi.Tag = doc;
                            listViewReceipts.Items.Add(lvi);
                            progressBar.Value = fd - from + 1;
                        });
                    }
                    catch (Exception ex) { LogHandle.ol($"FD#{fd}: {ex.Message}"); }
                }
                Invoke(() => { btnRead.Enabled = true; btnCancel.Enabled = false; });
            }, _cts.Token);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
            btnRead.Enabled = true;
            btnCancel.Enabled = false;
        }

        private void btnCreateJob_Click(object sender, EventArgs e)
        {
            if (_readDocs.Count == 0) { MessageBox.Show("No receipts loaded."); return; }
            var jobName = txtJobName.Text.Trim();
            if (string.IsNullOrWhiteSpace(jobName)) jobName = $"Job {DateTime.Now:yyyy-MM-dd HH:mm}";

            var job = new CorrectionJob
            {
                Name = jobName,
                FdFrom = (int)nudFdFrom.Value,
                FdTo = (int)nudFdTo.Value,
                OverridesJson = "{}",
                Status = JobStatus.Pending
            };
            _repo.InsertJob(job);

            foreach (var doc in _readDocs)
            {
                var item = new CorrectionJobItem
                {
                    JobId = job.Id,
                    FdNumber = doc.Number,
                    OriginalReceiptJson = Newtonsoft.Json.JsonConvert.SerializeObject(doc.Cheque ?? new FiscalCheque()),
                    Status = ItemStatus.Pending
                };
                _repo.InsertItem(item);
            }

            MessageBox.Show($"Job '{jobName}' created with {_readDocs.Count} receipts.", "Job Created",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
