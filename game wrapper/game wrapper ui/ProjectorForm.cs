using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace game_wrapper_ui
{
    public partial class ProjectorForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint nFlags);
        [DllImport("user32.dll")]
        static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [DllImport("dwmapi.dll")]
        static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out RECT pvAttribute, int cbAttribute);
        [DllImport("user32.dll")]
        static extern bool IsWindow(IntPtr hWnd);
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        public IntPtr TargetHwnd;
        private System.Windows.Forms.Timer _updateTimer;
        private Bitmap _screenCapture = null;
        private readonly object _lockObj = new object();

        const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        const uint PW_RENDERFULLCONTENT = 2;

        public ProjectorForm(IntPtr gameHwnd, int fps)
        {
            SetProcessDPIAware();

            InitializeComponent();
            this.TargetHwnd = gameHwnd;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |ControlStyles.OptimizedDoubleBuffer, true);
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.BackColor = Color.Black;
            //this.BackgroundImageLayout = ImageLayout.Stretch;

            int initialStyle = GetWindowLong(this.Handle, -20);
            SetWindowLong(this.Handle, -20, initialStyle | 0x80000 | 0x20);
            SetLayeredWindowAttributes(this.Handle, 0, 255, 0x02);

            _updateTimer = new System.Windows.Forms.Timer();
            _updateTimer.Interval = (fps > 0) ? 1000 / fps : 16;
            _updateTimer.Tick += CaptureAndDraw;
            _updateTimer.Start();
        }

        private void CaptureAndDraw(object sender, EventArgs e)
        {
            if (TargetHwnd == IntPtr.Zero || !IsWindow(TargetHwnd)) return;

            // Use a simpler, more reliable Rect grab first
            if (!GetWindowRect(TargetHwnd, out RECT rect)) return;

            int width = rect.Right - rect.Left;
            int height = rect.Bottom - rect.Top;

            // If the game is minimized, the width might be tiny/negative
            if (width < 10 || height < 10) return;

            lock (_lockObj)
            {
                if (_screenCapture == null || _screenCapture.Width != width || _screenCapture.Height != height)
                {
                    _screenCapture?.Dispose();
                    _screenCapture = new Bitmap(width, height);
                }

                using (Graphics g = Graphics.FromImage(_screenCapture))
                {
                    // Get the internal device context of our bitmap
                    IntPtr hdc = g.GetHdc();
                    try
                    {
                        // We ask the Game Window (TargetHwnd) to print its pixels onto our HDC
                        PrintWindow(TargetHwnd, hdc, PW_RENDERFULLCONTENT);
                    }
                    finally
                    {
                        g.ReleaseHdc(hdc);
                    }
                }
            }
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            lock (_lockObj)
            {
                if (_screenCapture != null)
                {
                    e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                    e.Graphics.DrawImage(_screenCapture, 0, 0, this.Width, this.Height);
                } 
                else
                {
                    e.Graphics.DrawString("Waiting for Game Capture...", this.Font, Brushes.White, 10, 10);
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _updateTimer.Stop();
            _screenCapture?.Dispose();
            base.OnFormClosing(e);
        }
    }
}


