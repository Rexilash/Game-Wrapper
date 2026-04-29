using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace game_wrapper_ui
{
    public partial class OverlayForm : Form
    {
        const int GWL_EXSTYLE = -20;
        const int WS_EX_LAYERED = 0x80000;
        const int WS_EX_TRANSPARENT = 0x20;

        [DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        public OverlayForm()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;
            this.ShowInTaskbar = false;

            this.BackColor = Color.White;
            this.TransparencyKey = Color.White;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            int initialStyle = GetWindowLong(this.Handle, GWL_EXSTYLE);

            SetWindowLong(this.Handle, GWL_EXSTYLE, initialStyle | WS_EX_LAYERED | WS_EX_TRANSPARENT);

            this.Width = 100;
            this.Height = 100;
            this.Left = (Screen.PrimaryScreen.Bounds.Width / 2) - (this.Width / 2);
            this.Top = (Screen.PrimaryScreen.Bounds.Height / 2) - (this.Height / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (Pen pen = new Pen(Color.Black, 2))
            {
                e.Graphics.DrawLine(pen, 40, 50, 60, 50);
                e.Graphics.DrawLine(pen, 50, 40, 50, 60);
            }
        }
    }
}
