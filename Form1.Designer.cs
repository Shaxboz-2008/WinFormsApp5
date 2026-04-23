namespace WinFormsApp5
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBoxCockroach = new PictureBox();
            labelScore = new Label();
            timerMove = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBoxCockroach).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxCockroach
            // 
            pictureBoxCockroach.Image = (Image)resources.GetObject("pictureBoxCockroach.Image");
            pictureBoxCockroach.Location = new Point(260, 170);
            pictureBoxCockroach.Name = "pictureBoxCockroach";
            pictureBoxCockroach.Size = new Size(80, 80);
            pictureBoxCockroach.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxCockroach.TabIndex = 0;
            pictureBoxCockroach.TabStop = false;
            pictureBoxCockroach.Click += pictureBoxCockroach_Click;
            pictureBoxCockroach.DoubleClick += pictureBoxCockroach_Click;
            // 
            // labelScore
            // 
            labelScore.AutoSize = true;
            labelScore.BackColor = Color.Transparent;
            labelScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelScore.Location = new Point(10, 10);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(117, 21);
            labelScore.TabIndex = 1;
            labelScore.Text = "Попаданий: 0";
            // 
            // timerMove
            // 
            timerMove.Interval = 1000;
            timerMove.Tick += timerMove_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ScrollBar;
            ClientSize = new Size(784, 561);
            Controls.Add(labelScore);
            Controls.Add(pictureBoxCockroach);
            MinimumSize = new Size(600, 400);
            Name = "Form1";
            Text = "Таракан кликер";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxCockroach).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxCockroach;
        private Label labelScore;
        private System.Windows.Forms.Timer timerMove;
    }
}
