using System;

namespace FdCorrectionTool
{
    public class ReceiptOverrides
    {
        public Override<string> Cashier { get; set; } = new Override<string>();
        public Override<string> CashierInn { get; set; } = new Override<string>();
        public Override<int> Sno { get; set; } = new Override<int>();
        public Override<int> CorrectionType { get; set; } = new Override<int>();
        public Override<string> CorrectionOrderNumber { get; set; } = new Override<string>();
        public Override<string> CorrectionOrderDescription { get; set; } = new Override<string>();
        public Override<string> CorrectionOrderDate { get; set; } = new Override<string>();
    }
}
