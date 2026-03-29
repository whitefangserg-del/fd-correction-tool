using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace FdCorrectionTool
{
    public static class AppDatabase
    {
        private static string _dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "FdCorrectionTool", "app.db");

        public static string ConnectionString =>
            new SqliteConnectionStringBuilder { DataSource = _dbPath }.ToString();

        public static void Initialize()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_dbPath)!);
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS CorrectionJobs (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name        TEXT NOT NULL,
                    FdFrom      INTEGER NOT NULL DEFAULT 0,
                    FdTo        INTEGER NOT NULL DEFAULT 0,
                    OverridesJson TEXT NOT NULL DEFAULT '{}',
                    Status      INTEGER NOT NULL DEFAULT 0,
                    CreatedAt   TEXT NOT NULL,
                    CompletedAt TEXT
                );
                CREATE TABLE IF NOT EXISTS CorrectionJobItems (
                    Id                   INTEGER PRIMARY KEY AUTOINCREMENT,
                    JobId                INTEGER NOT NULL REFERENCES CorrectionJobs(Id) ON DELETE CASCADE,
                    FdNumber             INTEGER NOT NULL,
                    OriginalReceiptJson  TEXT NOT NULL DEFAULT '{}',
                    CorrectionReceiptJson TEXT NOT NULL DEFAULT '{}',
                    Status               INTEGER NOT NULL DEFAULT 0,
                    ErrorText            TEXT,
                    CreatedAt            TEXT NOT NULL,
                    ProcessedAt          TEXT
                );
                CREATE TABLE IF NOT EXISTS SourceSettings (
                    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name           TEXT NOT NULL,
                    PrinterType    INTEGER NOT NULL DEFAULT 0,
                    ConnectionType INTEGER NOT NULL DEFAULT 0,
                    ComPort        TEXT NOT NULL DEFAULT 'COM1',
                    IpAddress      TEXT NOT NULL DEFAULT '192.168.1.100',
                    IpPort         INTEGER NOT NULL DEFAULT 7779,
                    DevicePassword INTEGER NOT NULL DEFAULT 30,
                    UserPassword   INTEGER NOT NULL DEFAULT 1,
                    SysAdminPassword INTEGER NOT NULL DEFAULT 30,
                    IsDefault      INTEGER NOT NULL DEFAULT 0
                );";
            cmd.ExecuteNonQuery();
        }
    }
}
