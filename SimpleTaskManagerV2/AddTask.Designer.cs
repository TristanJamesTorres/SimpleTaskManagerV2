namespace SimpleTaskManagerV2
{
    partial class AddTask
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

            panel1 = new Panel();
            panel2 = new Panel();
            CancelButton = new Button();
            AddTaskButton = new Button();
            DescriptionTextbox = new TextBox();
            EnterDescriptionLabel = new Label();
            DeadlinePicker = new DateTimePicker();
            EnterDeadlineLabel = new Label();
            SubjectTextbox = new TextBox();
            EnterSubjectLabel = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(235, 187, 255);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1236, 776);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(174, 111, 190);
            panel2.Controls.Add(CancelButton);
            panel2.Controls.Add(AddTaskButton);
            panel2.Controls.Add(DescriptionTextbox);
            panel2.Controls.Add(EnterDescriptionLabel);
            panel2.Controls.Add(DeadlinePicker);
            panel2.Controls.Add(EnterDeadlineLabel);
            panel2.Controls.Add(SubjectTextbox);
            panel2.Controls.Add(EnterSubjectLabel);
            panel2.Location = new Point(25, 25);
            panel2.Name = "panel2";
            panel2.Size = new Size(1180, 725);
            panel2.TabIndex = 0;
            // 
            // CancelButton
            // 
            CancelButton.BackColor = Color.White;
            CancelButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CancelButton.ForeColor = Color.FromArgb(174, 111, 190);
            CancelButton.Location = new Point(605, 618);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(250, 90);
            CancelButton.TabIndex = 12;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = false;
            CancelButton.Click += CancelButton_Click;
            // 
            // AddTaskButton
            // 
            AddTaskButton.BackColor = Color.White;
            AddTaskButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddTaskButton.ForeColor = Color.FromArgb(174, 111, 190);
            AddTaskButton.Location = new Point(326, 618);
            AddTaskButton.Name = "AddTaskButton";
            AddTaskButton.Size = new Size(250, 90);
            AddTaskButton.TabIndex = 2;
            AddTaskButton.Text = "Add Task";
            AddTaskButton.UseVisualStyleBackColor = false;
            AddTaskButton.Click += AddTaskButton_Click;
            // 
            // DescriptionTextbox
            // 
            DescriptionTextbox.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DescriptionTextbox.Location = new Point(26, 180);
            DescriptionTextbox.Multiline = true;
            DescriptionTextbox.Name = "DescriptionTextbox";
            DescriptionTextbox.Size = new Size(1129, 421);
            DescriptionTextbox.TabIndex = 11;
            DescriptionTextbox.TextChanged += DescriptionTextbox_TextChanged;
            // 
            // EnterDescriptionLabel
            // 
            EnterDescriptionLabel.AutoSize = true;
            EnterDescriptionLabel.Font = new Font("Segoe UI Semibold", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EnterDescriptionLabel.ForeColor = Color.White;
            EnterDescriptionLabel.Location = new Point(26, 140);
            EnterDescriptionLabel.Name = "EnterDescriptionLabel";
            EnterDescriptionLabel.Size = new Size(235, 37);
            EnterDescriptionLabel.TabIndex = 10;
            EnterDescriptionLabel.Text = "Enter Description:";
            EnterDescriptionLabel.Click += EnterDescriptionLabel_Click;
            // 
            // DeadlinePicker
            // 
            DeadlinePicker.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DeadlinePicker.Format = DateTimePickerFormat.Short;
            DeadlinePicker.Location = new Point(605, 68);
            DeadlinePicker.Name = "DeadlinePicker";
            DeadlinePicker.Size = new Size(550, 42);
            DeadlinePicker.TabIndex = 9;
            DeadlinePicker.ValueChanged += DeadlinePicker_ValueChanged;
            // 
            // EnterDeadlineLabel
            // 
            EnterDeadlineLabel.AutoSize = true;
            EnterDeadlineLabel.Font = new Font("Segoe UI Semibold", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EnterDeadlineLabel.ForeColor = Color.White;
            EnterDeadlineLabel.Location = new Point(605, 28);
            EnterDeadlineLabel.Name = "EnterDeadlineLabel";
            EnterDeadlineLabel.Size = new Size(202, 37);
            EnterDeadlineLabel.TabIndex = 7;
            EnterDeadlineLabel.Text = "Enter Deadline:";
            EnterDeadlineLabel.Click += EnterDeadlineLabel_Click;
            // 
            // SubjectTextbox
            // 
            SubjectTextbox.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubjectTextbox.Location = new Point(26, 68);
            SubjectTextbox.Name = "SubjectTextbox";
            SubjectTextbox.Size = new Size(550, 42);
            SubjectTextbox.TabIndex = 6;
            SubjectTextbox.TextChanged += SubjectTextbox_TextChanged;
            // 
            // EnterSubjectLabel
            // 
            EnterSubjectLabel.AutoSize = true;
            EnterSubjectLabel.Font = new Font("Segoe UI Semibold", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EnterSubjectLabel.ForeColor = Color.White;
            EnterSubjectLabel.Location = new Point(26, 28);
            EnterSubjectLabel.Name = "EnterSubjectLabel";
            EnterSubjectLabel.Size = new Size(186, 37);
            EnterSubjectLabel.TabIndex = 4;
            EnterSubjectLabel.Text = "Enter Subject:";
            EnterSubjectLabel.Click += EnterSubjectLabel_Click;
            // 
            // AddTask
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1236, 776);
            Controls.Add(panel1);
            Name = "AddTask";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Task";
            Load += AddTask_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label EnterSubjectLabel;
        private Label EnterDeadlineLabel;
        private TextBox SubjectTextbox;
        private TextBox DescriptionTextbox;
        private Label EnterDescriptionLabel;
        private DateTimePicker DeadlinePicker;
        private Button CancelButton;
        private Button AddTaskButton;
    }
}