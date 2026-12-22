namespace 영화예매키오스크
{
    partial class FinalForm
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
            lblPrice = new Label();
            lblPayment = new Label();
            lblSeat = new Label();
            lblPeople = new Label();
            lblTime = new Label();
            lblDate = new Label();
            lblMovie = new Label();
            label1 = new Label();
            btnHome = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.None;

            panel1.Controls.Add(lblPrice);
            panel1.Controls.Add(lblPayment);
            panel1.Controls.Add(lblSeat);
            panel1.Controls.Add(lblPeople);
            panel1.Controls.Add(lblTime);
            panel1.Controls.Add(lblDate);
            panel1.Controls.Add(lblMovie);
            panel1.Controls.Add(label1);
            panel1.Font = new Font("맑은 고딕", 9F, FontStyle.Bold, GraphicsUnit.Point);
            panel1.Location = new Point(129, 150);

            panel1.BackColor = Color.FromArgb(250, 248, 241);
            panel1.Name = "panel1";
            panel1.Size = new Size(920, 430);

            panel1.TabIndex = 0;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = false;

            lblPrice.Location = new Point(668, 241);

            lblPrice.Font = new Font("맑은 고딕", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblPrice.ForeColor = Color.FromArgb(174, 31, 49);
            lblPrice.BackColor = Color.Transparent;
            lblPrice.TextAlign = ContentAlignment.MiddleLeft;
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(218, 94);

            lblPrice.TabIndex = 0;
            lblPrice.Text = "결제 금액 :";
            // 
            // lblPayment
            // 
            lblPayment.AutoSize = false;

            lblPayment.Location = new Point(668, 130);

            lblPayment.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            lblPayment.ForeColor = Color.FromArgb(33, 37, 48);
            lblPayment.BackColor = Color.Transparent;
            lblPayment.TextAlign = ContentAlignment.MiddleLeft;
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(218, 95);

            lblPayment.TabIndex = 0;
            lblPayment.Text = "결제 방법 :";
            // 
            // lblSeat
            // 
            lblSeat.AutoSize = false;

            lblSeat.Location = new Point(42, 293);

            lblSeat.Font = new Font("맑은 고딕", 15F, FontStyle.Bold, GraphicsUnit.Point);
            lblSeat.ForeColor = Color.FromArgb(33, 37, 48);
            lblSeat.BackColor = Color.Transparent;
            lblSeat.TextAlign = ContentAlignment.TopLeft;
            lblSeat.Name = "lblSeat";
            lblSeat.Size = new Size(590, 101);

            lblSeat.TabIndex = 0;
            lblSeat.Text = "좌석 :";
            // 
            // lblPeople
            // 
            lblPeople.AutoSize = false;

            lblPeople.Location = new Point(42, 241);

            lblPeople.Font = new Font("맑은 고딕", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblPeople.ForeColor = Color.FromArgb(33, 37, 48);
            lblPeople.BackColor = Color.Transparent;
            lblPeople.TextAlign = ContentAlignment.MiddleLeft;
            lblPeople.Name = "lblPeople";
            lblPeople.Size = new Size(590, 42);

            lblPeople.TabIndex = 0;
            lblPeople.Text = "인원 :";
            // 
            // lblTime
            // 
            lblTime.AutoSize = false;

            lblTime.Location = new Point(340, 181);

            lblTime.Font = new Font("맑은 고딕", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblTime.ForeColor = Color.FromArgb(33, 37, 48);
            lblTime.BackColor = Color.Transparent;
            lblTime.TextAlign = ContentAlignment.MiddleLeft;
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(290, 42);

            lblTime.TabIndex = 0;
            lblTime.Text = "시간 :";
            // 
            // lblDate
            // 
            lblDate.AutoSize = false;

            lblDate.Location = new Point(42, 181);

            lblDate.Font = new Font("맑은 고딕", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblDate.ForeColor = Color.FromArgb(33, 37, 48);
            lblDate.BackColor = Color.Transparent;
            lblDate.TextAlign = ContentAlignment.MiddleLeft;
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(290, 42);

            lblDate.TabIndex = 0;
            lblDate.Text = "날짜 :";
            // 
            // lblMovie
            // 
            lblMovie.AutoSize = false;

            lblMovie.Location = new Point(42, 100);

            lblMovie.Font = new Font("맑은 고딕", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblMovie.ForeColor = Color.FromArgb(33, 37, 48);
            lblMovie.BackColor = Color.Transparent;
            lblMovie.TextAlign = ContentAlignment.MiddleLeft;
            lblMovie.Name = "lblMovie";
            lblMovie.Size = new Size(590, 62);

            lblMovie.TabIndex = 0;
            lblMovie.Text = "영화 :";
            // 
            // label1
            // 
            label1.AutoSize = false;

            label1.Location = new Point(0, 0);

            label1.Font = new Font("맑은 고딕", 25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(248, 249, 252);
            label1.BackColor = Color.FromArgb(193, 38, 57);
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Name = "label1";
            label1.Size = new Size(920, 76);

            label1.TabIndex = 0;
            label1.Text = "MOVIE CINEMA  /  TICKET";

            // 
            // btnHome
            // 
            btnHome.Font = new Font("맑은 고딕", 15F, FontStyle.Bold, GraphicsUnit.Point);

            btnHome.Location = new Point(399, 620);

            btnHome.ForeColor = Color.FromArgb(248, 249, 252);
            btnHome.BackColor = Color.FromArgb(193, 38, 57);
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Cursor = Cursors.Hand;
            btnHome.TextAlign = ContentAlignment.MiddleCenter;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatAppearance.MouseOverBackColor = Color.FromArgb(218, 52, 71);
            btnHome.FlatAppearance.MouseDownBackColor = Color.FromArgb(160, 29, 44);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(380, 62);

            btnHome.TabIndex = 1;
            btnHome.Text = "처음으로  →";

            btnHome.UseVisualStyleBackColor = false;

            btnHome.Click += btnHome_Click;
            // 
            // FinalForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(1178, 744);

            Controls.Add(btnHome);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;

            MinimizeBox = false;
            BackColor = Color.FromArgb(18, 19, 25);
            ForeColor = Color.FromArgb(248, 249, 252);
            MaximizeBox = false;
            Name = "FinalForm";
            StartPosition = FormStartPosition.CenterScreen;

            Text = "MOVIE CINEMA | 예매 완료";

            Load += FinalForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblPrice;
        private Label lblPayment;
        private Label lblSeat;
        private Label lblPeople;
        private Label lblTime;
        private Label lblDate;
        private Label lblMovie;
        private Label label1;
        private Button btnHome;
    }
}