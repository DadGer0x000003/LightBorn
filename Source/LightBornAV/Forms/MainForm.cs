
using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;

using MetroFramework.Forms;

using LightBorn.Scanning;
using LightBorn.Protection;

namespace LightBorn.Forms
{
    public partial class MainForm : MetroForm
    {
        private NotifyIcon trayIcon;

        #region WinApi


        private const int WM_CLIPBOARDUPDATE = 0x031D;
        private static readonly IntPtr HWND_MESSAGE = new IntPtr(-3);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);


        #endregion


        public MainForm()
        {
            trayIcon = new NotifyIcon();
            trayIcon.Icon = Properties.Resources.tray;
            trayIcon.Visible = true;
            trayIcon.Text = "LightBorn";

            trayIcon.Click += (sender, e) =>
            {
                Show();
                WindowState = FormWindowState.Normal;
            };

            FormClosing += (sender, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    e.Cancel = true;
                    Hide();
                }
            };

           

            InitializeComponent(); 

            // Show startup entries
            metroTabPageStartup.Enter += (sender, e) => {
                dataGridViewStartup.Rows.Clear();
                foreach (var item in Scanning.Autorun.GetAllAutorunEntries())
                {
                    dataGridViewStartup.Rows.Add(item.Name, item.Type.ToString(), item.ExecutablePath, item.Arguments, item.Description);
                }
            };

            // Show processes entries
            metroTabPageProcesses.Enter += (sender, e) => {
                dataGridViewProcesses.Rows.Clear();
                foreach (var item in Scanning.Processes.Scan())
                {
                    dataGridViewProcesses.Rows.Add(item.Id, item.Name, item.ExecutablePath, item.CommandLine, item.Memory);
                }
            };


            // Load config checkboxes states
            metroCheckBoxProtectStealers.Checked = Program.configData.ProtectDataTheft;
            metroCheckBoxProtectModifications.Checked = Program.configData.ProtectModifications;
            metroCheckBoxProtectUAC.Checked = Program.configData.ProtectUACBypass;
            metroCheckBoxProtectUSB.Checked = Program.configData.ProtectBadUSB;
            metroCheckBoxScarecrow.Checked = Program.configData.ScarecrowFeature;
            metroCheckBoxActivityCleaner.Checked = Program.configData.HistoryCleaner;
        }
       

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            trayIcon.Dispose();
            base.OnFormClosed(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            // Register for clipboard update notifications
            if (!AddClipboardFormatListener(this.Handle))
            {
                MessageBox.Show("Failed to register clipboard listener.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            // Unregister clipboard notifications
            RemoveClipboardFormatListener(this.Handle);
            base.OnHandleDestroyed(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_CLIPBOARDUPDATE)
            {
                if (Clipboard.ContainsText())
                {
                    CryptoAddress.CheckClipboard(Clipboard.GetText());
                }
            }
            base.WndProc(ref m);
        }


        private void metroButtonSaveConfig_Click(object sender, EventArgs e) => Settings.SaveConfig();

        private async void metroButtonUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Вызываем асинхронный метод и ждем его завершения
                OperationStatus status = await NetworkMonitor.DownloadLatestAsync(progress =>
                {
                    // Обновление метки и прогресс-бара
                    metroLabelUpdateNetworkThreads.Text = $"Network threats updating {progress}%";
                    metroProgressBarUpdate.Value = progress;
                });

                // Обновляем статус на основе результата
                if (status.Status)
                {
                    metroLabelUpdateNetworkThreads.Text = "Network threats updated successfully";
                }
                else
                {
                    metroLabelUpdateNetworkThreads.Text = $"Network threats update failed: {status.Message}";
                }
            }
            catch (Exception ex)
            {
                // Обработка исключений
                metroLabelUpdateNetworkThreads.Text = $"An error occurred: {ex.Message}";
            }
            metroProgressBarUpdate.Value = 0;
        }

    }
}
