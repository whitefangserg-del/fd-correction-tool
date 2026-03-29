using System;
using System.Windows.Forms;

namespace FdCorrectionTool
{
    public partial class MainForm : Form
    {
        private readonly JobRepository _repo;
        private FiscalPrinter? _printer;

        public MainForm()
        {
            InitializeComponent();
            _repo = new JobRepository(AppDatabase.ConnectionString);
            AppSettings.LoadSettings();
        }

        // ── Log ─────────────────────────────────────────────────────────────────

        public void PushMessage(string message)
        {
            if (InvokeRequired) { Invoke(() => PushMessage(message)); return; }
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        // ── Toolbar events ───────────────────────────────────────────────────────

        private void btnNewJob_Click(object sender, EventArgs e)
        {
            using var dlg = new CorrectionEditorForm(_repo);
            if (dlg.ShowDialog(this) == DialogResult.OK)
                RefreshJobList();
        }

        private void btnOpenJobs_Click(object sender, EventArgs e)
        {
            using var dlg = new JobsForm(_repo);
            dlg.ShowDialog(this);
            RefreshJobList();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using var dlg = new SourceForm();
            dlg.ShowDialog(this);
        }

        private void btnReadReceipts_Click(object sender, EventArgs e)
        {
            if (_printer == null) { MessageBox.Show("Connect to a fiscal printer first.", "No Printer", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using var dlg = new ReadReceiptsForm(_printer, _repo);
            dlg.ShowDialog(this);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                ConnectPrinter();
                PushMessage("Connected successfully.");
                lblStatus.Text = "Connected";
                lblStatus.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                PushMessage($"Connection failed: {ex.Message}");
                lblStatus.Text = "Disconnected";
                lblStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void ConnectPrinter()
        {
            _printer = new AtolAdapter();
            _printer.Connect();
        }

        private void RefreshJobList()
        {
            listViewJobs.Items.Clear();
            var jobs = _repo.GetAllJobs();
            foreach (var j in jobs)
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

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshJobList();
        }
    }
}
