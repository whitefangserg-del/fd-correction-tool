using System;
using System.Collections.Generic;

namespace FdCorrectionTool
{
    public enum JobStatus
    {
        Draft,
        Pending,
        Running,
        Completed,
        PartiallyCompleted,
        Failed,
        Cancelled
    }

    public class CorrectionJob
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int FdFrom { get; set; }
        public int FdTo { get; set; }
        public string OverridesJson { get; set; } = "{}";
        public JobStatus Status { get; set; } = JobStatus.Draft;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public List<CorrectionJobItem> Items { get; set; } = new List<CorrectionJobItem>();
    }
}
