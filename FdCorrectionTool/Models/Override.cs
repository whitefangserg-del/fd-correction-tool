using System;

namespace FdCorrectionTool
{
    /// <summary>Generic override container — wraps an optional value with an Enabled flag.</summary>
    public class Override<T>
    {
        public bool Enabled { get; set; }
        public T? Value { get; set; }

        public Override() { }
        public Override(bool enabled, T? value) { Enabled = enabled; Value = value; }
    }
}
