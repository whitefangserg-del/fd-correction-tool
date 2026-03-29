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
            try
            {
                AppDatabase.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка инициализации базы данных:\n{ex.Message}",
                    "FD Correction Tool",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            Application.Run(new MainForm());
        }
    }
}
