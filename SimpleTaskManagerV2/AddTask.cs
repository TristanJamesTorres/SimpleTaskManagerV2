using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SimpleTaskManagerV2
{
    public partial class AddTask : Form
    {
        private float originalWidth = 1260;
        private float originalHeight = 840;
        private Dictionary<Control, Rectangle> originalBounds = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();
        private Dictionary<Control, FontStyle> originalFontStyles = new Dictionary<Control, FontStyle>();

        // Windows API to hide taskbar auto-hide behavior and maximize properly
        [DllImport("user32.dll")]
        private static extern bool SystemParametersInfo(int uAction, int uParam, ref RECT lpvParam, int fuWinIni);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        private const int SPI_GETWORKAREA = 0x0030;

        public AddTask()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void AddTask_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1260, 840);
            this.MinimumSize = new Size(1260, 840);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.FormBorderStyle = FormBorderStyle.Sizable;

            Screen screen = Screen.FromControl(this);
            this.MaximizedBounds = new Rectangle(0, 0, 2520, 1680);

            originalWidth = this.ClientSize.Width;
            originalHeight = this.ClientSize.Height;

            originalBounds.Clear();
            originalFontSizes.Clear();
            originalFontStyles.Clear();

            SaveOriginal(this);

            this.Resize += AddTask_Resize;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style |= 0x00040000; // WS_SIZEBOX
                return cp;
            }
        }

        private void AddTask_Resize(object sender, EventArgs e)
        {
            if (originalWidth > 0 && originalHeight > 0)
            {
                if (this.WindowState == FormWindowState.Maximized)
                {
                    this.MaximizedBounds = new Rectangle(0, 0, 2520, 1680);
                }

                if (this.WindowState != FormWindowState.Minimized)
                {
                    ScaleControls();
                }
            }
        }

        private void ScaleControls()
        {
            float scaleX = (float)this.ClientSize.Width / originalWidth;
            float scaleY = (float)this.ClientSize.Height / originalHeight;

            ScaleControl(this, scaleX, scaleY);
        }

        private void ScaleControl(Control parent, float scaleX, float scaleY)
        {
            foreach (Control c in parent.Controls)
            {
                if (originalBounds.ContainsKey(c))
                {
                    Rectangle origBounds = originalBounds[c];

                    c.Left = (int)(origBounds.Left * scaleX);
                    c.Top = (int)(origBounds.Top * scaleY);
                    c.Width = (int)(origBounds.Width * scaleX);
                    c.Height = (int)(origBounds.Height * scaleY);

                    if (c is Button)
                    {
                        Button btn = (Button)c;
                        if (btn.Image != null && btn.Name != "")
                        {
                            Image originalImage = btn.Image;
                            int newImageWidth = (int)(originalImage.Width * Math.Min(scaleX, scaleY));
                            int newImageHeight = (int)(originalImage.Height * Math.Min(scaleX, scaleY));

                            Bitmap scaledImage = new Bitmap(newImageWidth, newImageHeight);
                            using (Graphics g = Graphics.FromImage(scaledImage))
                            {
                                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                g.DrawImage(originalImage, 0, 0, newImageWidth, newImageHeight);
                            }

                            btn.Image = scaledImage;
                        }
                    }

                    if (originalFontSizes.ContainsKey(c) && originalFontStyles.ContainsKey(c))
                    {
                        float newFontSize = originalFontSizes[c] * Math.Min(scaleX, scaleY);
                        c.Font = new Font(c.Font.FontFamily, newFontSize, originalFontStyles[c]);
                    }
                }

                if (c.Controls.Count > 0)
                {
                    ScaleControl(c, scaleX, scaleY);
                }
            }
        }

        private void SaveOriginal(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                originalBounds[c] = c.Bounds;
                originalFontSizes[c] = c.Font.Size;
                originalFontStyles[c] = c.Font.Style;

                if (c.Controls.Count > 0)
                    SaveOriginal(c);
            }
        }

        private void EnterSubjectLabel_Click(object sender, EventArgs e)
        {
        }

        private void SubjectTextbox_TextChanged(object sender, EventArgs e)
        {
        }

        private void EnterDeadlineLabel_Click(object sender, EventArgs e)
        {
        }

        private void DeadlinePicker_ValueChanged(object sender, EventArgs e)
        {
        }

        private void EnterDescriptionLabel_Click(object sender, EventArgs e)
        {
        }

        private void DescriptionTextbox_TextChanged(object sender, EventArgs e)
        {
        }
        private void AddTaskButton_Click(object sender, EventArgs e)
        {
            // Check if either the Subject or Description is empty
            if (string.IsNullOrWhiteSpace(SubjectTextbox.Text) || string.IsNullOrWhiteSpace(DescriptionTextbox.Text))
            {
                MessageBox.Show("Please enter both a Subject and a Description before adding the task.",
                                "Missing Information.",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            Task newTask = new Task
            {
                Subject = SubjectTextbox.Text.Trim(),
                Deadline = DeadlinePicker.Value,
                Description = DescriptionTextbox.Text.Trim()
            };

            newTask.ApplyAutomaticLogic();
            TaskManager.Instance.AddTask(newTask);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}