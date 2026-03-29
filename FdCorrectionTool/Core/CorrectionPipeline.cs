// Portions of this file are ported from leveal/FD-Editor
// (https://github.com/leveal/FD-Editor), used under the terms
// of that project. Attribution: leveal/FD-Editor contributors.
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace FdCorrectionTool
{
    public class CorrectionPipeline
    {
        private readonly FiscalPrinter _printer;
        private readonly JobRepository _repo;

        public CorrectionPipeline(FiscalPrinter printer, JobRepository repo)
        {
            _printer = printer;
            _repo = repo;
        }

        public event Action<string>? LogMessage;
        public event Action<int, int>? Progress;

        public async Task<bool> DryRunAsync(CorrectionJob job, CancellationToken ct = default)
        {
            return await RunAsync(job, dryRun: true, ct: ct);
        }

        public async Task<bool> ExecuteAsync(CorrectionJob job, CancellationToken ct = default)
        {
            return await RunAsync(job, dryRun: false, ct: ct);
        }

        private async Task<bool> RunAsync(CorrectionJob job, bool dryRun, CancellationToken ct)
        {
            Log($"{(dryRun ? "Dry run" : "Execute")} job '{job.Name}' FD {job.FdFrom}-{job.FdTo}");
            var overrides = JsonConvert.DeserializeObject<ReceiptOverrides>(job.OverridesJson) ?? new ReceiptOverrides();
            int total = job.Items.Count;
            int done = 0;
            bool allOk = true;

            foreach (var item in job.Items)
            {
                if (ct.IsCancellationRequested) break;
                try
                {
                    var cheque = JsonConvert.DeserializeObject<FiscalCheque>(item.OriginalReceiptJson) ?? new FiscalCheque();
                    var corrCheque = (FiscalCheque)cheque.Clone();
                    corrCheque.Document = FiscalPrinter.FD_DOCUMENT_NAME_CORRECTION_CHEQUE;

                    ApplyOverrides(corrCheque, overrides);

                    item.CorrectionReceiptJson = JsonConvert.SerializeObject(corrCheque);

                    if (!dryRun)
                    {
                        bool ok = _printer.PerformFD(corrCheque);
                        item.Status = ok ? ItemStatus.Fiscalized : ItemStatus.Failed;
                        item.ProcessedAt = DateTime.UtcNow;
                        if (!ok) { item.ErrorText = "Fiscalization failed"; allOk = false; }
                    }
                    else
                    {
                        item.Status = ItemStatus.DryRunOk;
                    }
                }
                catch (Exception ex)
                {
                    item.Status = dryRun ? ItemStatus.DryRunFailed : ItemStatus.Failed;
                    item.ErrorText = ex.Message;
                    allOk = false;
                    Log($"Error on FD#{item.FdNumber}: {ex.Message}");
                }
                _repo.UpdateItem(item);
                done++;
                Progress?.Invoke(done, total);
                await Task.Yield();
            }

            job.Status = allOk ? JobStatus.Completed : (done == 0 ? JobStatus.Failed : JobStatus.PartiallyCompleted);
            _repo.UpdateJobStatus(job.Id, job.Status);
            Log($"Done: {done}/{total}");
            return allOk;
        }

        private void ApplyOverrides(FiscalCheque cheque, ReceiptOverrides ov)
        {
            if (ov.Cashier.Enabled && ov.Cashier.Value != null)
                cheque.Cashier = ov.Cashier.Value;
            if (ov.CashierInn.Enabled && ov.CashierInn.Value != null)
                cheque.CashierInn = ov.CashierInn.Value;
            if (ov.Sno.Enabled)
                cheque.Sno = ov.Sno.Value;
            if (ov.CorrectionType.Enabled)
            {
                cheque.CorrectionTypeNotFtag = ov.CorrectionType.Value;
                cheque.CorrectionTypeFtag = ov.CorrectionType.Value;
            }
            if (ov.CorrectionOrderNumber.Enabled && ov.CorrectionOrderNumber.Value != null)
                cheque.CorrectionOrderNumber = ov.CorrectionOrderNumber.Value;
            if (ov.CorrectionOrderDescription.Enabled && ov.CorrectionOrderDescription.Value != null)
                cheque.CorrectionDocDescriber = ov.CorrectionOrderDescription.Value;
            if (ov.CorrectionOrderDate.Enabled && ov.CorrectionOrderDate.Value != null
                && DateTime.TryParse(ov.CorrectionOrderDate.Value, out var dt))
                cheque.CorrectionDocumentDate = dt;
        }

        private void Log(string msg) => LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] {msg}");
    }
}
