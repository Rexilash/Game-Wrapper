using System.Diagnostics;
using System.Runtime.InteropServices;
using static game_wrapper_ui.ProjectorForm;

namespace game_wrapper_ui
{
    public partial class MainScreen : Form
    {
        private string selectedStyle = "Borderless";


        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("psapi.dll")]
        static extern bool EmptyWorkingSet(IntPtr hProcess);
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        const int GWL_STYLE = -16;
        const int WS_CAPTION = 0x00C00000;
        const int WS_THICKFRAME = 0x00040000;
        const int WS_MAXIMIZEBOX = 0x00010000;
        const int WS_SYSMENU = 0x00080000;
        const uint SWP_NOSENDCHANGIG = 0x0400;
        const uint SWP_ASYNCWINDOWPOS = 0x4000;

        private OverlayForm _overlay;
        private ProjectorForm _projector;
        private System.Windows.Forms.Timer _anchorTimer;

        public MainScreen()
        {
            InitializeComponent();
            RefreshProcessList();
        }

        private void RefreshProcessList()
        {
            listProcesses.Items.Clear();
            var processes = Process.GetProcesses()
                .Where(p => !string.IsNullOrEmpty(p.MainWindowTitle))
                .OrderByDescending(p => p.WorkingSet64);

            foreach (var p in processes)
            {
                listProcesses.Items.Add(new ProcessItem
                {
                    Name = $"{p.ProcessName} ({p.WorkingSet64 / 1024 / 1024} MB)",
                    Id = p.Id
                });
            }
        }

        private void SaveSettingsToIni()
        {
            string iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.ini");
            using (StreamWriter writer = new StreamWriter(iniPath, false))
            {
                writer.WriteLine("[Video]");
                writer.WriteLine($"Width={numericScreenResW.Value}");
                writer.WriteLine($"Height={numericScreenResH.Value}");
                writer.WriteLine($"WindowStyle={selectedStyle}");

                writer.WriteLine("[Limits]");
                writer.WriteLine($"CoreCount={numericCPU_CoreCount.Value}");
                writer.WriteLine($"MaxRAM_MB={numericRAM.Value}");

                writer.WriteLine("[Features]");
                // This is the toggle your DLL will check
                writer.WriteLine($"Crosshair={(checkBoxCrosshair.Checked ? 1 : 0)}");
            }
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e) // refresh
        {
            listProcesses.Items.Clear();
            Process[] processList = Process.GetProcesses();

            foreach (Process p in processList)
            {
                if (!string.IsNullOrEmpty(p.MainWindowTitle))
                {
                    listProcesses.Items.Add(new ProcessItem { Name = p.ProcessName, Id = p.Id });
                }
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listProcesses.SelectedItem is ProcessItem selected)
            {
                labelProcess.Text = $"Selected: {selected.Name} (ID: {selected.Id})";
                labelProcess.ForeColor = Color.Green;
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void tableResources_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //CPU limits
            int logicalCores = Environment.ProcessorCount;

            numericCPU_CoreCount.Minimum = 1;
            numericCPU_CoreCount.Maximum = logicalCores;
            numericCPU_CoreCount.Value = Math.Min(4, logicalCores);

            //RAM limits
            long totalMemoryBytes = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
            int totalMemoryMB = (int)(totalMemoryBytes / (1024 * 1024));

            numericRAM.Minimum = 500;
            numericRAM.Maximum = totalMemoryMB;
            numericRAM.Value = Math.Min(4096, totalMemoryMB);

            //screen res
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            numericScreenResW.Minimum = 500;
            numericScreenResW.Maximum = screenWidth;
            numericScreenResW.Value = screenWidth;

            numericScreenResH.Minimum = 500;
            numericScreenResH.Maximum = screenHeight;
            numericScreenResH.Value = screenHeight;

            //window styles
            string[] styles = { "Borderless", "Windowed" };
            comboBoxWindowStyle.Items.AddRange(styles);
            comboBoxWindowStyle.SelectedIndex = 0;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxCrosshair.Checked)
            {
                _overlay = new OverlayForm();
                _overlay.Show();
            }
            else
            {
                if (_overlay != null)
                {
                    _overlay.Close();
                    _overlay.Dispose();
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedStyle = comboBoxWindowStyle.SelectedItem.ToString();
        }

        private void buttonApplyConfig_Click(object sender, EventArgs e)
        {
            if (listProcesses.SelectedItem is ProcessItem selected)
            {
                try
                {
                    Process game = Process.GetProcessById(selected.Id);
                    IntPtr hWnd = game.MainWindowHandle;

                    if (hWnd == IntPtr.Zero)
                    {
                        MessageBox.Show("Game window not found. Is it minimized?");
                        return;
                    }

                    if (_overlay != null && !_overlay.IsDisposed) _overlay.Close();
                    if (_projector != null && !_projector.IsDisposed) _projector.Close();

                    // CPU & RAM
                    int cores = (int)numericCPU_CoreCount.Value;
                    game.ProcessorAffinity = (IntPtr)((1 << cores) - 1);
                    EmptyWorkingSet(game.Handle);

                    // Window Styling
                    if (selectedStyle == "Borderless")
                    {
                        int style = GetWindowLong(hWnd, GWL_STYLE);
                        style &= ~(WS_CAPTION | WS_THICKFRAME);
                        SetWindowLong(hWnd, GWL_STYLE, style);

                        int w = (int)numericScreenResW.Value;
                        int h = (int)numericScreenResH.Value;
                        SetWindowPos(hWnd, IntPtr.Zero, 0, 0, w, h, 0x0040 | SWP_NOSENDCHANGIG | SWP_ASYNCWINDOWPOS);
                    }
                    else if (selectedStyle == "Windowed")
                    {
                        int style = GetWindowLong(hWnd, GWL_STYLE);

                        style |= (WS_CAPTION | WS_THICKFRAME | WS_SYSMENU | WS_MAXIMIZEBOX);
                        SetWindowLong(hWnd, GWL_STYLE, style);

                        int w = (int)numericScreenResW.Value;
                        int h = (int)numericScreenResH.Value;

                        int screenW = Screen.PrimaryScreen.Bounds.Width;
                        int screenH = Screen.PrimaryScreen.Bounds.Height;
                        int posX = (screenW / 2) - (w / 2);
                        int posY = (screenH / 2) - (h / 2);

                        SetWindowPos(hWnd, IntPtr.Zero, posX, posY, w, h, 0x0040);
                    }

                    if (checkBox_FullscreenOverlay.Checked)
                    {
                        selectedStyle = "Borderless";

                        _projector = new ProjectorForm(hWnd, 30);
                        _projector.Show();
                    }

                    if (checkBoxCrosshair.Checked)
                    {
                        _overlay = new OverlayForm();

                        if (_projector != null && !_projector.IsDisposed)
                        {
                            _overlay.Owner = _projector;
                        }

                        _overlay.Show();
                    }
                     
                    SaveSettingsToIni();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void numericUpDown1_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void checkBox_FullscreenOverlay_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_FullscreenOverlay.Checked)
            {
                comboBoxWindowStyle.SelectedItem = "Borderless";
                selectedStyle = "Borderless";

                comboBoxWindowStyle.Enabled = false;
            }
            else
            {
                comboBoxWindowStyle.Enabled = true;
            }
        }

        private void MainScreen_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_projector != null) _projector.Dispose();
            if (_overlay != null) _overlay.Dispose();
        }
    }
}
