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

        // Constructor now accepts a target window handle (the game or the projector)
        public OverlayForm(Form owner = null)
        {
            InitializeComponent();

            // Basic Window Setup
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.BackColor = Color.White; // Using Magenta is safer for transparency than White
            this.TransparencyKey = Color.White;

            // Set size to a fixed square
            this.Width = 100;
            this.Height = 100;

            Rectangle screen = Screen.PrimaryScreen.Bounds;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point ((screen.Width / 2) - (this.Width /2),
                (screen.Height / 2) - (this.Height /2));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Smooth lines look better for gaming
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Pen pen = new Pen(Color.Lime, 1)) // High-visibility Lime
            {
                int mid = this.Width / 2; // Center point of our 100x100 form
                int size = 5; // Length of the crosshair arms

                e.Graphics.DrawLine(pen, mid - size, mid, mid + size, mid); // Horizontal
                e.Graphics.DrawLine(pen, mid, mid - size, mid, mid + size); // Vertical
            }
        }
    }
}