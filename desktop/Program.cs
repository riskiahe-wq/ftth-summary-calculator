using System;
using System.Threading;
using System.Windows.Forms;

namespace FtthCalc
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            using var mutex = new Mutex(true, @"Local\FTTH.LineSummary.Calculator.v14", out bool isNew);
            if (!isNew)
            {
                MessageBox.Show(
                    "FTTH Line Summary Calculator sudah berjalan.\r\nCek taskbar / jendela yang sudah terbuka.",
                    "FTTH Line Summary Calculator",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (s, e) => ShowFatal(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowFatal(e.ExceptionObject as Exception);

            Application.Run(new MainForm());
        }

        private static void ShowFatal(Exception ex)
        {
            MessageBox.Show(
                "Terjadi kesalahan:\r\n\r\n" + (ex == null ? "tidak diketahui" : ex.Message),
                "FTTH Line Summary Calculator",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}