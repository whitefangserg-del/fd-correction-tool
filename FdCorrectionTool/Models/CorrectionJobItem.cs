using System;

namespace FdCorrectionTool
{
    public enum ItemStatus
    {
        Pending,
        DryRunOk,
        DryRunFailed,
        Fiscalized,
        Failed,
        Skipped
    }

    public class CorrectionJobItem
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public int FdNumber { get; set; }
        public string OriginalReceiptJson { get; set; } = "{}";
        public string CorrectionReceiptJson { get; set; } = "{}";
        public ItemStatus Status { get; set; } = ItemStatus.Pending;
        public string? ErrorText { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; }
    }
}
