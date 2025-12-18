using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace SimpleTaskManagerV2
{
    public partial class EnterScreen : Form
    {
        private float originalWidth;
        private float originalHeight;
        private Dictionary<Control, Rectangle> originalBounds = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();

        public EnterScreen()
        {
            InitializeComponent();
        }

        private void EnterPage_Load(object sender, EventArgs e)
        {
            originalWidth = this.Width;
            originalHeight = this.Height;

            originalBounds.Clear();
            originalFontSizes.Clear();

            SaveOriginal(this);

            int w = Screen.PrimaryScreen.Bounds.Width;
            int h = Screen.PrimaryScreen.Bounds.Height;
            this.Location = new Point(0, 0);
            this.Size = new Size(w, h);
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

            RoundControl(panel2, 25);
        }
        private void SaveOriginal(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                originalBounds[c] = c.Bounds;
                originalFontSizes[c] = c.Font.Size;
                if (c.Controls.Count > 0)
                    SaveOriginal(c);
            }
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (originalWidth <= 0 || originalHeight <= 0)
                return;

            float scaleX = this.Width / originalWidth;
            float scaleY = this.Height / originalHeight;

            float scale = Math.Min(scaleX, scaleY);

            ScaleControls(this, scale);

            RoundControl(panel2, 25);
        }

        private void ScaleControls(Control parent, float scale)
        {
            foreach (Control c in parent.Controls)
            {
                if (!originalBounds.ContainsKey(c))
                    continue;

                Rectangle original = originalBounds[c];

                c.SetBounds(
                    (int)(original.X * scale),
                    (int)(original.Y * scale),
                    (int)(original.Width * scale),
                    (int)(original.Height * scale)
                );

                if (originalFontSizes.ContainsKey(c))
                {
                    float newFontSize = originalFontSizes[c] * scale;
                    c.Font = new Font(c.Font.FontFamily, newFontSize);
                }

                if (c.Controls.Count > 0)
                    ScaleControls(c, scale);
            }
        }
        private void RoundControl(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int r = radius;
            path.StartFigure();
            path.AddArc(0, 0, r, r, 180, 90);
            path.AddLine(r, 0, control.Width - r, 0);
            path.AddArc(control.Width - r, 0, r, r, 270, 90);
            path.AddLine(control.Width, r, control.Width, control.Height - r);
            path.AddArc(control.Width - r, control.Height - r, r, r, 0, 90);
            path.AddLine(control.Width - r, control.Height, r, control.Height);
            path.AddArc(0, control.Height - r, r, r, 90, 90);
            path.AddLine(0, control.Height - r, 0, r);
            path.CloseFigure();

            control.Region = new Region(path);
        }

        private void EnterButton_Click(object sender, EventArgs e)
        {
            AllTaskScreen task = new AllTaskScreen();
            task.ShowDialog();
        }
    }
}