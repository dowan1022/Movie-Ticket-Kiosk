namespace 영화예매키오스크
{
    partial class MainForm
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
            label1 = new Label();
            btnStart = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = false;

            label1.Font = new Font("맑은 고딕", 43F, FontStyle.Bold, GraphicsUnit.Point);

            label1.Location = new Point(139, 213);

            label1.ForeColor = Color.FromArgb(248, 249, 252);
            label1.BackColor = Color.Transparent;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Name = "label1";
            label1.Size = new Size(900, 104);

            label1.TabIndex = 0;
            label1.Text = "MOVIE CINEMA";

            // 
            // btnStart
            // 
            btnStart.Cursor = Cursors.Hand;

            btnStart.FlatAppearance.BorderSize = 0;

            btnStart.FlatStyle = FlatStyle.Flat;

            btnStart.Font = new Font("맑은 고딕", 22F, FontStyle.Bold, GraphicsUnit.Point);

            btnStart.ForeColor = Color.FromArgb(248, 249, 252);

            btnStart.Location = new Point(379, 435);

            btnStart.BackColor = Color.FromArgb(193, 38, 57);
            btnStart.TextAlign = ContentAlignment.MiddleCenter;
            btnStart.FlatAppearance.MouseOverBackColor = Color.FromArgb(218, 52, 71);
            btnStart.FlatAppearance.MouseDownBackColor = Color.FromArgb(160, 29, 44);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(420, 86);

            btnStart.TabIndex = 1;
            btnStart.Text = "영화 예매하기  →";

            btnStart.UseVisualStyleBackColor = false;

            btnStart.Click += btnStart_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(1178, 744);

            Controls.Add(btnStart);
            Controls.Add(label1);
            BackColor = Color.FromArgb(18, 19, 25);
            ForeColor = Color.FromArgb(248, 249, 252);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            Text = "MOVIE CINEMA | 영화 예매";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnStart;
    }
}
