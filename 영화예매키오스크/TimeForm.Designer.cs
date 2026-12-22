namespace 영화예매키오스크
{
    partial class TimeForm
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
            cmbDate = new ComboBox();
            cmbTime = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            lblMovie = new Label();
            btnNext = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // cmbDate
            // 
            cmbDate.Font = new Font("맑은 고딕", 16F, FontStyle.Bold, GraphicsUnit.Point);

            cmbDate.FormattingEnabled = true;
            cmbDate.Location = new Point(174, 338);

            cmbDate.BackColor = Color.FromArgb(248, 249, 252);
            cmbDate.ForeColor = Color.FromArgb(33, 37, 48);
            cmbDate.FlatStyle = FlatStyle.Flat;
            cmbDate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDate.Name = "cmbDate";
            cmbDate.Size = new Size(360, 42);

            cmbDate.TabIndex = 0;
            // 
            // cmbTime
            // 
            cmbTime.Font = new Font("맑은 고딕", 16F, FontStyle.Bold, GraphicsUnit.Point);

            cmbTime.FormattingEnabled = true;
            cmbTime.Items.AddRange(new object[] { "09:40", "10:50", "12:20", "13:30", "14:50", "16:10", "17:30", "18:50", "20:10", "21:30", "22:50" });
            cmbTime.Location = new Point(644, 338);

            cmbTime.BackColor = Color.FromArgb(248, 249, 252);
            cmbTime.ForeColor = Color.FromArgb(33, 37, 48);
            cmbTime.FlatStyle = FlatStyle.Flat;
            cmbTime.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTime.Name = "cmbTime";
            cmbTime.Size = new Size(360, 42);

            cmbTime.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = false;

            label1.Font = new Font("맑은 고딕", 15F, FontStyle.Bold, GraphicsUnit.Point);

            label1.Location = new Point(174, 282);

            label1.ForeColor = Color.FromArgb(173, 181, 199);
            label1.BackColor = Color.Transparent;
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Name = "label1";
            label1.Size = new Size(360, 40);

            label1.TabIndex = 1;
            label1.Text = "날짜";
            // 
            // label2
            // 
            label2.AutoSize = false;

            label2.Font = new Font("맑은 고딕", 15F, FontStyle.Bold, GraphicsUnit.Point);

            label2.Location = new Point(644, 282);

            label2.ForeColor = Color.FromArgb(173, 181, 199);
            label2.BackColor = Color.Transparent;
            label2.TextAlign = ContentAlignment.MiddleLeft;
            label2.Name = "label2";
            label2.Size = new Size(360, 40);

            label2.TabIndex = 1;
            label2.Text = "시간";
            // 
            // lblMovie
            // 
            lblMovie.AutoSize = false;

            lblMovie.Font = new Font("맑은 고딕", 21F, FontStyle.Bold, GraphicsUnit.Point);

            lblMovie.Location = new Point(76, 144);

            lblMovie.ForeColor = Color.FromArgb(248, 249, 252);
            lblMovie.BackColor = Color.Transparent;
            lblMovie.TextAlign = ContentAlignment.MiddleCenter;
            lblMovie.Name = "lblMovie";
            lblMovie.Size = new Size(1026, 68);

            lblMovie.TabIndex = 1;
            lblMovie.Text = "날짜 / 시간";
            // 
            // btnNext
            // 
            btnNext.Font = new Font("맑은 고딕", 17F, FontStyle.Bold, GraphicsUnit.Point);

            btnNext.Location = new Point(369, 507);

            btnNext.ForeColor = Color.FromArgb(248, 249, 252);
            btnNext.BackColor = Color.FromArgb(193, 38, 57);
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Cursor = Cursors.Hand;
            btnNext.TextAlign = ContentAlignment.MiddleCenter;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatAppearance.MouseOverBackColor = Color.FromArgb(218, 52, 71);
            btnNext.FlatAppearance.MouseDownBackColor = Color.FromArgb(160, 29, 44);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(440, 70);

            btnNext.TabIndex = 2;
            btnNext.Text = "좌석 선택  →";

            btnNext.UseVisualStyleBackColor = false;

            btnNext.Click += btnNext_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(36, 666);

            btnBack.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnBack.ForeColor = Color.FromArgb(248, 249, 252);
            btnBack.BackColor = Color.FromArgb(31, 34, 44);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Cursor = Cursors.Hand;
            btnBack.TextAlign = ContentAlignment.MiddleCenter;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(170, 54);

            btnBack.TabIndex = 3;
            btnBack.Text = "← 이전으로";

            btnBack.UseVisualStyleBackColor = false;

            btnBack.Click += btnBack_Click;
            // 
            // TimeForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(1178, 744);

            Controls.Add(btnBack);
            Controls.Add(btnNext);
            Controls.Add(label2);
            Controls.Add(lblMovie);
            Controls.Add(label1);
            Controls.Add(cmbTime);
            Controls.Add(cmbDate);
            BackColor = Color.FromArgb(18, 19, 25);
            ForeColor = Color.FromArgb(248, 249, 252);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "TimeForm";
            Text = "MOVIE CINEMA | 상영 일정";

            Load += TimeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbDate;
        private ComboBox cmbTime;
        private Label label1;
        private Label label2;
        private Label lblMovie;
        private Button btnNext;
        private Button btnBack;
    }
}