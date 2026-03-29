using System;
using System.Windows.Forms;

namespace FdCorrectionTool
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AppDatabase.Initialize();
            Application.Run(new MainForm());
        }
    }
}
