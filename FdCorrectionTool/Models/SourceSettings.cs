using System;

namespace FdCorrectionTool
{
    public enum PrinterType { Atol, Shtrih, TerminalFn }
    public enum ConnectionType { USB, COM, TCP }

    public class SourceSettings
    {
        public int Id { get; set; }
        public string Name { get; set; } = "Default";
        public PrinterType PrinterType { get; set; } = PrinterType.Atol;
        public ConnectionType ConnectionType { get; set; } = ConnectionType.USB;
        public string ComPort { get; set; } = "COM1";
        public string IpAddress { get; set; } = "192.168.1.100";
        public int IpPort { get; set; } = 7779;
        public int DevicePassword { get; set; } = 30;
        public int UserPassword { get; set; } = 1;
        public int SysAdminPassword { get; set; } = 30;
        public bool IsDefault { get; set; }
    }
}
