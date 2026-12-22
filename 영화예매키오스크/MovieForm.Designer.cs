namespace 영화예매키오스크
{
    partial class MovieForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MovieForm));
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnMovie1 = new Button();
            btnMovie3 = new Button();
            btnMovie2 = new Button();
            btnBack = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(449, 132);

            pictureBox2.BackColor = Color.FromArgb(31, 34, 44);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(280, 366);

            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;

            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(819, 132);

            pictureBox3.BackColor = Color.FromArgb(31, 34, 44);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(280, 366);

            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;

            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = false;

            label1.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);

            label1.Location = new Point(76, 510);

            label1.ForeColor = Color.FromArgb(248, 249, 252);
            label1.BackColor = Color.Transparent;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Name = "label1";
            label1.Size = new Size(286, 54);

            label1.TabIndex = 1;
            label1.Text = "오디세이";
            // 
            // label2
            // 
            label2.AutoSize = false;

            label2.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);

            label2.Location = new Point(446, 510);

            label2.ForeColor = Color.FromArgb(248, 249, 252);
            label2.BackColor = Color.Transparent;
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Name = "label2";
            label2.Size = new Size(286, 54);

            label2.TabIndex = 1;
            label2.Text = "사랑의 하츄핑 고래보석의 진실";
            // 
            // label3
            // 
            label3.AutoSize = false;

            label3.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);

            label3.Location = new Point(816, 510);

            label3.ForeColor = Color.FromArgb(248, 249, 252);
            label3.BackColor = Color.Transparent;
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Name = "label3";
            label3.Size = new Size(286, 54);

            label3.TabIndex = 1;
            label3.Text = "스파이더맨 브랜드 뉴 데이";
            // 
            // btnMovie1
            // 
            btnMovie1.Location = new Point(79, 578);

            btnMovie1.Font = new Font("맑은 고딕", 14F, FontStyle.Bold, GraphicsUnit.Point);
            btnMovie1.ForeColor = Color.FromArgb(248, 249, 252);
            btnMovie1.BackColor = Color.FromArgb(193, 38, 57);
            btnMovie1.FlatStyle = FlatStyle.Flat;
            btnMovie1.Cursor = Cursors.Hand;
            btnMovie1.TextAlign = ContentAlignment.MiddleCenter;
            btnMovie1.FlatAppearance.BorderSize = 0;
            btnMovie1.FlatAppearance.MouseOverBackColor = Color.FromArgb(218, 52, 71);
            btnMovie1.FlatAppearance.MouseDownBackColor = Color.FromArgb(160, 29, 44);
            btnMovie1.Name = "btnMovie1";
            btnMovie1.Size = new Size(280, 52);

            btnMovie1.TabIndex = 2;
            btnMovie1.Text = "예매하기  →";

            btnMovie1.UseVisualStyleBackColor = false;

            btnMovie1.Click += btnMovie1_Click;
            // 
            // btnMovie3
            // 
            btnMovie3.Location = new Point(819, 578);

            btnMovie3.Font = new Font("맑은 고딕", 14F, FontStyle.Bold, GraphicsUnit.Point);
            btnMovie3.ForeColor = Color.FromArgb(248, 249, 252);
            btnMovie3.BackColor = Color.FromArgb(193, 38, 57);
            btnMovie3.FlatStyle = FlatStyle.Flat;
            btnMovie3.Cursor = Cursors.Hand;
            btnMovie3.TextAlign = ContentAlignment.MiddleCenter;
            btnMovie3.FlatAppearance.BorderSize = 0;
            btnMovie3.FlatAppearance.MouseOverBackColor = Color.FromArgb(218, 52, 71);
            btnMovie3.FlatAppearance.MouseDownBackColor = Color.FromArgb(160, 29, 44);
            btnMovie3.Name = "btnMovie3";
            btnMovie3.Size = new Size(280, 52);

            btnMovie3.TabIndex = 2;
            btnMovie3.Text = "예매하기  →";

            btnMovie3.UseVisualStyleBackColor = false;

            btnMovie3.Click += btnMovie3_Click;
            // 
            // btnMovie2
            // 
            btnMovie2.Location = new Point(449, 578);

            btnMovie2.Font = new Font("맑은 고딕", 14F, FontStyle.Bold, GraphicsUnit.Point);
            btnMovie2.ForeColor = Color.FromArgb(248, 249, 252);
            btnMovie2.BackColor = Color.FromArgb(193, 38, 57);
            btnMovie2.FlatStyle = FlatStyle.Flat;
            btnMovie2.Cursor = Cursors.Hand;
            btnMovie2.TextAlign = ContentAlignment.MiddleCenter;
            btnMovie2.FlatAppearance.BorderSize = 0;
            btnMovie2.FlatAppearance.MouseOverBackColor = Color.FromArgb(218, 52, 71);
            btnMovie2.FlatAppearance.MouseDownBackColor = Color.FromArgb(160, 29, 44);
            btnMovie2.Name = "btnMovie2";
            btnMovie2.Size = new Size(280, 52);

            btnMovie2.TabIndex = 2;
            btnMovie2.Text = "예매하기  →";

            btnMovie2.UseVisualStyleBackColor = false;

            btnMovie2.Click += btnMovie2_Click;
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
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(79, 132);

            pictureBox1.BackColor = Color.FromArgb(31, 34, 44);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(280, 366);

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // MovieForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(1178, 744);

            Controls.Add(btnBack);
            Controls.Add(btnMovie2);
            Controls.Add(btnMovie3);
            Controls.Add(btnMovie1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            BackColor = Color.FromArgb(18, 19, 25);
            ForeColor = Color.FromArgb(248, 249, 252);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MovieForm";
            Text = "MOVIE CINEMA | 영화 선택";

            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnMovie1;
        private Button btnMovie3;
        private Button btnMovie2;
        private Button btnBack;
        private PictureBox pictureBox1;
    }
}