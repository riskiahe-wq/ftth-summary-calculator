using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace FtthCalc
{
    public sealed class MainForm : Form
    {
        private const string CdnJszip = "https://cdnjs.cloudflare.com/ajax/libs/jszip/3.10.1/jszip.min.js";

        private const string PrintBridgeJs = @"(function () {
  if (!(window.chrome && window.chrome.webview)) { return; }
  var nativePrint = window.print;
  window.print = function () {
    try { window.chrome.webview.postMessage('print'); }
    catch (e) { if (nativePrint) { nativePrint.call(window); } }
  };
})();";

        private readonly WebView2 _web = new WebView2();
        private readonly Label _splash = new Label();
        private string _workDir;

        public MainForm()
        {
            Text = "FTTH Line Summary Calculator v1.4";
            BackColor = Color.FromArgb(22, 36, 59);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1420, 900);
            MinimumSize = new Size(1024, 640);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            _web.Dock = DockStyle.Fill;
            Controls.Add(_web);

            _splash.Dock = DockStyle.Fill;
            _splash.TextAlign = ContentAlignment.MiddleCenter;
            _splash.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
            _splash.Text = "Menyiapkan FTTH Line Summary Calculator...";
            _splash.BackColor = Color.FromArgb(22, 36, 59);
            _splash.ForeColor = Color.FromArgb(200, 214, 236);
            Controls.Add(_splash);
            _splash.BringToFront();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            var screen = Screen.PrimaryScreen;
            if (screen != null && screen.WorkingArea.Width < 1500)
            {
                WindowState = FormWindowState.Maximized;
            }

            await InitAsync();
        }

        private async Task InitAsync()
        {
            try
            {
                _workDir = PrepareWorkingFiles();

                var env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(_workDir, "WebView2"));
                await _web.EnsureCoreWebView2Async(env);

                var settings = _web.CoreWebView2.Settings;
                settings.AreDevToolsEnabled = false;
                settings.AreDefaultContextMenusEnabled = true;
                settings.IsStatusBarEnabled = false;
                settings.AreBrowserAcceleratorKeysEnabled = true;
                settings.IsSwipeNavigationEnabled = false;
                settings.IsPasswordAutosaveEnabled = false;
                settings.IsGeneralAutofillEnabled = false;
                settings.IsZoomControlEnabled = true;

                _web.CoreWebView2.WebMessageReceived += OnWebMessage;
                _web.CoreWebView2.DownloadStarting += OnDownloadStarting;
                _web.CoreWebView2.NewWindowRequested += (s, ev) => { ev.Handled = true; };

                await _web.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(PrintBridgeJs);

                _web.NavigationCompleted += (s, ev) =>
                {
                    _splash.Visible = false;
                    if (!ev.IsSuccess)
                    {
                        MessageBox.Show(
                            this,
                            "Gagal memuat antarmuka.\r\nStatus: " + ev.WebErrorStatus,
                            "FTTH Line Summary Calculator",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                _web.CoreWebView2.Navigate(new Uri(Path.Combine(_workDir, "app.html")).AbsoluteUri);
            }
            catch (Exception ex)
            {
                _splash.Visible = false;
                MessageBox.Show(
                    this,
                    "WebView2 tidak bisa dijalankan di komputer ini.\r\n\r\n" + ex.Message +
                    "\r\n\r\nPastikan Microsoft Edge WebView2 Runtime terpasang.",
                    "FTTH Line Summary Calculator",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string PrepareWorkingFiles()
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "FTTH-Line-Summary");

            try
            {
                Directory.CreateDirectory(dir);
            }
            catch
            {
                dir = Path.Combine(Path.GetTempPath(), "FTTH-Line-Summary");
                Directory.CreateDirectory(dir);
            }

            // JSZip ditanam di dalam exe supaya import KMZ tetap jalan tanpa internet.
            string html = ReadResource("app.html").Replace(CdnJszip, "jszip.min.js");
            File.WriteAllText(Path.Combine(dir, "app.html"), html, new UTF8Encoding(false));
            File.WriteAllText(Path.Combine(dir, "jszip.min.js"), ReadResource("jszip.min.js"), new UTF8Encoding(false));
            return dir;
        }

        private static string ReadResource(string name)
        {
            var asm = Assembly.GetExecutingAssembly();
            using var stream = asm.GetManifestResourceStream(name)
                ?? throw new InvalidOperationException("Resource tidak ditemukan: " + name);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return reader.ReadToEnd();
        }

        private void OnWebMessage(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string message;
            try { message = e.TryGetWebMessageAsString(); }
            catch { return; }

            if (message == "print")
            {
                try { _web.CoreWebView2.ShowPrintUI(CoreWebView2PrintDialogKind.Browser); }
                catch { }
            }
        }

        private void OnDownloadStarting(object sender, CoreWebView2DownloadStartingEventArgs e)
        {
            var deferral = e.GetDeferral();
            BeginInvoke(new Action(() =>
            {
                try
                {
                    string suggested = Path.GetFileName(e.ResultFilePath);
                    if (string.IsNullOrWhiteSpace(suggested)) suggested = "FTTH_LINE_SUMMARY.csv";

                    using var dialog = new SaveFileDialog
                    {
                        Title = "Simpan file",
                        FileName = suggested,
                        Filter = "CSV (*.csv)|*.csv|Semua file (*.*)|*.*",
                        InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        OverwritePrompt = true
                    };

                    if (dialog.ShowDialog(this) == DialogResult.OK) e.ResultFilePath = dialog.FileName;
                    else e.Cancel = true;
                }
                catch
                {
                    e.Cancel = true;
                }
                finally
                {
                    deferral.Complete();
                }
            }));
        }
    }
}