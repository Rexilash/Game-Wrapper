using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace game_wrapper_ui
{
    public partial class OverlayForm : Form
    {
        // Win32 Constants for click-through and window positioning
        const int GWL_EXSTYLE = -20;
        const int WS_EX_LAYERED = 0x80000;
        const int WS_EX_TRANSPARENT = 0x20;

        // DLL imports
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left, Top, Right, Bottom;
        }

        private IntPtr _targetHwnd = IntPtr.Zero;
        private System.Windows.Forms.Timer _trackingTimer;

        // Constructor
        public OverlayForm(Form owner = null)
        {
            SetProcessDPIAware();

            InitializeComponent();

            // Basic Window Setup
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.BackColor = Color.Black;
            this.TransparencyKey = Color.Black;

            // Set size to a fixed square
            this.Width = 100;
            this.Height = 100;

            int initialStyle = GetWindowLong(this.Handle, -20);
            SetWindowLong(this.Handle, -20, initialStyle | 0x80000 | 0x20);

            Rectangle screen = Screen.PrimaryScreen.Bounds;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point ((screen.Width / 2) - (this.Width /2),
                (screen.Height / 2) - (this.Height /2));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            float centerX = this.ClientRectangle.Width / 2.0f;
            float centerY = this.ClientRectangle.Height / 2.0f;

            using (Pen pen = new Pen(Color.Red, 1))
            {
                float size = 6.0f;

                // Horizontal: (Center - size) to (Center + size)
                e.Graphics.DrawLine(pen, centerX - size, centerY, centerX + size, centerY);

                // Vertical: (Center - size) to (Center + size)
                e.Graphics.DrawLine(pen, centerX, centerY - size, centerX, centerY + size);
            }
        }
        protected override bool ShowWithoutActivation => true;
    }
}