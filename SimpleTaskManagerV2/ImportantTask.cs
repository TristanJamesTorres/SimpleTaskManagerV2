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

namespace SimpleTaskManagerV2
{
    public partial class ImportantTaskScreen : Form
    {
        private float originalWidth;
        private float originalHeight;
        private Dictionary<Control, Rectangle> originalBounds = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();
        private Dictionary<Control, FontStyle> originalFontStyles = new Dictionary<Control, FontStyle>();

        public ImportantTaskScreen()
        {
            InitializeComponent();
        }

        private void ImportantTaskScreen_Load(object sender, EventArgs e)
        {
            originalWidth = this.ClientSize.Width;
            originalHeight = this.ClientSize.Height;

            originalBounds.Clear();
            originalFontSizes.Clear();
            originalFontStyles.Clear();

            SaveOriginal(this);

            RoundControl(panel4, 25);
            RoundControl(panel5, 25);
            RoundControl(panel6, 25);
            RoundControl(panel7, 25);
            RoundControl(AddTaskButton, 20);
            RoundControl(AllTasksButton, 20);
            RoundControl(TodaysTasksButton, 20);
            RoundControl(ImportantTasksButton, 20);

            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

            this.Resize += AllTaskScreen_Resize;
            ScaleControls();

            PriorityCombobox.Items.AddRange(new object[] { "All", "Low", "Medium", "High" });
            PriorityCombobox.SelectedIndex = 0;

            DeadlineCombobox.Items.AddRange(new object[] { "All", "Today", "This Week", "This Month" });
            DeadlineCombobox.SelectedIndex = 0;

            StatusCombobox.Items.AddRange(new object[] { "All", "Pending", "Completed", "Overdue" });
            StatusCombobox.SelectedIndex = 0;

            TaskPanel.Visible = false;

            LoadTasksToUI();
        }
        private void LoadTasksToUI()
        {
            for (int i = TasksFlowContainer.Controls.Count - 1; i >= 0; i--)
            {
                if (TasksFlowContainer.Controls[i] != TaskPanel)
                {
                    TasksFlowContainer.Controls.RemoveAt(i);
                }
            }
            TaskPanel.Visible = false;

            var filteredTasks = TaskManager.Instance.GetAllTasks().Where(t => t.IsImportant).AsEnumerable();

            string selectedPriority = PriorityCombobox.SelectedItem?.ToString() ?? "All";
            if (selectedPriority != "All")
                filteredTasks = filteredTasks.Where(t => t.TaskPriority.ToString() == selectedPriority);

            string selectedStatus = StatusCombobox.SelectedItem?.ToString() ?? "All";
            if (selectedStatus != "All")
                filteredTasks = filteredTasks.Where(t => t.Status.ToString() == selectedStatus);

            string selectedDeadline = DeadlineCombobox.SelectedItem?.ToString() ?? "All";
            DateTime now = DateTime.Now.Date;
            if (selectedDeadline == "Today")
                filteredTasks = filteredTasks.Where(t => t.Deadline.Date == now);
            else if (selectedDeadline == "This Week")
            {
                DateTime startOfWeek = now.AddDays(-(int)now.DayOfWeek);
                DateTime endOfWeek = startOfWeek.AddDays(7);
                filteredTasks = filteredTasks.Where(t => t.Deadline.Date >= startOfWeek && t.Deadline.Date < endOfWeek);
            }
            else if (selectedDeadline == "This Month")
                filteredTasks = filteredTasks.Where(t => t.Deadline.Month == now.Month && t.Deadline.Year == now.Year);

            var finalTaskList = filteredTasks.ToList();

            if (finalTaskList.Count == 0)
            {
                Label lblNoTasks = new Label
                {
                    Text = "no task found",
                    Font = new Font("Segoe UI Semibold", 25F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(174, 111, 190),
                    TextAlign = ContentAlignment.MiddleCenter,
                    AutoSize = false,
                    Size = new Size(TasksFlowContainer.ClientSize.Width - 40, TasksFlowContainer.ClientSize.Height - 40),
                    Margin = new Padding(20)
                };
                TasksFlowContainer.Controls.Add(lblNoTasks);
            }
            else
            {
                foreach (var task in finalTaskList)
                {
                    Panel displayPanel = CreateTaskPanelFromTemplate(task);
                    TasksFlowContainer.Controls.Add(displayPanel);
                }
            }

            UpdateStatistics();
        }
        private Panel CreateTaskPanelFromTemplate(Task task)
        {
            Panel newPanel = new Panel
            {
                Size = new Size(1840, 524),
                BackColor = Color.FromArgb(235, 187, 255),
                Margin = new Padding(9, 9, 9, 15),
                Visible = true
            };
            Label lblStatus = new Label
            {
                Text = task.Status.ToString(),
                Location = new Point(905, 106),
                Size = new Size(200, 38),
                BackColor = Color.FromArgb(174, 111, 190),
                ForeColor = Color.WhiteSmoke,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            CheckBox chkSubject = new CheckBox
            {
                Size = new Size(218, 68),
                Text = task.Subject,
                Location = new Point(20, 22),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 25F, FontStyle.Bold),
                ForeColor = Color.FromArgb(174, 111, 190),
                Checked = task.Status == TaskStatus.Completed
            };
            chkSubject.CheckedChanged += (s, e) =>
            {
                if (chkSubject.Checked)
                {
                    task.Status = TaskStatus.Completed;
                }
                else
                {
                    task.Status = TaskStatus.Pending;
                    task.ApplyAutomaticLogic();
                }

                lblStatus.Text = task.Status.ToString();

                UpdateStatistics();
            };
            newPanel.Controls.Add(chkSubject);

            //Priority Label
            Label lblPriorityTitle = new Label
            {
                Text = "Priority:",
                Location = new Point(20, 106),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(174, 111, 190)
            };
            newPanel.Controls.Add(lblPriorityTitle);

            Label lblPriority = new Label
            {
                Text = task.TaskPriority.ToString(),
                Location = new Point(160, 106),
                Size = new Size(200, 38),
                BackColor = Color.FromArgb(174, 111, 190),
                ForeColor = Color.WhiteSmoke,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            newPanel.Controls.Add(lblPriority);

            //Deadline Label
            Label lblDeadlineTitle = new Label
            {
                Text = "Deadline:",
                Location = new Point(400, 106),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(174, 111, 190)
            };
            newPanel.Controls.Add(lblDeadlineTitle);

            Label lblDeadline = new Label
            {
                Text = task.Deadline.ToString("MM/dd/yyyy"),
                Location = new Point(555, 106),
                Size = new Size(200, 38),
                BackColor = Color.FromArgb(174, 111, 190),
                ForeColor = Color.WhiteSmoke,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            newPanel.Controls.Add(lblDeadline);

            //Status Label Title
            Label lblStatusTitle = new Label
            {
                Text = "Status:",
                Location = new Point(790, 106),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(174, 111, 190)
            };
            newPanel.Controls.Add(lblStatusTitle);

            newPanel.Controls.Add(lblStatus);

            //Description Title
            Label lblDescTitle = new Label
            {
                Text = "Description:",
                Location = new Point(20, 168),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(174, 111, 190)
            };
            newPanel.Controls.Add(lblDescTitle);

            //Description Panel
            Panel descPanel = new Panel
            {
                Location = new Point(16, 212),
                Size = new Size(1805, 290),
                BackColor = Color.White
            };

            Label lblDesc = new Label
            {
                Text = task.Description,
                Location = new Point(16, 16),
                Size = new Size(865, 130),
                Font = new Font("Segoe UI", 16F, FontStyle.Regular),
                ForeColor = Color.FromArgb(174, 111, 190),
                BackColor = Color.Transparent
            };
            descPanel.Controls.Add(lblDesc);
            newPanel.Controls.Add(descPanel);

            //(Important, Edit, Delete)
            //Important Button Panel
            Panel panelImportant = new Panel
            {
                Location = new Point(1490, 68),
                Size = new Size(100, 100),
                BackColor = Color.FromArgb(0, 0, 0, 0)
            };
            Button btnImportant = new Button
            {
                Location = new Point(10, 10),
                Size = new Size(70, 70),
                BackColor = Color.FromArgb(235, 187, 255),
                BackgroundImageLayout = ImageLayout.Center,
                ForeColor = task.IsImportant ? Color.Gold : Color.White,
                FlatStyle = FlatStyle.Flat,
                Text = "★",
                Font = new Font("Segoe UI", 23F, FontStyle.Regular),
            };
            btnImportant.FlatAppearance.BorderSize = 0;
            btnImportant.Click += (s, e) =>
            {
                task.IsImportant = !task.IsImportant;

                btnImportant.Click += (s, e) =>
                {
                    task.IsImportant = !task.IsImportant;

                    if (this is ImportantTaskScreen && !task.IsImportant)
                    {
                        LoadTasksToUI();
                    }
                    else
                    {
                        btnImportant.ForeColor = task.IsImportant ? Color.Gold : Color.White;
                    }
                };
            };
            panelImportant.Controls.Add(btnImportant);
            newPanel.Controls.Add(panelImportant);

            Panel panelEdit = new Panel
            {
                Location = new Point(1590, 68),
                Size = new Size(100, 100),
                BackColor = Color.FromArgb(0, 0, 0, 0)
            };
            Button btnEdit = new Button
            {
                Location = new Point(10, 10),
                Size = new Size(70, 70),
                BackColor = Color.FromArgb(235, 187, 255),
                BackgroundImageLayout = ImageLayout.Center,
                ForeColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Text = "✎",
                Font = new Font("Segoe UI", 22F, FontStyle.Regular),

            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += (s, e) =>
            {
                using (ReeditTaskScreen editForm = new ReeditTaskScreen(task))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadTasksToUI();
                        UpdateStatistics();
                    }
                }
            };
            panelEdit.Controls.Add(btnEdit);
            newPanel.Controls.Add(panelEdit);

            Panel panelDelete = new Panel
            {
                Location = new Point(1700, 68),
                Size = new Size(100, 100),
                BackColor = Color.FromArgb(0, 0, 0, 0)
            };
            Button btnDelete = new Button
            {
                Location = new Point(10, 15),
                Size = new Size(70, 70),
                BackColor = Color.FromArgb(235, 187, 255),
                BackgroundImageLayout = ImageLayout.Center,
                ForeColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Text = "🗑",
                Font = new Font("Segoe UI", 20F, FontStyle.Regular),

            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += (s, e) =>
            {
                var result = MessageBox.Show("Are you sure you want to delete this task?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    TaskManager.Instance.RemoveTask(task);

                    TasksFlowContainer.Controls.Remove(newPanel);

                    UpdateStatistics();
                    LoadTasksToUI();
                }
            };
            panelDelete.Controls.Add(btnDelete);
            newPanel.Controls.Add(panelDelete);

            return newPanel;
        }
        private void UpdateStatistics()
        {
            var tasks = TaskManager.Instance.GetAllTasks();
            TotalTasksCountLabel.Text = tasks.Count.ToString();
            CompletedTasksCountLabel.Text = tasks.Count(t => t.Status == TaskStatus.Completed).ToString();
            PendingTasksCountLabel.Text = tasks.Count(t => t.Status == TaskStatus.Pending).ToString();
            OverdueTasksCountLabel.Text = tasks.Count(t => t.Status == TaskStatus.Overdue).ToString();
        }

        private void AllTaskScreen_Resize(object sender, EventArgs e)
        {
            if (originalWidth > 0 && originalHeight > 0)
            {
                ScaleControls();
            }
        }
        private void ScaleControls()
        {
            float scaleX = (float)this.ClientSize.Width / originalWidth;
            float scaleY = (float)this.ClientSize.Height / originalHeight;
            float scale = Math.Min(scaleX, scaleY);

            ScaleControl(this, scale, scale);
            PositionStatisticsAtBottom();

            RoundControl(panel4, 25);
            RoundControl(panel5, 25);
            RoundControl(panel6, 25);
            RoundControl(panel7, 25);
            RoundControl(StatisticsPanel, 25);
            RoundControl(AddTaskButton, 20);
            RoundControl(AllTasksButton, 20);
            RoundControl(TodaysTasksButton, 20);
            RoundControl(ImportantTasksButton, 20);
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

                    if (c.Name == "SimpleTaskManager" && c is Label)
                    {
                        Label lbl = (Label)c;
                        lbl.AutoSize = false;
                        if (lbl.Image != null)
                        {
                            Image originalImage = lbl.Image;
                            int newImageWidth = (int)(originalImage.Width * Math.Min(scaleX, scaleY));
                            int newImageHeight = (int)(originalImage.Height * Math.Min(scaleX, scaleY));

                            Bitmap scaledImage = new Bitmap(newImageWidth, newImageHeight);
                            using (Graphics g = Graphics.FromImage(scaledImage))
                            {
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                g.DrawImage(originalImage, 0, 0, newImageWidth, newImageHeight);
                            }
                            lbl.Image = scaledImage;
                            lbl.ImageAlign = ContentAlignment.MiddleLeft;
                            lbl.TextAlign = ContentAlignment.MiddleLeft;
                        }
                    }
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
                                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                g.DrawImage(originalImage, 0, 0, newImageWidth, newImageHeight);
                            }
                            btn.Image = scaledImage;
                        }
                    }
                    if (c is PictureBox)
                    {
                        PictureBox pb = (PictureBox)c;
                        pb.SizeMode = PictureBoxSizeMode.Zoom;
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
        private void PositionStatisticsAtBottom()
        {
            if (NavPanel.Controls.Contains(StatisticsLabel) && NavPanel.Controls.Contains(StatisticsPanel))
            {
                int padding = 40;
                int panelHeight = StatisticsPanel.Height;
                int labelHeight = StatisticsLabel.Height;

                StatisticsPanel.Top = NavPanel.Height - panelHeight - padding;
                StatisticsPanel.Left = padding;
                StatisticsLabel.Top = StatisticsPanel.Top - labelHeight - 10;
                StatisticsLabel.Left = padding;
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
        private void MainPanel_Paint(object sender, PaintEventArgs e) { }
        private void TitlePanel_Paint(object sender, PaintEventArgs e) { }
        private void SimpleTaskManager_Click(object sender, EventArgs e) { }
        private void NavPanel_Paint(object sender, PaintEventArgs e) { }
        private void StatisticsPanel_Paint(object sender, PaintEventArgs e) { }

        private void AddTaskButton_Click(object sender, EventArgs e)
        {
            using (AddTask addTaskForm = new AddTask())
            {
                if (addTaskForm.ShowDialog() == DialogResult.OK)
                {
                    LoadTasksToUI();
                }
            }
        }
        private void PriorityCombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTasksToUI();
        }
        private void DeadlineCombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTasksToUI();
        }
        private void StatusCombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTasksToUI();
        }
        private void TotalTasksCountLabel_Click(object sender, EventArgs e) { }
        private void CompletedTasksCountLabel_Click(object sender, EventArgs e) { }
        private void PendingTasksCountLabel_Click(object sender, EventArgs e) { }
        private void OverdueTasksCountLabel_Click(object sender, EventArgs e) { }
        private void AllTaskScrollBar_Scroll(object sender, ScrollEventArgs e) { }
        private void TaskPanel_Paint(object sender, PaintEventArgs e) { }
        private void SubjectName_CheckedChanged(object sender, EventArgs e) { }
        private void TaskPriotityLabel_Click(object sender, EventArgs e) { }
        private void TaskPriorityLabel2_Click(object sender, EventArgs e) { }
        private void TaskDeadlineLabel_Click(object sender, EventArgs e) { }
        private void TaskDeadlineLabel2_Click(object sender, EventArgs e) { }
        private void TaskStatusLabel_Click(object sender, EventArgs e) { }
        private void TaskStatusLabel2_Click(object sender, EventArgs e) { }
        private void TaskDescriptionLabel_Click(object sender, EventArgs e) { }
        private void TaskDescriptionControl_Click(object sender, EventArgs e) { }
        private void AllTasksButton_Click(object sender, EventArgs e)
        {
            AllTaskScreen allTaskForm = new AllTaskScreen();
            allTaskForm.Show();
            //this.Hide();
        }
        private void TodaysTasksButton_Click(object sender, EventArgs e)
        {
            TodaysTaskScreen todayForm = new TodaysTaskScreen();
            todayForm.Show();
            //this.Hide();
        }
        private void ImportantTasksButton_Click(object sender, EventArgs e)
        {
            LoadTasksToUI();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit();
        }
        private void EditButton_Click(object sender, EventArgs e) { }
        private void DeleteButton_Click(object sender, EventArgs e) { }
        private void DescriptionLabel2_Click(object sender, EventArgs e) { }
        private void TasksFlowContainer_Paint(object sender, PaintEventArgs e) { }
        private void DescriptionPanel_Paint(object sender, PaintEventArgs e) { }
    }
}