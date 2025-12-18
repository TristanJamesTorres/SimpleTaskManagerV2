namespace SimpleTaskManagerV2
{
    partial class EnterScreen
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel2 = new Panel();
            EnterButton = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1236, 776);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(EnterButton);
            panel2.Location = new Point(518, 348);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 80);
            panel2.TabIndex = 0;
            // 
            // EnterButton
            // 
            EnterButton.BackColor = Color.FromArgb(174, 111, 190);
            EnterButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            EnterButton.ForeColor = Color.White;
            EnterButton.Location = new Point(-10, -10);
            EnterButton.Name = "EnterButton";
            EnterButton.Size = new Size(230, 100);
            EnterButton.TabIndex = 1;
            EnterButton.Text = "Enter";
            EnterButton.UseVisualStyleBackColor = false;
            EnterButton.Click += EnterButton_Click;
            // 
            // EnterScreen
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1236, 776);
            Controls.Add(panel1);
            MinimumSize = new Size(1260, 840);
            Name = "EnterScreen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Enter Screen";
            Load += EnterPage_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }



        #endregion

        private Panel panel1;
        private Panel panel2;
        private Button EnterButton;
    }
}
