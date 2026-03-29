// Stub for TerminalUi — the actual implementation is a Windows Form not included in this port.
using System.Windows.Forms;

namespace FdCorrectionTool
{
    internal class TerminalUi : Form
    {
        public const int IND_CELL_PROCESSING_STATUS = 5;

        private readonly TerminalFnExchange _owner;

        public TerminalUi(TerminalFnExchange owner)
        {
            _owner = owner;
        }

        public string VisualLogUpdate { get; set; } = "";

        public void FlowOfTime(bool v) { }
        public void SimpleAddText(string text) { }
        public void UpdateStatusArea(string status, object? extra = null, double progress = -1) { }
        public void UpdateInfoPanel() { }
        public void ReadedFdToPanelFT(System.Collections.Generic.List<FTag> tags) { }
        public void AddFdToTv(object doc) { }
        public void FillRegTable() { }
        public void RefreshRowTagInfoExternul(object? row = null) { }

        public DataGridView dataGridView_ftagListToPerform { get; } = new DataGridView();
    }
}
