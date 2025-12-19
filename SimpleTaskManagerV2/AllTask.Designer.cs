namespace SimpleTaskManagerV2
{
    partial class AllTaskScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AllTaskScreen));
            MainPanel = new Panel();
            TasksFlowContainer = new FlowLayoutPanel();
            TaskPanel = new Panel();
            DescriptionPanel = new Panel();
            DescriptionLabel2 = new Label();
            panel8 = new Panel();
            ImportantButton = new Button();
            panel3 = new Panel();
            EditButton = new Button();
            panel2 = new Panel();
            DeleteButton = new Button();
            TaskDescriptionLabel = new Label();
            TaskStatusLabel2 = new Label();
            TaskStatusLabel = new Label();
            TaskDeadlineLabel2 = new Label();
            TaskDeadlineLabel = new Label();
            TaskPriorityLabel2 = new Label();
            TaskPriotityLabel = new Label();
            SubjectName = new CheckBox();
            NavPanel2 = new Panel();
            AllTaskLabel = new Label();
            StatusCombobox = new ComboBox();
            PriorityLabel = new Label();
            StatusLabel = new Label();
            PriorityCombobox = new ComboBox();
            DeadlineCombobox = new ComboBox();
            DeadlineLabel = new Label();
            NavPanel = new Panel();
            StatisticsLabel = new Label();
            StatisticsPanel = new Panel();
            OverdueTasksCountLabel = new Label();
            PendingTasksCountLabel = new Label();
            CompletedTasksCountLabel = new Label();
            TotalTasksCountLabel = new Label();
            OverdueTasksLabel = new Label();
            CompletedTasksLabel = new Label();
            TotalTasksLabel = new Label();
            PendingTasksLabel = new Label();
            panel7 = new Panel();
            ImportantTasksButton = new Button();
            panel6 = new Panel();
            TodaysTasksButton = new Button();
            panel5 = new Panel();
            AllTasksButton = new Button();
            panel4 = new Panel();
            AddTaskButton = new Button();
            TitlePanel = new Panel();
            SimpleTaskManager = new Label();
            button4 = new Button();
            PriorityChoice = new Button();
            printPreviewDialog1 = new PrintPreviewDialog();
            MainPanel.SuspendLayout();
            TasksFlowContainer.SuspendLayout();
            TaskPanel.SuspendLayout();
            DescriptionPanel.SuspendLayout();
            panel8.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            NavPanel2.SuspendLayout();
            NavPanel.SuspendLayout();
            StatisticsPanel.SuspendLayout();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            TitlePanel.SuspendLayout();
            SuspendLayout();
            // 
            // MainPanel
            // 
            MainPanel.Controls.Add(TasksFlowContainer);
            MainPanel.Controls.Add(NavPanel2);
            MainPanel.Controls.Add(NavPanel);
            MainPanel.Controls.Add(TitlePanel);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(0, 0);
            MainPanel.Name = "MainPanel";
            MainPanel.Size = new Size(1236, 776);
            MainPanel.TabIndex = 1;
            MainPanel.Paint += MainPanel_Paint;
            // 
            // TasksFlowContainer
            // 
            TasksFlowContainer.AutoScroll = true;
            TasksFlowContainer.BackColor = Color.Transparent;
            TasksFlowContainer.Controls.Add(TaskPanel);
            TasksFlowContainer.FlowDirection = FlowDirection.TopDown;
            TasksFlowContainer.Location = new Point(307, 220);
            TasksFlowContainer.Name = "TasksFlowContainer";
            TasksFlowContainer.Size = new Size(926, 553);
            TasksFlowContainer.TabIndex = 13;
            TasksFlowContainer.WrapContents = false;
            TasksFlowContainer.Paint += TasksFlowContainer_Paint;
            // 
            // TaskPanel
            // 
            TaskPanel.BackColor = Color.FromArgb(235, 187, 255);
            TaskPanel.Controls.Add(DescriptionPanel);
            TaskPanel.Controls.Add(panel8);
            TaskPanel.Controls.Add(panel3);
            TaskPanel.Controls.Add(panel2);
            TaskPanel.Controls.Add(TaskDescriptionLabel);
            TaskPanel.Controls.Add(TaskStatusLabel2);
            TaskPanel.Controls.Add(TaskStatusLabel);
            TaskPanel.Controls.Add(TaskDeadlineLabel2);
            TaskPanel.Controls.Add(TaskDeadlineLabel);
            TaskPanel.Controls.Add(TaskPriorityLabel2);
            TaskPanel.Controls.Add(TaskPriotityLabel);
            TaskPanel.Controls.Add(SubjectName);
            TaskPanel.Location = new Point(3, 3);
            TaskPanel.Name = "TaskPanel";
            TaskPanel.Size = new Size(895, 262);
            TaskPanel.TabIndex = 12;
            TaskPanel.Paint += TaskPanel_Paint;
            // 
            // DescriptionPanel
            // 
            DescriptionPanel.BackColor = Color.White;
            DescriptionPanel.Controls.Add(DescriptionLabel2);
            DescriptionPanel.Location = new Point(8, 106);
            DescriptionPanel.Name = "DescriptionPanel";
            DescriptionPanel.Size = new Size(880, 145);
            DescriptionPanel.TabIndex = 20;
            DescriptionPanel.Paint += DescriptionPanel_Paint;
            // 
            // DescriptionLabel2
            // 
            DescriptionLabel2.BackColor = Color.Transparent;
            DescriptionLabel2.Font = new Font("Segoe UI", 8.142858F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DescriptionLabel2.ForeColor = Color.FromArgb(174, 111, 190);
            DescriptionLabel2.Location = new Point(8, 8);
            DescriptionLabel2.MinimumSize = new Size(100, 90);
            DescriptionLabel2.Name = "DescriptionLabel2";
            DescriptionLabel2.Size = new Size(865, 130);
            DescriptionLabel2.TabIndex = 20;
            DescriptionLabel2.Click += DescriptionLabel2_Click;
            // 
            // panel8
            // 
            panel8.BackColor = Color.FromArgb(0, 0, 0, 11);
            panel8.Controls.Add(ImportantButton);
            panel8.ForeColor = Color.Transparent;
            panel8.Location = new Point(745, 34);
            panel8.Name = "panel8";
            panel8.Size = new Size(50, 50);
            panel8.TabIndex = 19;
            // 
            // ImportantButton
            // 
            ImportantButton.BackColor = Color.FromArgb(235, 187, 255);
            ImportantButton.BackgroundImage = (Image)resources.GetObject("ImportantButton.BackgroundImage");
            ImportantButton.BackgroundImageLayout = ImageLayout.Center;
            ImportantButton.ForeColor = Color.Transparent;
            ImportantButton.Location = new Point(-10, -10);
            ImportantButton.Name = "ImportantButton";
            ImportantButton.Size = new Size(70, 70);
            ImportantButton.TabIndex = 0;
            ImportantButton.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(0, 0, 0, 11);
            panel3.Controls.Add(EditButton);
            panel3.ForeColor = Color.Transparent;
            panel3.Location = new Point(784, 34);
            panel3.Name = "panel3";
            panel3.Size = new Size(50, 50);
            panel3.TabIndex = 18;
            // 
            // EditButton
            // 
            EditButton.BackColor = Color.FromArgb(235, 187, 255);
            EditButton.BackgroundImage = (Image)resources.GetObject("EditButton.BackgroundImage");
            EditButton.BackgroundImageLayout = ImageLayout.Center;
            EditButton.ForeColor = Color.Transparent;
            EditButton.Location = new Point(-10, -10);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(70, 70);
            EditButton.TabIndex = 0;
            EditButton.UseVisualStyleBackColor = false;
            EditButton.Click += EditButton_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 0, 0, 11);
            panel2.Controls.Add(DeleteButton);
            panel2.ForeColor = Color.Transparent;
            panel2.Location = new Point(823, 34);
            panel2.Name = "panel2";
            panel2.Size = new Size(50, 50);
            panel2.TabIndex = 17;
            // 
            // DeleteButton
            // 
            DeleteButton.BackColor = Color.FromArgb(235, 187, 255);
            DeleteButton.BackgroundImage = (Image)resources.GetObject("DeleteButton.BackgroundImage");
            DeleteButton.BackgroundImageLayout = ImageLayout.Center;
            DeleteButton.ForeColor = Color.Transparent;
            DeleteButton.Location = new Point(-10, -10);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(70, 70);
            DeleteButton.TabIndex = 0;
            DeleteButton.UseVisualStyleBackColor = false;
            DeleteButton.Click += DeleteButton_Click;
            // 
            // TaskDescriptionLabel
            // 
            TaskDescriptionLabel.AutoSize = true;
            TaskDescriptionLabel.Font = new Font("Segoe UI", 6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TaskDescriptionLabel.ForeColor = Color.FromArgb(174, 111, 190);
            TaskDescriptionLabel.Location = new Point(10, 84);
            TaskDescriptionLabel.Name = "TaskDescriptionLabel";
            TaskDescriptionLabel.Size = new Size(89, 19);
            TaskDescriptionLabel.TabIndex = 16;
            TaskDescriptionLabel.Text = "Description:";
            TaskDescriptionLabel.Click += TaskDescriptionLabel_Click;
            // 
            // TaskStatusLabel2
            // 
            TaskStatusLabel2.AutoSize = true;
            TaskStatusLabel2.BackColor = Color.FromArgb(174, 111, 190);
            TaskStatusLabel2.Font = new Font("Segoe UI", 6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TaskStatusLabel2.ForeColor = Color.WhiteSmoke;
            TaskStatusLabel2.Location = new Point(450, 53);
            TaskStatusLabel2.MinimumSize = new Size(100, 19);
            TaskStatusLabel2.Name = "TaskStatusLabel2";
            TaskStatusLabel2.Size = new Size(100, 19);
            TaskStatusLabel2.TabIndex = 15;
            TaskStatusLabel2.Text = "Pending";
            TaskStatusLabel2.TextAlign = ContentAlignment.MiddleCenter;
            TaskStatusLabel2.Click += TaskStatusLabel2_Click;
            // 
            // TaskStatusLabel
            // 
            TaskStatusLabel.AutoSize = true;
            TaskStatusLabel.Font = new Font("Segoe UI", 6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TaskStatusLabel.ForeColor = Color.FromArgb(174, 111, 190);
            TaskStatusLabel.Location = new Point(391, 53);
            TaskStatusLabel.Name = "TaskStatusLabel";
            TaskStatusLabel.Size = new Size(53, 19);
            TaskStatusLabel.TabIndex = 14;
            TaskStatusLabel.Text = "Status:";
            TaskStatusLabel.Click += TaskStatusLabel_Click;
            // 
            // TaskDeadlineLabel2
            // 
            TaskDeadlineLabel2.AutoSize = true;
            TaskDeadlineLabel2.BackColor = Color.FromArgb(174, 111, 190);
            TaskDeadlineLabel2.Font = new Font("Segoe UI", 6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TaskDeadlineLabel2.ForeColor = Color.WhiteSmoke;
            TaskDeadlineLabel2.Location = new Point(251, 53);
            TaskDeadlineLabel2.MinimumSize = new Size(100, 19);
            TaskDeadlineLabel2.Name = "TaskDeadlineLabel2";
            TaskDeadlineLabel2.Size = new Size(100, 19);
            TaskDeadlineLabel2.TabIndex = 13;
            TaskDeadlineLabel2.Text = "mm/dd/yyyy";
            TaskDeadlineLabel2.TextAlign = ContentAlignment.MiddleCenter;
            TaskDeadlineLabel2.Click += TaskDeadlineLabel2_Click;
            // 
            // TaskDeadlineLabel
            // 
            TaskDeadlineLabel.AutoSize = true;
            TaskDeadlineLabel.Font = new Font("Segoe UI", 6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TaskDeadlineLabel.ForeColor = Color.FromArgb(174, 111, 190);
            TaskDeadlineLabel.Location = new Point(173, 53);
            TaskDeadlineLabel.Name = "TaskDeadlineLabel";
            TaskDeadlineLabel.Size = new Size(72, 19);
            TaskDeadlineLabel.TabIndex = 12;
            TaskDeadlineLabel.Text = "Deadline:";
            TaskDeadlineLabel.Click += TaskDeadlineLabel_Click;
            // 
            // TaskPriorityLabel2
            // 
            TaskPriorityLabel2.AutoSize = true;
            TaskPriorityLabel2.BackColor = Color.FromArgb(174, 111, 190);
            TaskPriorityLabel2.Font = new Font("Segoe UI", 6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TaskPriorityLabel2.ForeColor = Color.White;
            TaskPriorityLabel2.Location = new Point(80, 53);
            TaskPriorityLabel2.MinimumSize = new Size(100, 19);
            TaskPriorityLabel2.Name = "TaskPriorityLabel2";
            TaskPriorityLabel2.Size = new Size(100, 19);
            TaskPriorityLabel2.TabIndex = 11;
            TaskPriorityLabel2.Text = "Low";
            TaskPriorityLabel2.TextAlign = ContentAlignment.MiddleCenter;
            TaskPriorityLabel2.Click += TaskPriorityLabel2_Click;
            // 
            // TaskPriotityLabel
            // 
            TaskPriotityLabel.AutoSize = true;
            TaskPriotityLabel.Font = new Font("Segoe UI", 6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TaskPriotityLabel.ForeColor = Color.FromArgb(174, 111, 190);
            TaskPriotityLabel.Location = new Point(10, 53);
            TaskPriotityLabel.Name = "TaskPriotityLabel";
            TaskPriotityLabel.Size = new Size(64, 19);
            TaskPriotityLabel.TabIndex = 10;
            TaskPriotityLabel.Text = "Priority:";
            TaskPriotityLabel.Click += TaskPriotityLabel_Click;
            // 
            // SubjectName
            // 
            SubjectName.AutoSize = true;
            SubjectName.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SubjectName.ForeColor = Color.FromArgb(174, 111, 190);
            SubjectName.Location = new Point(10, 11);
            SubjectName.Name = "SubjectName";
            SubjectName.Size = new Size(109, 34);
            SubjectName.TabIndex = 0;
            SubjectName.Text = "Subject";
            SubjectName.UseVisualStyleBackColor = true;
            SubjectName.CheckedChanged += SubjectName_CheckedChanged;
            // 
            // NavPanel2
            // 
            NavPanel2.BackColor = Color.Transparent;
            NavPanel2.Controls.Add(AllTaskLabel);
            NavPanel2.Controls.Add(StatusCombobox);
            NavPanel2.Controls.Add(PriorityLabel);
            NavPanel2.Controls.Add(StatusLabel);
            NavPanel2.Controls.Add(PriorityCombobox);
            NavPanel2.Controls.Add(DeadlineCombobox);
            NavPanel2.Controls.Add(DeadlineLabel);
            NavPanel2.ForeColor = SystemColors.ActiveBorder;
            NavPanel2.Location = new Point(301, 100);
            NavPanel2.Name = "NavPanel2";
            NavPanel2.Size = new Size(912, 110);
            NavPanel2.TabIndex = 10;
            // 
            // AllTaskLabel
            // 
            AllTaskLabel.AutoSize = true;
            AllTaskLabel.Font = new Font("Segoe UI Semibold", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AllTaskLabel.ForeColor = Color.FromArgb(174, 111, 190);
            AllTaskLabel.Location = new Point(15, 16);
            AllTaskLabel.Name = "AllTaskLabel";
            AllTaskLabel.Size = new Size(108, 37);
            AllTaskLabel.TabIndex = 3;
            AllTaskLabel.Text = "All Task";
            // 
            // StatusCombobox
            // 
            StatusCombobox.Font = new Font("Segoe UI", 8.142858F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StatusCombobox.ForeColor = Color.FromArgb(174, 111, 190);
            StatusCombobox.FormattingEnabled = true;
            StatusCombobox.Location = new Point(613, 61);
            StatusCombobox.Name = "StatusCombobox";
            StatusCombobox.Size = new Size(170, 33);
            StatusCombobox.TabIndex = 9;
            StatusCombobox.SelectedIndexChanged += StatusCombobox_SelectedIndexChanged;
            // 
            // PriorityLabel
            // 
            PriorityLabel.AutoSize = true;
            PriorityLabel.Font = new Font("Segoe UI", 6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PriorityLabel.ForeColor = Color.FromArgb(174, 111, 190);
            PriorityLabel.Location = new Point(15, 68);
            PriorityLabel.Name = "PriorityLabel";
            PriorityLabel.Size = new Size(64, 19);
            PriorityLabel.TabIndex = 4;
            PriorityLabel.Text = "Priority:";
            // 
            // StatusLabel
            // 
            StatusLabel.AutoSize = true;
            StatusLabel.Font = new Font("Segoe UI", 6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            StatusLabel.ForeColor = Color.FromArgb(174, 111, 190);
            StatusLabel.Location = new Point(541, 68);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Size = new Size(53, 19);
            StatusLabel.TabIndex = 8;
            StatusLabel.Text = "Status:";
            // 
            // PriorityCombobox
            // 
            PriorityCombobox.Font = new Font("Segoe UI", 8.142858F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PriorityCombobox.ForeColor = Color.FromArgb(174, 111, 190);
            PriorityCombobox.FormattingEnabled = true;
            PriorityCombobox.Location = new Point(85, 61);
            PriorityCombobox.Name = "PriorityCombobox";
            PriorityCombobox.Size = new Size(170, 33);
            PriorityCombobox.TabIndex = 5;
            PriorityCombobox.SelectedIndexChanged += PriorityCombobox_SelectedIndexChanged;
            // 
            // DeadlineCombobox
            // 
            DeadlineCombobox.Font = new Font("Segoe UI", 8.142858F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DeadlineCombobox.ForeColor = Color.FromArgb(174, 111, 190);
            DeadlineCombobox.FormattingEnabled = true;
            DeadlineCombobox.Location = new Point(356, 61);
            DeadlineCombobox.Name = "DeadlineCombobox";
            DeadlineCombobox.Size = new Size(170, 33);
            DeadlineCombobox.TabIndex = 7;
            DeadlineCombobox.SelectedIndexChanged += DeadlineCombobox_SelectedIndexChanged;
            // 
            // DeadlineLabel
            // 
            DeadlineLabel.AutoSize = true;
            DeadlineLabel.Font = new Font("Segoe UI", 6F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeadlineLabel.ForeColor = Color.FromArgb(174, 111, 190);
            DeadlineLabel.Location = new Point(267, 68);
            DeadlineLabel.Name = "DeadlineLabel";
            DeadlineLabel.Size = new Size(72, 19);
            DeadlineLabel.TabIndex = 6;
            DeadlineLabel.Text = "Deadline:";
            // 
            // NavPanel
            // 
            NavPanel.BackColor = Color.FromArgb(235, 187, 255);
            NavPanel.Controls.Add(StatisticsLabel);
            NavPanel.Controls.Add(StatisticsPanel);
            NavPanel.Controls.Add(panel7);
            NavPanel.Controls.Add(panel6);
            NavPanel.Controls.Add(panel5);
            NavPanel.Controls.Add(panel4);
            NavPanel.Dock = DockStyle.Left;
            NavPanel.Location = new Point(0, 100);
            NavPanel.Name = "NavPanel";
            NavPanel.Size = new Size(300, 676);
            NavPanel.TabIndex = 2;
            NavPanel.Paint += NavPanel_Paint;
            // 
            // StatisticsLabel
            // 
            StatisticsLabel.AutoSize = true;
            StatisticsLabel.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            StatisticsLabel.ForeColor = Color.White;
            StatisticsLabel.Location = new Point(20, 449);
            StatisticsLabel.Name = "StatisticsLabel";
            StatisticsLabel.Size = new Size(139, 37);
            StatisticsLabel.TabIndex = 10;
            StatisticsLabel.Text = "Statistics:";
            // 
            // StatisticsPanel
            // 
            StatisticsPanel.BackColor = Color.White;
            StatisticsPanel.Controls.Add(OverdueTasksCountLabel);
            StatisticsPanel.Controls.Add(PendingTasksCountLabel);
            StatisticsPanel.Controls.Add(CompletedTasksCountLabel);
            StatisticsPanel.Controls.Add(TotalTasksCountLabel);
            StatisticsPanel.Controls.Add(OverdueTasksLabel);
            StatisticsPanel.Controls.Add(CompletedTasksLabel);
            StatisticsPanel.Controls.Add(TotalTasksLabel);
            StatisticsPanel.Controls.Add(PendingTasksLabel);
            StatisticsPanel.Location = new Point(20, 489);
            StatisticsPanel.Name = "StatisticsPanel";
            StatisticsPanel.Size = new Size(260, 160);
            StatisticsPanel.TabIndex = 6;
            StatisticsPanel.Paint += StatisticsPanel_Paint;
            // 
            // OverdueTasksCountLabel
            // 
            OverdueTasksCountLabel.AutoSize = true;
            OverdueTasksCountLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            OverdueTasksCountLabel.ForeColor = Color.FromArgb(174, 111, 190);
            OverdueTasksCountLabel.Location = new Point(220, 109);
            OverdueTasksCountLabel.Name = "OverdueTasksCountLabel";
            OverdueTasksCountLabel.Size = new Size(25, 30);
            OverdueTasksCountLabel.TabIndex = 17;
            OverdueTasksCountLabel.Text = "0";
            OverdueTasksCountLabel.Click += OverdueTasksCountLabel_Click;
            // 
            // PendingTasksCountLabel
            // 
            PendingTasksCountLabel.AutoSize = true;
            PendingTasksCountLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PendingTasksCountLabel.ForeColor = Color.FromArgb(174, 111, 190);
            PendingTasksCountLabel.Location = new Point(220, 79);
            PendingTasksCountLabel.Name = "PendingTasksCountLabel";
            PendingTasksCountLabel.Size = new Size(25, 30);
            PendingTasksCountLabel.TabIndex = 16;
            PendingTasksCountLabel.Text = "0";
            PendingTasksCountLabel.Click += PendingTasksCountLabel_Click;
            // 
            // CompletedTasksCountLabel
            // 
            CompletedTasksCountLabel.AutoSize = true;
            CompletedTasksCountLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CompletedTasksCountLabel.ForeColor = Color.FromArgb(174, 111, 190);
            CompletedTasksCountLabel.Location = new Point(220, 49);
            CompletedTasksCountLabel.Name = "CompletedTasksCountLabel";
            CompletedTasksCountLabel.Size = new Size(25, 30);
            CompletedTasksCountLabel.TabIndex = 15;
            CompletedTasksCountLabel.Text = "0";
            CompletedTasksCountLabel.Click += CompletedTasksCountLabel_Click;
            // 
            // TotalTasksCountLabel
            // 
            TotalTasksCountLabel.AutoSize = true;
            TotalTasksCountLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TotalTasksCountLabel.ForeColor = Color.FromArgb(174, 111, 190);
            TotalTasksCountLabel.Location = new Point(220, 19);
            TotalTasksCountLabel.Name = "TotalTasksCountLabel";
            TotalTasksCountLabel.Size = new Size(25, 30);
            TotalTasksCountLabel.TabIndex = 14;
            TotalTasksCountLabel.Text = "0";
            TotalTasksCountLabel.Click += TotalTasksCountLabel_Click;
            // 
            // OverdueTasksLabel
            // 
            OverdueTasksLabel.AutoSize = true;
            OverdueTasksLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            OverdueTasksLabel.ForeColor = Color.FromArgb(174, 111, 190);
            OverdueTasksLabel.Location = new Point(18, 109);
            OverdueTasksLabel.Name = "OverdueTasksLabel";
            OverdueTasksLabel.Size = new Size(156, 30);
            OverdueTasksLabel.TabIndex = 13;
            OverdueTasksLabel.Text = "Overdue Tasks:";
            // 
            // CompletedTasksLabel
            // 
            CompletedTasksLabel.AutoSize = true;
            CompletedTasksLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CompletedTasksLabel.ForeColor = Color.FromArgb(174, 111, 190);
            CompletedTasksLabel.Location = new Point(18, 49);
            CompletedTasksLabel.Name = "CompletedTasksLabel";
            CompletedTasksLabel.Size = new Size(180, 30);
            CompletedTasksLabel.TabIndex = 11;
            CompletedTasksLabel.Text = "Completed Tasks:";
            // 
            // TotalTasksLabel
            // 
            TotalTasksLabel.AutoSize = true;
            TotalTasksLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TotalTasksLabel.ForeColor = Color.FromArgb(174, 111, 190);
            TotalTasksLabel.Location = new Point(18, 19);
            TotalTasksLabel.Name = "TotalTasksLabel";
            TotalTasksLabel.Size = new Size(121, 30);
            TotalTasksLabel.TabIndex = 10;
            TotalTasksLabel.Text = "Total Tasks:";
            // 
            // PendingTasksLabel
            // 
            PendingTasksLabel.AutoSize = true;
            PendingTasksLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PendingTasksLabel.ForeColor = Color.FromArgb(174, 111, 190);
            PendingTasksLabel.Location = new Point(18, 79);
            PendingTasksLabel.Name = "PendingTasksLabel";
            PendingTasksLabel.Size = new Size(151, 30);
            PendingTasksLabel.TabIndex = 12;
            PendingTasksLabel.Text = "Pending Tasks:";
            // 
            // panel7
            // 
            panel7.Controls.Add(ImportantTasksButton);
            panel7.Location = new Point(20, 250);
            panel7.Name = "panel7";
            panel7.Size = new Size(260, 45);
            panel7.TabIndex = 5;
            // 
            // ImportantTasksButton
            // 
            ImportantTasksButton.BackColor = Color.FromArgb(174, 111, 190);
            ImportantTasksButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ImportantTasksButton.ForeColor = Color.White;
            ImportantTasksButton.Location = new Point(-10, -28);
            ImportantTasksButton.Name = "ImportantTasksButton";
            ImportantTasksButton.Size = new Size(280, 100);
            ImportantTasksButton.TabIndex = 1;
            ImportantTasksButton.Text = "Important Tasks";
            ImportantTasksButton.UseVisualStyleBackColor = false;
            ImportantTasksButton.Click += ImportantTasksButton_Click;
            // 
            // panel6
            // 
            panel6.Controls.Add(TodaysTasksButton);
            panel6.Location = new Point(20, 185);
            panel6.Name = "panel6";
            panel6.Size = new Size(260, 45);
            panel6.TabIndex = 4;
            // 
            // TodaysTasksButton
            // 
            TodaysTasksButton.BackColor = Color.FromArgb(174, 111, 190);
            TodaysTasksButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TodaysTasksButton.ForeColor = Color.White;
            TodaysTasksButton.Location = new Point(-10, -28);
            TodaysTasksButton.Name = "TodaysTasksButton";
            TodaysTasksButton.Size = new Size(280, 100);
            TodaysTasksButton.TabIndex = 1;
            TodaysTasksButton.Text = "Todays Tasks";
            TodaysTasksButton.UseVisualStyleBackColor = false;
            TodaysTasksButton.Click += TodaysTasksButton_Click;
            // 
            // panel5
            // 
            panel5.Controls.Add(AllTasksButton);
            panel5.Location = new Point(20, 120);
            panel5.Name = "panel5";
            panel5.Size = new Size(260, 45);
            panel5.TabIndex = 3;
            // 
            // AllTasksButton
            // 
            AllTasksButton.BackColor = Color.White;
            AllTasksButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AllTasksButton.ForeColor = Color.FromArgb(174, 111, 190);
            AllTasksButton.Location = new Point(-10, -28);
            AllTasksButton.Name = "AllTasksButton";
            AllTasksButton.Size = new Size(280, 100);
            AllTasksButton.TabIndex = 1;
            AllTasksButton.Text = "All Tasks";
            AllTasksButton.UseVisualStyleBackColor = false;
            AllTasksButton.Click += AllTasksButton_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(AddTaskButton);
            panel4.Location = new Point(20, 20);
            panel4.Name = "panel4";
            panel4.Size = new Size(260, 80);
            panel4.TabIndex = 1;
            // 
            // AddTaskButton
            // 
            AddTaskButton.BackColor = Color.FromArgb(174, 111, 190);
            AddTaskButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddTaskButton.ForeColor = Color.White;
            AddTaskButton.Image = (Image)resources.GetObject("AddTaskButton.Image");
            AddTaskButton.ImageAlign = ContentAlignment.MiddleLeft;
            AddTaskButton.Location = new Point(-10, -10);
            AddTaskButton.Name = "AddTaskButton";
            AddTaskButton.Padding = new Padding(50, 0, 0, 0);
            AddTaskButton.Size = new Size(280, 100);
            AddTaskButton.TabIndex = 1;
            AddTaskButton.Text = "Add Task";
            AddTaskButton.UseVisualStyleBackColor = false;
            AddTaskButton.Click += AddTaskButton_Click;
            // 
            // TitlePanel
            // 
            TitlePanel.BackColor = Color.FromArgb(174, 111, 190);
            TitlePanel.Controls.Add(SimpleTaskManager);
            TitlePanel.Dock = DockStyle.Top;
            TitlePanel.Location = new Point(0, 0);
            TitlePanel.Name = "TitlePanel";
            TitlePanel.Size = new Size(1236, 100);
            TitlePanel.TabIndex = 1;
            TitlePanel.Paint += TitlePanel_Paint;
            // 
            // SimpleTaskManager
            // 
            SimpleTaskManager.AutoSize = true;
            SimpleTaskManager.BackColor = Color.Transparent;
            SimpleTaskManager.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SimpleTaskManager.ForeColor = Color.White;
            SimpleTaskManager.Image = (Image)resources.GetObject("SimpleTaskManager.Image");
            SimpleTaskManager.ImageAlign = ContentAlignment.MiddleLeft;
            SimpleTaskManager.Location = new Point(20, 32);
            SimpleTaskManager.Name = "SimpleTaskManager";
            SimpleTaskManager.Padding = new Padding(10, 0, 10, 0);
            SimpleTaskManager.Size = new Size(365, 38);
            SimpleTaskManager.TabIndex = 0;
            SimpleTaskManager.Text = "      Simple Task Manager";
            SimpleTaskManager.Click += SimpleTaskManager_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(174, 111, 190);
            button4.Font = new Font("Segoe UI", 8.142858F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.ImageAlign = ContentAlignment.MiddleRight;
            button4.Location = new Point(-10, -10);
            button4.Name = "button4";
            button4.Size = new Size(170, 55);
            button4.TabIndex = 1;
            button4.Text = "Select";
            button4.UseVisualStyleBackColor = false;
            // 
            // PriorityChoice
            // 
            PriorityChoice.BackColor = Color.FromArgb(235, 187, 255);
            PriorityChoice.Font = new Font("Segoe UI", 8.142858F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PriorityChoice.ForeColor = Color.FromArgb(174, 111, 190);
            PriorityChoice.Image = (Image)resources.GetObject("PriorityChoice.Image");
            PriorityChoice.ImageAlign = ContentAlignment.MiddleRight;
            PriorityChoice.Location = new Point(-10, -10);
            PriorityChoice.Margin = new Padding(0);
            PriorityChoice.Name = "PriorityChoice";
            PriorityChoice.Padding = new Padding(0, 0, 10, 0);
            PriorityChoice.Size = new Size(170, 55);
            PriorityChoice.TabIndex = 1;
            PriorityChoice.Text = "Select";
            PriorityChoice.UseVisualStyleBackColor = false;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // AllTaskScreen
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1236, 776);
            Controls.Add(MainPanel);
            MinimumSize = new Size(1260, 840);
            Name = "AllTaskScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "All Task Screen";
            Load += AllTaskScreen_Load;
            MainPanel.ResumeLayout(false);
            TasksFlowContainer.ResumeLayout(false);
            TaskPanel.ResumeLayout(false);
            TaskPanel.PerformLayout();
            DescriptionPanel.ResumeLayout(false);
            panel8.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            NavPanel2.ResumeLayout(false);
            NavPanel2.PerformLayout();
            NavPanel.ResumeLayout(false);
            NavPanel.PerformLayout();
            StatisticsPanel.ResumeLayout(false);
            StatisticsPanel.PerformLayout();
            panel7.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel4.ResumeLayout(false);
            TitlePanel.ResumeLayout(false);
            TitlePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel MainPanel;
        private Panel TitlePanel;
        private Panel NavPanel;
        private Panel panel4;
        private Button AddTaskButton;
        private Panel panel5;
        private Button AllTasksButton;
        private Panel panel6;
        private Button TodaysTasksButton;
        private Panel panel7;
        private Button ImportantTasksButton;
        private Label SimpleTaskManager;
        private Label AllTaskLabel;
        private Label PriorityLabel;
        private Button PriorityChoice;
        private Button button4;
        private ComboBox StatusCombobox;
        private Label StatusLabel;
        private ComboBox DeadlineCombobox;
        private Label DeadlineLabel;
        private ComboBox PriorityCombobox;
        private Panel StatisticsPanel;
        private Label TotalTasksLabel;
        private Label PendingTasksLabel;
        private Label CompletedTasksLabel;
        private Label OverdueTasksLabel;
        private Label TotalTasksCountLabel;
        private Label PendingTasksCountLabel;
        private Label CompletedTasksCountLabel;
        private Label OverdueTasksCountLabel;
        private Label StatisticsLabel;
        private VScrollBar vScrollBar1;
        private Panel NavPanel2;
        private PrintPreviewControl printPreviewControl1;
        private PrintPreviewDialog printPreviewDialog1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel TaskPanel;
        private Panel DescriptionPanel;
        private Label DescriptionLabel2;
        private Panel panel8;
        private Button ImportantButton;
        private Panel panel3;
        private Button EditButton;
        private Panel panel2;
        private Button DeleteButton;
        private Label TaskDescriptionLabel;
        private Label TaskStatusLabel2;
        private Label TaskStatusLabel;
        private Label TaskDeadlineLabel2;
        private Label TaskDeadlineLabel;
        private Label TaskPriorityLabel2;
        private Label TaskPriotityLabel;
        private CheckBox SubjectName;
        private FlowLayoutPanel TasksFlowContainer;
    }
}