namespace SimpleTaskManagerV2
{
    partial class ReeditTaskScreen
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
            ReeditTaskButton = new Button();
            DescriptionTextbox = new TextBox();
            ReeditDescriptionLabel = new Label();
            DeadlinePicker = new DateTimePicker();
            ReeditDeadlineLabel = new Label();
            SubjectTextbox = new TextBox();
            ReeditSubjectLabel = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(235, 187, 255);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1236, 776);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(174, 111, 190);
            panel2.Controls.Add(CancelButton);
            panel2.Controls.Add(ReeditTaskButton);
            panel2.Controls.Add(DescriptionTextbox);
            panel2.Controls.Add(ReeditDescriptionLabel);
            panel2.Controls.Add(DeadlinePicker);
            panel2.Controls.Add(ReeditDeadlineLabel);
            panel2.Controls.Add(SubjectTextbox);
            panel2.Controls.Add(ReeditSubjectLabel);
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
            // 
            // ReeditTaskButton
            // 
            ReeditTaskButton.BackColor = Color.White;
            ReeditTaskButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ReeditTaskButton.ForeColor = Color.FromArgb(174, 111, 190);
            ReeditTaskButton.Location = new Point(326, 618);
            ReeditTaskButton.Name = "ReeditTaskButton";
            ReeditTaskButton.Size = new Size(250, 90);
            ReeditTaskButton.TabIndex = 2;
            ReeditTaskButton.Text = "Re-edit";
            ReeditTaskButton.UseVisualStyleBackColor = false;
            ReeditTaskButton.Click += ReeditTaskButton_Click;
            // 
            // DescriptionTextbox
            // 
            DescriptionTextbox.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DescriptionTextbox.Location = new Point(26, 180);
            DescriptionTextbox.Multiline = true;
            DescriptionTextbox.Name = "DescriptionTextbox";
            DescriptionTextbox.Size = new Size(1129, 421);
            DescriptionTextbox.TabIndex = 11;
            // 
            // ReeditDescriptionLabel
            // 
            ReeditDescriptionLabel.AutoSize = true;
            ReeditDescriptionLabel.Font = new Font("Segoe UI Semibold", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ReeditDescriptionLabel.ForeColor = Color.White;
            ReeditDescriptionLabel.Location = new Point(26, 140);
            ReeditDescriptionLabel.Name = "ReeditDescriptionLabel";
            ReeditDescriptionLabel.Size = new Size(259, 37);
            ReeditDescriptionLabel.TabIndex = 10;
            ReeditDescriptionLabel.Text = "Re-edit Description:";
            // 
            // DeadlinePicker
            // 
            DeadlinePicker.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DeadlinePicker.Format = DateTimePickerFormat.Short;
            DeadlinePicker.Location = new Point(605, 66);
            DeadlinePicker.Name = "DeadlinePicker";
            DeadlinePicker.Size = new Size(550, 42);
            DeadlinePicker.TabIndex = 9;
            // 
            // ReeditDeadlineLabel
            // 
            ReeditDeadlineLabel.AutoSize = true;
            ReeditDeadlineLabel.Font = new Font("Segoe UI Semibold", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ReeditDeadlineLabel.ForeColor = Color.White;
            ReeditDeadlineLabel.Location = new Point(605, 28);
            ReeditDeadlineLabel.Name = "ReeditDeadlineLabel";
            ReeditDeadlineLabel.Size = new Size(226, 37);
            ReeditDeadlineLabel.TabIndex = 7;
            ReeditDeadlineLabel.Text = "Re-edit Deadline:";
            // 
            // SubjectTextbox
            // 
            SubjectTextbox.Font = new Font("Segoe UI", 11.1428576F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubjectTextbox.Location = new Point(26, 68);
            SubjectTextbox.Name = "SubjectTextbox";
            SubjectTextbox.Size = new Size(550, 42);
            SubjectTextbox.TabIndex = 6;
            // 
            // ReeditSubjectLabel
            // 
            ReeditSubjectLabel.AutoSize = true;
            ReeditSubjectLabel.Font = new Font("Segoe UI Semibold", 11.1428576F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ReeditSubjectLabel.ForeColor = Color.White;
            ReeditSubjectLabel.Location = new Point(26, 28);
            ReeditSubjectLabel.Name = "ReeditSubjectLabel";
            ReeditSubjectLabel.Size = new Size(210, 37);
            ReeditSubjectLabel.TabIndex = 4;
            ReeditSubjectLabel.Text = "Re-edit Subject:";
            // 
            // ReeditTaskScreen
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1236, 776);
            Controls.Add(panel1);
            Name = "ReeditTaskScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Re-edit Task";
            Load += ReeditTask_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Button CancelButton;
        private Button ReeditTaskButton;
        private TextBox DescriptionTextbox;
        private Label ReeditDescriptionLabel;
        private DateTimePicker DeadlinePicker;
        private Label ReeditDeadlineLabel;
        private TextBox SubjectTextbox;
        private Label ReeditSubjectLabel;
    }
}