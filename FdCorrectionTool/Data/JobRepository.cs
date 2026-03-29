using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;

namespace FdCorrectionTool
{
    public class JobRepository
    {
        private readonly string _connectionString;

        public JobRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ── Jobs ────────────────────────────────────────────────────────────────

        public int InsertJob(CorrectionJob job)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO CorrectionJobs (Name, FdFrom, FdTo, OverridesJson, Status, CreatedAt)
                VALUES ($name, $fdFrom, $fdTo, $ov, $status, $created);
                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$name", job.Name);
            cmd.Parameters.AddWithValue("$fdFrom", job.FdFrom);
            cmd.Parameters.AddWithValue("$fdTo", job.FdTo);
            cmd.Parameters.AddWithValue("$ov", job.OverridesJson);
            cmd.Parameters.AddWithValue("$status", (int)job.Status);
            cmd.Parameters.AddWithValue("$created", job.CreatedAt.ToString("o"));
            job.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return job.Id;
        }

        public void UpdateJobStatus(int jobId, JobStatus status, DateTime? completedAt = null)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE CorrectionJobs SET Status=$s, CompletedAt=$c WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$s", (int)status);
            cmd.Parameters.AddWithValue("$c", completedAt.HasValue ? (object)completedAt.Value.ToString("o") : DBNull.Value);
            cmd.Parameters.AddWithValue("$id", jobId);
            cmd.ExecuteNonQuery();
        }

        public List<CorrectionJob> GetAllJobs()
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id,Name,FdFrom,FdTo,OverridesJson,Status,CreatedAt,CompletedAt FROM CorrectionJobs ORDER BY Id DESC;";
            using var reader = cmd.ExecuteReader();
            var list = new List<CorrectionJob>();
            while (reader.Read())
            {
                list.Add(ReadJob(reader));
            }
            return list;
        }

        public CorrectionJob? GetJobWithItems(int jobId)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            CorrectionJob? job = null;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id,Name,FdFrom,FdTo,OverridesJson,Status,CreatedAt,CompletedAt FROM CorrectionJobs WHERE Id=$id;";
                cmd.Parameters.AddWithValue("$id", jobId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read()) job = ReadJob(reader);
            }
            if (job == null) return null;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id,JobId,FdNumber,OriginalReceiptJson,CorrectionReceiptJson,Status,ErrorText,CreatedAt,ProcessedAt FROM CorrectionJobItems WHERE JobId=$id ORDER BY FdNumber;";
                cmd.Parameters.AddWithValue("$id", jobId);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) job.Items.Add(ReadItem(reader));
            }
            return job;
        }

        public void DeleteJob(int jobId)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM CorrectionJobs WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$id", jobId);
            cmd.ExecuteNonQuery();
        }

        // ── Items ────────────────────────────────────────────────────────────────

        public int InsertItem(CorrectionJobItem item)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO CorrectionJobItems (JobId, FdNumber, OriginalReceiptJson, CorrectionReceiptJson, Status, ErrorText, CreatedAt)
                VALUES ($jobId, $fd, $orig, $corr, $status, $err, $created);
                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$jobId", item.JobId);
            cmd.Parameters.AddWithValue("$fd", item.FdNumber);
            cmd.Parameters.AddWithValue("$orig", item.OriginalReceiptJson);
            cmd.Parameters.AddWithValue("$corr", item.CorrectionReceiptJson);
            cmd.Parameters.AddWithValue("$status", (int)item.Status);
            cmd.Parameters.AddWithValue("$err", (object?)item.ErrorText ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$created", item.CreatedAt.ToString("o"));
            item.Id = Convert.ToInt32(cmd.ExecuteScalar());
            return item.Id;
        }

        public void UpdateItem(CorrectionJobItem item)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE CorrectionJobItems
                SET CorrectionReceiptJson=$corr, Status=$status, ErrorText=$err, ProcessedAt=$proc
                WHERE Id=$id;";
            cmd.Parameters.AddWithValue("$corr", item.CorrectionReceiptJson);
            cmd.Parameters.AddWithValue("$status", (int)item.Status);
            cmd.Parameters.AddWithValue("$err", (object?)item.ErrorText ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$proc", item.ProcessedAt.HasValue ? (object)item.ProcessedAt.Value.ToString("o") : DBNull.Value);
            cmd.Parameters.AddWithValue("$id", item.Id);
            cmd.ExecuteNonQuery();
        }

        public List<CorrectionJobItem> GetItemsForJob(int jobId)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id,JobId,FdNumber,OriginalReceiptJson,CorrectionReceiptJson,Status,ErrorText,CreatedAt,ProcessedAt FROM CorrectionJobItems WHERE JobId=$id ORDER BY FdNumber;";
            cmd.Parameters.AddWithValue("$id", jobId);
            using var reader = cmd.ExecuteReader();
            var list = new List<CorrectionJobItem>();
            while (reader.Read()) list.Add(ReadItem(reader));
            return list;
        }

        // ── Helpers ──────────────────────────────────────────────────────────────

        private static CorrectionJob ReadJob(SqliteDataReader r)
        {
            var job = new CorrectionJob
            {
                Id = r.GetInt32(0),
                Name = r.GetString(1),
                FdFrom = r.GetInt32(2),
                FdTo = r.GetInt32(3),
                OverridesJson = r.GetString(4),
                Status = (JobStatus)r.GetInt32(5),
                CreatedAt = DateTime.Parse(r.GetString(6))
            };
            if (!r.IsDBNull(7)) job.CompletedAt = DateTime.Parse(r.GetString(7));
            return job;
        }

        private static CorrectionJobItem ReadItem(SqliteDataReader r)
        {
            var item = new CorrectionJobItem
            {
                Id = r.GetInt32(0),
                JobId = r.GetInt32(1),
                FdNumber = r.GetInt32(2),
                OriginalReceiptJson = r.GetString(3),
                CorrectionReceiptJson = r.GetString(4),
                Status = (ItemStatus)r.GetInt32(5),
                ErrorText = r.IsDBNull(6) ? null : r.GetString(6),
                CreatedAt = DateTime.Parse(r.GetString(7))
            };
            if (!r.IsDBNull(8)) item.ProcessedAt = DateTime.Parse(r.GetString(8));
            return item;
        }
    }
}
