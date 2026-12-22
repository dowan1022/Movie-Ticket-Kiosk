namespace 영화예매키오스크
{
    partial class SeatForm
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
            label1 = new Label();
            lblMovie = new Label();
            lblDate = new Label();
            lblTime = new Label();
            label5 = new Label();
            label6 = new Label();
            lblAdult = new Label();
            lblTeen = new Label();
            btnAdultMinus = new Button();
            btnTeenPlus = new Button();
            btnAdultPlus = new Button();
            btnTeenMinus = new Button();
            lblSelectedSeat = new Label();
            lblPrice = new Label();
            btnNext = new Button();
            btnA1 = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button18 = new Button();
            button19 = new Button();
            button20 = new Button();
            button21 = new Button();
            button22 = new Button();
            button23 = new Button();
            button24 = new Button();
            button25 = new Button();
            button27 = new Button();
            button28 = new Button();
            button29 = new Button();
            button30 = new Button();
            button31 = new Button();
            button32 = new Button();
            button33 = new Button();
            button34 = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = false;

            label1.Font = new Font("맑은 고딕", 23F, FontStyle.Bold, GraphicsUnit.Point);

            label1.Location = new Point(36, 89);

            label1.ForeColor = Color.FromArgb(248, 249, 252);
            label1.BackColor = Color.Transparent;
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Name = "label1";
            label1.Size = new Size(700, 54);

            label1.TabIndex = 0;
            label1.Text = "좌석 선택";

            // 
            // lblMovie
            // 
            lblMovie.AutoSize = false;

            lblMovie.Font = new Font("맑은 고딕", 15F, FontStyle.Bold, GraphicsUnit.Point);

            lblMovie.Location = new Point(48, 148);

            lblMovie.ForeColor = Color.FromArgb(248, 249, 252);
            lblMovie.BackColor = Color.Transparent;
            lblMovie.TextAlign = ContentAlignment.MiddleLeft;
            lblMovie.Name = "lblMovie";
            lblMovie.Size = new Size(690, 45);

            lblMovie.TabIndex = 0;
            lblMovie.Text = "선택영화 :";
            // 
            // lblDate
            // 
            lblDate.AutoSize = false;

            lblDate.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);

            lblDate.Location = new Point(48, 195);

            lblDate.ForeColor = Color.FromArgb(173, 181, 199);
            lblDate.BackColor = Color.Transparent;
            lblDate.TextAlign = ContentAlignment.MiddleLeft;
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(380, 32);

            lblDate.TabIndex = 0;
            lblDate.Text = "날짜 :";
            // 
            // lblTime
            // 
            lblTime.AutoSize = false;

            lblTime.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);

            lblTime.Location = new Point(438, 195);

            lblTime.ForeColor = Color.FromArgb(173, 181, 199);
            lblTime.BackColor = Color.Transparent;
            lblTime.TextAlign = ContentAlignment.MiddleLeft;
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(300, 32);

            lblTime.TabIndex = 0;
            lblTime.Text = "시간 :";
            // 
            // label5
            // 
            label5.AutoSize = false;

            label5.Font = new Font("맑은 고딕", 14F, FontStyle.Bold, GraphicsUnit.Point);

            label5.Location = new Point(815, 158);

            label5.ForeColor = Color.FromArgb(248, 249, 252);
            label5.BackColor = Color.Transparent;
            label5.TextAlign = ContentAlignment.MiddleLeft;
            label5.Name = "label5";
            label5.Size = new Size(120, 42);

            label5.TabIndex = 1;
            label5.Text = "성인";
            // 
            // label6
            // 
            label6.AutoSize = false;

            label6.Font = new Font("맑은 고딕", 14F, FontStyle.Bold, GraphicsUnit.Point);

            label6.Location = new Point(815, 224);

            label6.ForeColor = Color.FromArgb(248, 249, 252);
            label6.BackColor = Color.Transparent;
            label6.TextAlign = ContentAlignment.MiddleLeft;
            label6.Name = "label6";
            label6.Size = new Size(120, 42);

            label6.TabIndex = 1;
            label6.Text = "청소년";
            // 
            // lblAdult
            // 
            lblAdult.AutoSize = false;

            lblAdult.Font = new Font("맑은 고딕", 16F, FontStyle.Bold, GraphicsUnit.Point);

            lblAdult.Location = new Point(987, 158);

            lblAdult.ForeColor = Color.FromArgb(248, 249, 252);
            lblAdult.BackColor = Color.Transparent;
            lblAdult.TextAlign = ContentAlignment.MiddleCenter;
            lblAdult.Name = "lblAdult";
            lblAdult.Size = new Size(62, 42);

            lblAdult.TabIndex = 1;
            lblAdult.Text = "0";
            // 
            // lblTeen
            // 
            lblTeen.AutoSize = false;

            lblTeen.Font = new Font("맑은 고딕", 16F, FontStyle.Bold, GraphicsUnit.Point);

            lblTeen.Location = new Point(987, 224);

            lblTeen.ForeColor = Color.FromArgb(248, 249, 252);
            lblTeen.BackColor = Color.Transparent;
            lblTeen.TextAlign = ContentAlignment.MiddleCenter;
            lblTeen.Name = "lblTeen";
            lblTeen.Size = new Size(62, 42);

            lblTeen.TabIndex = 1;
            lblTeen.Text = "0";
            // 
            // btnAdultMinus
            // 
            btnAdultMinus.Font = new Font("맑은 고딕", 17F, FontStyle.Bold, GraphicsUnit.Point);

            btnAdultMinus.Location = new Point(938, 158);

            btnAdultMinus.ForeColor = Color.FromArgb(248, 249, 252);
            btnAdultMinus.BackColor = Color.FromArgb(31, 34, 44);
            btnAdultMinus.FlatStyle = FlatStyle.Flat;
            btnAdultMinus.Cursor = Cursors.Hand;
            btnAdultMinus.TextAlign = ContentAlignment.MiddleCenter;
            btnAdultMinus.FlatAppearance.BorderSize = 0;
            btnAdultMinus.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            btnAdultMinus.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            btnAdultMinus.Name = "btnAdultMinus";
            btnAdultMinus.Size = new Size(44, 42);

            btnAdultMinus.TabIndex = 2;
            btnAdultMinus.Text = "-";
            btnAdultMinus.UseVisualStyleBackColor = false;

            btnAdultMinus.Click += btnAdultMinus_Click;
            // 
            // btnTeenPlus
            // 
            btnTeenPlus.Font = new Font("맑은 고딕", 17F, FontStyle.Bold, GraphicsUnit.Point);

            btnTeenPlus.Location = new Point(1054, 224);

            btnTeenPlus.ForeColor = Color.FromArgb(248, 249, 252);
            btnTeenPlus.BackColor = Color.FromArgb(31, 34, 44);
            btnTeenPlus.FlatStyle = FlatStyle.Flat;
            btnTeenPlus.Cursor = Cursors.Hand;
            btnTeenPlus.TextAlign = ContentAlignment.MiddleCenter;
            btnTeenPlus.FlatAppearance.BorderSize = 0;
            btnTeenPlus.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            btnTeenPlus.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            btnTeenPlus.Name = "btnTeenPlus";
            btnTeenPlus.Size = new Size(44, 42);

            btnTeenPlus.TabIndex = 2;
            btnTeenPlus.Text = "+";
            btnTeenPlus.UseVisualStyleBackColor = false;

            btnTeenPlus.Click += btnTeenPlus_Click;
            // 
            // btnAdultPlus
            // 
            btnAdultPlus.Font = new Font("맑은 고딕", 17F, FontStyle.Bold, GraphicsUnit.Point);

            btnAdultPlus.Location = new Point(1054, 158);

            btnAdultPlus.ForeColor = Color.FromArgb(248, 249, 252);
            btnAdultPlus.BackColor = Color.FromArgb(31, 34, 44);
            btnAdultPlus.FlatStyle = FlatStyle.Flat;
            btnAdultPlus.Cursor = Cursors.Hand;
            btnAdultPlus.TextAlign = ContentAlignment.MiddleCenter;
            btnAdultPlus.FlatAppearance.BorderSize = 0;
            btnAdultPlus.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            btnAdultPlus.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            btnAdultPlus.Name = "btnAdultPlus";
            btnAdultPlus.Size = new Size(44, 42);

            btnAdultPlus.TabIndex = 2;
            btnAdultPlus.Text = "+";
            btnAdultPlus.UseVisualStyleBackColor = false;

            btnAdultPlus.Click += btnAdultPlus_Click;
            // 
            // btnTeenMinus
            // 
            btnTeenMinus.Font = new Font("맑은 고딕", 17F, FontStyle.Bold, GraphicsUnit.Point);

            btnTeenMinus.Location = new Point(938, 224);

            btnTeenMinus.ForeColor = Color.FromArgb(248, 249, 252);
            btnTeenMinus.BackColor = Color.FromArgb(31, 34, 44);
            btnTeenMinus.FlatStyle = FlatStyle.Flat;
            btnTeenMinus.Cursor = Cursors.Hand;
            btnTeenMinus.TextAlign = ContentAlignment.MiddleCenter;
            btnTeenMinus.FlatAppearance.BorderSize = 0;
            btnTeenMinus.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            btnTeenMinus.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            btnTeenMinus.Name = "btnTeenMinus";
            btnTeenMinus.Size = new Size(44, 42);

            btnTeenMinus.TabIndex = 2;
            btnTeenMinus.Text = "-";
            btnTeenMinus.UseVisualStyleBackColor = false;

            btnTeenMinus.Click += btnTeenMinus_Click;
            // 
            // lblSelectedSeat
            // 
            lblSelectedSeat.AutoSize = false;

            lblSelectedSeat.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);

            lblSelectedSeat.Location = new Point(815, 342);

            lblSelectedSeat.ForeColor = Color.FromArgb(248, 249, 252);
            lblSelectedSeat.BackColor = Color.Transparent;
            lblSelectedSeat.TextAlign = ContentAlignment.TopLeft;
            lblSelectedSeat.Name = "lblSelectedSeat";
            lblSelectedSeat.Size = new Size(280, 128);

            lblSelectedSeat.TabIndex = 3;
            lblSelectedSeat.Text = "선택 좌석 :";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = false;

            lblPrice.Font = new Font("맑은 고딕", 17F, FontStyle.Bold, GraphicsUnit.Point);

            lblPrice.Location = new Point(815, 489);

            lblPrice.ForeColor = Color.FromArgb(248, 249, 252);
            lblPrice.BackColor = Color.Transparent;
            lblPrice.TextAlign = ContentAlignment.MiddleLeft;
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(280, 80);

            lblPrice.TabIndex = 3;
            lblPrice.Text = "총 금액 : 0원";
            // 
            // btnNext
            // 
            btnNext.Font = new Font("맑은 고딕", 15F, FontStyle.Bold, GraphicsUnit.Point);

            btnNext.Location = new Point(815, 586);

            btnNext.ForeColor = Color.FromArgb(248, 249, 252);
            btnNext.BackColor = Color.FromArgb(193, 38, 57);
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Cursor = Cursors.Hand;
            btnNext.TextAlign = ContentAlignment.MiddleCenter;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatAppearance.MouseOverBackColor = Color.FromArgb(218, 52, 71);
            btnNext.FlatAppearance.MouseDownBackColor = Color.FromArgb(160, 29, 44);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(280, 58);

            btnNext.TabIndex = 4;
            btnNext.Text = "결제하기  →";

            btnNext.UseVisualStyleBackColor = false;

            btnNext.Click += btnNext_Click;
            // 
            // btnA1
            // 
            btnA1.Location = new Point(61, 333);

            btnA1.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            btnA1.ForeColor = Color.FromArgb(248, 249, 252);
            btnA1.BackColor = Color.FromArgb(31, 34, 44);
            btnA1.FlatStyle = FlatStyle.Flat;
            btnA1.Cursor = Cursors.Hand;
            btnA1.TextAlign = ContentAlignment.MiddleCenter;
            btnA1.FlatAppearance.BorderSize = 0;
            btnA1.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            btnA1.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            btnA1.Name = "btnA1";
            btnA1.Size = new Size(68, 51);

            btnA1.TabIndex = 5;
            btnA1.Text = "A1";
            btnA1.UseVisualStyleBackColor = false;

            btnA1.Click += Seat_Click;
            // 
            // button1
            // 
            button1.Location = new Point(140, 333);

            button1.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button1.ForeColor = Color.FromArgb(248, 249, 252);
            button1.BackColor = Color.FromArgb(31, 34, 44);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Cursor = Cursors.Hand;
            button1.TextAlign = ContentAlignment.MiddleCenter;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button1.Name = "button1";
            button1.Size = new Size(68, 51);

            button1.TabIndex = 5;
            button1.Text = "A2";
            button1.UseVisualStyleBackColor = false;

            button1.Click += Seat_Click;
            // 
            // button2
            // 
            button2.Location = new Point(219, 333);

            button2.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button2.ForeColor = Color.FromArgb(248, 249, 252);
            button2.BackColor = Color.FromArgb(31, 34, 44);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Cursor = Cursors.Hand;
            button2.TextAlign = ContentAlignment.MiddleCenter;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button2.Name = "button2";
            button2.Size = new Size(68, 51);

            button2.TabIndex = 5;
            button2.Text = "A3";
            button2.UseVisualStyleBackColor = false;

            button2.Click += Seat_Click;
            // 
            // button3
            // 
            button3.Location = new Point(298, 333);

            button3.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button3.ForeColor = Color.FromArgb(248, 249, 252);
            button3.BackColor = Color.FromArgb(31, 34, 44);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Cursor = Cursors.Hand;
            button3.TextAlign = ContentAlignment.MiddleCenter;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button3.Name = "button3";
            button3.Size = new Size(68, 51);

            button3.TabIndex = 5;
            button3.Text = "A4";
            button3.UseVisualStyleBackColor = false;

            button3.Click += Seat_Click;
            // 
            // button4
            // 
            button4.Location = new Point(405, 333);

            button4.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button4.ForeColor = Color.FromArgb(248, 249, 252);
            button4.BackColor = Color.FromArgb(31, 34, 44);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Cursor = Cursors.Hand;
            button4.TextAlign = ContentAlignment.MiddleCenter;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button4.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button4.Name = "button4";
            button4.Size = new Size(68, 51);

            button4.TabIndex = 5;
            button4.Text = "A5";
            button4.UseVisualStyleBackColor = false;

            button4.Click += Seat_Click;
            // 
            // button5
            // 
            button5.Location = new Point(484, 333);

            button5.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button5.ForeColor = Color.FromArgb(248, 249, 252);
            button5.BackColor = Color.FromArgb(31, 34, 44);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Cursor = Cursors.Hand;
            button5.TextAlign = ContentAlignment.MiddleCenter;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button5.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button5.Name = "button5";
            button5.Size = new Size(68, 51);

            button5.TabIndex = 5;
            button5.Text = "A6";
            button5.UseVisualStyleBackColor = false;

            button5.Click += Seat_Click;
            // 
            // button6
            // 
            button6.Location = new Point(563, 333);

            button6.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button6.ForeColor = Color.FromArgb(248, 249, 252);
            button6.BackColor = Color.FromArgb(31, 34, 44);
            button6.FlatStyle = FlatStyle.Flat;
            button6.Cursor = Cursors.Hand;
            button6.TextAlign = ContentAlignment.MiddleCenter;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button6.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button6.Name = "button6";
            button6.Size = new Size(68, 51);

            button6.TabIndex = 5;
            button6.Text = "A7";
            button6.UseVisualStyleBackColor = false;

            button6.Click += Seat_Click;
            // 
            // button7
            // 
            button7.Location = new Point(642, 333);

            button7.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button7.ForeColor = Color.FromArgb(248, 249, 252);
            button7.BackColor = Color.FromArgb(31, 34, 44);
            button7.FlatStyle = FlatStyle.Flat;
            button7.Cursor = Cursors.Hand;
            button7.TextAlign = ContentAlignment.MiddleCenter;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button7.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button7.Name = "button7";
            button7.Size = new Size(68, 51);

            button7.TabIndex = 5;
            button7.Text = "A8";
            button7.UseVisualStyleBackColor = false;

            button7.Click += Seat_Click;
            // 
            // button9
            // 
            button9.Location = new Point(61, 398);

            button9.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button9.ForeColor = Color.FromArgb(248, 249, 252);
            button9.BackColor = Color.FromArgb(31, 34, 44);
            button9.FlatStyle = FlatStyle.Flat;
            button9.Cursor = Cursors.Hand;
            button9.TextAlign = ContentAlignment.MiddleCenter;
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button9.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button9.Name = "button9";
            button9.Size = new Size(68, 51);

            button9.TabIndex = 5;
            button9.Text = "B1";
            button9.UseVisualStyleBackColor = false;

            button9.Click += Seat_Click;
            // 
            // button10
            // 
            button10.Location = new Point(140, 398);

            button10.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button10.ForeColor = Color.FromArgb(248, 249, 252);
            button10.BackColor = Color.FromArgb(31, 34, 44);
            button10.FlatStyle = FlatStyle.Flat;
            button10.Cursor = Cursors.Hand;
            button10.TextAlign = ContentAlignment.MiddleCenter;
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button10.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button10.Name = "button10";
            button10.Size = new Size(68, 51);

            button10.TabIndex = 5;
            button10.Text = "B2";
            button10.UseVisualStyleBackColor = false;

            button10.Click += Seat_Click;
            // 
            // button11
            // 
            button11.Location = new Point(219, 398);

            button11.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button11.ForeColor = Color.FromArgb(248, 249, 252);
            button11.BackColor = Color.FromArgb(31, 34, 44);
            button11.FlatStyle = FlatStyle.Flat;
            button11.Cursor = Cursors.Hand;
            button11.TextAlign = ContentAlignment.MiddleCenter;
            button11.FlatAppearance.BorderSize = 0;
            button11.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button11.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button11.Name = "button11";
            button11.Size = new Size(68, 51);

            button11.TabIndex = 5;
            button11.Text = "B3";
            button11.UseVisualStyleBackColor = false;

            button11.Click += Seat_Click;
            // 
            // button12
            // 
            button12.Location = new Point(298, 398);

            button12.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button12.ForeColor = Color.FromArgb(248, 249, 252);
            button12.BackColor = Color.FromArgb(31, 34, 44);
            button12.FlatStyle = FlatStyle.Flat;
            button12.Cursor = Cursors.Hand;
            button12.TextAlign = ContentAlignment.MiddleCenter;
            button12.FlatAppearance.BorderSize = 0;
            button12.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button12.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button12.Name = "button12";
            button12.Size = new Size(68, 51);

            button12.TabIndex = 5;
            button12.Text = "B4";
            button12.UseVisualStyleBackColor = false;

            button12.Click += Seat_Click;
            // 
            // button13
            // 
            button13.Location = new Point(405, 398);

            button13.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button13.ForeColor = Color.FromArgb(248, 249, 252);
            button13.BackColor = Color.FromArgb(31, 34, 44);
            button13.FlatStyle = FlatStyle.Flat;
            button13.Cursor = Cursors.Hand;
            button13.TextAlign = ContentAlignment.MiddleCenter;
            button13.FlatAppearance.BorderSize = 0;
            button13.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button13.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button13.Name = "button13";
            button13.Size = new Size(68, 51);

            button13.TabIndex = 5;
            button13.Text = "B5";
            button13.UseVisualStyleBackColor = false;

            button13.Click += Seat_Click;
            // 
            // button14
            // 
            button14.Location = new Point(484, 398);

            button14.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button14.ForeColor = Color.FromArgb(248, 249, 252);
            button14.BackColor = Color.FromArgb(31, 34, 44);
            button14.FlatStyle = FlatStyle.Flat;
            button14.Cursor = Cursors.Hand;
            button14.TextAlign = ContentAlignment.MiddleCenter;
            button14.FlatAppearance.BorderSize = 0;
            button14.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button14.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button14.Name = "button14";
            button14.Size = new Size(68, 51);

            button14.TabIndex = 5;
            button14.Text = "B6";
            button14.UseVisualStyleBackColor = false;

            button14.Click += Seat_Click;
            // 
            // button15
            // 
            button15.Location = new Point(563, 398);

            button15.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button15.ForeColor = Color.FromArgb(248, 249, 252);
            button15.BackColor = Color.FromArgb(31, 34, 44);
            button15.FlatStyle = FlatStyle.Flat;
            button15.Cursor = Cursors.Hand;
            button15.TextAlign = ContentAlignment.MiddleCenter;
            button15.FlatAppearance.BorderSize = 0;
            button15.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button15.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button15.Name = "button15";
            button15.Size = new Size(68, 51);

            button15.TabIndex = 5;
            button15.Text = "B7";
            button15.UseVisualStyleBackColor = false;

            button15.Click += Seat_Click;
            // 
            // button16
            // 
            button16.Location = new Point(642, 398);

            button16.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button16.ForeColor = Color.FromArgb(248, 249, 252);
            button16.BackColor = Color.FromArgb(31, 34, 44);
            button16.FlatStyle = FlatStyle.Flat;
            button16.Cursor = Cursors.Hand;
            button16.TextAlign = ContentAlignment.MiddleCenter;
            button16.FlatAppearance.BorderSize = 0;
            button16.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button16.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button16.Name = "button16";
            button16.Size = new Size(68, 51);

            button16.TabIndex = 5;
            button16.Text = "B8";
            button16.UseVisualStyleBackColor = false;

            button16.Click += Seat_Click;
            // 
            // button18
            // 
            button18.Location = new Point(61, 463);

            button18.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button18.ForeColor = Color.FromArgb(248, 249, 252);
            button18.BackColor = Color.FromArgb(31, 34, 44);
            button18.FlatStyle = FlatStyle.Flat;
            button18.Cursor = Cursors.Hand;
            button18.TextAlign = ContentAlignment.MiddleCenter;
            button18.FlatAppearance.BorderSize = 0;
            button18.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button18.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button18.Name = "button18";
            button18.Size = new Size(68, 51);

            button18.TabIndex = 5;
            button18.Text = "C1";
            button18.UseVisualStyleBackColor = false;

            button18.Click += Seat_Click;
            // 
            // button19
            // 
            button19.Location = new Point(140, 463);

            button19.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button19.ForeColor = Color.FromArgb(248, 249, 252);
            button19.BackColor = Color.FromArgb(31, 34, 44);
            button19.FlatStyle = FlatStyle.Flat;
            button19.Cursor = Cursors.Hand;
            button19.TextAlign = ContentAlignment.MiddleCenter;
            button19.FlatAppearance.BorderSize = 0;
            button19.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button19.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button19.Name = "button19";
            button19.Size = new Size(68, 51);

            button19.TabIndex = 5;
            button19.Text = "C2";
            button19.UseVisualStyleBackColor = false;

            button19.Click += Seat_Click;
            // 
            // button20
            // 
            button20.Location = new Point(219, 463);

            button20.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button20.ForeColor = Color.FromArgb(248, 249, 252);
            button20.BackColor = Color.FromArgb(31, 34, 44);
            button20.FlatStyle = FlatStyle.Flat;
            button20.Cursor = Cursors.Hand;
            button20.TextAlign = ContentAlignment.MiddleCenter;
            button20.FlatAppearance.BorderSize = 0;
            button20.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button20.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button20.Name = "button20";
            button20.Size = new Size(68, 51);

            button20.TabIndex = 5;
            button20.Text = "C3";
            button20.UseVisualStyleBackColor = false;

            button20.Click += Seat_Click;
            // 
            // button21
            // 
            button21.Location = new Point(298, 463);

            button21.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button21.ForeColor = Color.FromArgb(248, 249, 252);
            button21.BackColor = Color.FromArgb(31, 34, 44);
            button21.FlatStyle = FlatStyle.Flat;
            button21.Cursor = Cursors.Hand;
            button21.TextAlign = ContentAlignment.MiddleCenter;
            button21.FlatAppearance.BorderSize = 0;
            button21.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button21.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button21.Name = "button21";
            button21.Size = new Size(68, 51);

            button21.TabIndex = 5;
            button21.Text = "C4";
            button21.UseVisualStyleBackColor = false;

            button21.Click += Seat_Click;
            // 
            // button22
            // 
            button22.Location = new Point(405, 463);

            button22.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button22.ForeColor = Color.FromArgb(248, 249, 252);
            button22.BackColor = Color.FromArgb(31, 34, 44);
            button22.FlatStyle = FlatStyle.Flat;
            button22.Cursor = Cursors.Hand;
            button22.TextAlign = ContentAlignment.MiddleCenter;
            button22.FlatAppearance.BorderSize = 0;
            button22.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button22.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button22.Name = "button22";
            button22.Size = new Size(68, 51);

            button22.TabIndex = 5;
            button22.Text = "C5";
            button22.UseVisualStyleBackColor = false;

            button22.Click += Seat_Click;
            // 
            // button23
            // 
            button23.Location = new Point(484, 463);

            button23.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button23.ForeColor = Color.FromArgb(248, 249, 252);
            button23.BackColor = Color.FromArgb(31, 34, 44);
            button23.FlatStyle = FlatStyle.Flat;
            button23.Cursor = Cursors.Hand;
            button23.TextAlign = ContentAlignment.MiddleCenter;
            button23.FlatAppearance.BorderSize = 0;
            button23.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button23.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button23.Name = "button23";
            button23.Size = new Size(68, 51);

            button23.TabIndex = 5;
            button23.Text = "C6";
            button23.UseVisualStyleBackColor = false;

            button23.Click += Seat_Click;
            // 
            // button24
            // 
            button24.Location = new Point(563, 463);

            button24.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button24.ForeColor = Color.FromArgb(248, 249, 252);
            button24.BackColor = Color.FromArgb(31, 34, 44);
            button24.FlatStyle = FlatStyle.Flat;
            button24.Cursor = Cursors.Hand;
            button24.TextAlign = ContentAlignment.MiddleCenter;
            button24.FlatAppearance.BorderSize = 0;
            button24.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button24.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button24.Name = "button24";
            button24.Size = new Size(68, 51);

            button24.TabIndex = 5;
            button24.Text = "C7";
            button24.UseVisualStyleBackColor = false;

            button24.Click += Seat_Click;
            // 
            // button25
            // 
            button25.Location = new Point(642, 463);

            button25.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button25.ForeColor = Color.FromArgb(248, 249, 252);
            button25.BackColor = Color.FromArgb(31, 34, 44);
            button25.FlatStyle = FlatStyle.Flat;
            button25.Cursor = Cursors.Hand;
            button25.TextAlign = ContentAlignment.MiddleCenter;
            button25.FlatAppearance.BorderSize = 0;
            button25.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button25.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button25.Name = "button25";
            button25.Size = new Size(68, 51);

            button25.TabIndex = 5;
            button25.Text = "C8";
            button25.UseVisualStyleBackColor = false;

            button25.Click += Seat_Click;
            // 
            // button27
            // 
            button27.Location = new Point(61, 528);

            button27.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button27.ForeColor = Color.FromArgb(248, 249, 252);
            button27.BackColor = Color.FromArgb(31, 34, 44);
            button27.FlatStyle = FlatStyle.Flat;
            button27.Cursor = Cursors.Hand;
            button27.TextAlign = ContentAlignment.MiddleCenter;
            button27.FlatAppearance.BorderSize = 0;
            button27.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button27.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button27.Name = "button27";
            button27.Size = new Size(68, 51);

            button27.TabIndex = 5;
            button27.Text = "D1";
            button27.UseVisualStyleBackColor = false;

            button27.Click += Seat_Click;
            // 
            // button28
            // 
            button28.Location = new Point(140, 528);

            button28.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button28.ForeColor = Color.FromArgb(248, 249, 252);
            button28.BackColor = Color.FromArgb(31, 34, 44);
            button28.FlatStyle = FlatStyle.Flat;
            button28.Cursor = Cursors.Hand;
            button28.TextAlign = ContentAlignment.MiddleCenter;
            button28.FlatAppearance.BorderSize = 0;
            button28.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button28.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button28.Name = "button28";
            button28.Size = new Size(68, 51);

            button28.TabIndex = 5;
            button28.Text = "D2";
            button28.UseVisualStyleBackColor = false;

            button28.Click += Seat_Click;
            // 
            // button29
            // 
            button29.Location = new Point(219, 528);

            button29.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button29.ForeColor = Color.FromArgb(248, 249, 252);
            button29.BackColor = Color.FromArgb(31, 34, 44);
            button29.FlatStyle = FlatStyle.Flat;
            button29.Cursor = Cursors.Hand;
            button29.TextAlign = ContentAlignment.MiddleCenter;
            button29.FlatAppearance.BorderSize = 0;
            button29.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button29.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button29.Name = "button29";
            button29.Size = new Size(68, 51);

            button29.TabIndex = 5;
            button29.Text = "D3";
            button29.UseVisualStyleBackColor = false;

            button29.Click += Seat_Click;
            // 
            // button30
            // 
            button30.Location = new Point(298, 528);

            button30.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button30.ForeColor = Color.FromArgb(248, 249, 252);
            button30.BackColor = Color.FromArgb(31, 34, 44);
            button30.FlatStyle = FlatStyle.Flat;
            button30.Cursor = Cursors.Hand;
            button30.TextAlign = ContentAlignment.MiddleCenter;
            button30.FlatAppearance.BorderSize = 0;
            button30.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button30.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button30.Name = "button30";
            button30.Size = new Size(68, 51);

            button30.TabIndex = 5;
            button30.Text = "D4";
            button30.UseVisualStyleBackColor = false;

            button30.Click += Seat_Click;
            // 
            // button31
            // 
            button31.Location = new Point(405, 528);

            button31.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button31.ForeColor = Color.FromArgb(248, 249, 252);
            button31.BackColor = Color.FromArgb(31, 34, 44);
            button31.FlatStyle = FlatStyle.Flat;
            button31.Cursor = Cursors.Hand;
            button31.TextAlign = ContentAlignment.MiddleCenter;
            button31.FlatAppearance.BorderSize = 0;
            button31.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button31.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button31.Name = "button31";
            button31.Size = new Size(68, 51);

            button31.TabIndex = 5;
            button31.Text = "D5";
            button31.UseVisualStyleBackColor = false;

            button31.Click += Seat_Click;
            // 
            // button32
            // 
            button32.Location = new Point(484, 528);

            button32.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button32.ForeColor = Color.FromArgb(248, 249, 252);
            button32.BackColor = Color.FromArgb(31, 34, 44);
            button32.FlatStyle = FlatStyle.Flat;
            button32.Cursor = Cursors.Hand;
            button32.TextAlign = ContentAlignment.MiddleCenter;
            button32.FlatAppearance.BorderSize = 0;
            button32.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button32.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button32.Name = "button32";
            button32.Size = new Size(68, 51);

            button32.TabIndex = 5;
            button32.Text = "D6";
            button32.UseVisualStyleBackColor = false;

            button32.Click += Seat_Click;
            // 
            // button33
            // 
            button33.Location = new Point(563, 528);

            button33.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button33.ForeColor = Color.FromArgb(248, 249, 252);
            button33.BackColor = Color.FromArgb(31, 34, 44);
            button33.FlatStyle = FlatStyle.Flat;
            button33.Cursor = Cursors.Hand;
            button33.TextAlign = ContentAlignment.MiddleCenter;
            button33.FlatAppearance.BorderSize = 0;
            button33.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button33.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button33.Name = "button33";
            button33.Size = new Size(68, 51);

            button33.TabIndex = 5;
            button33.Text = "D7";
            button33.UseVisualStyleBackColor = false;

            button33.Click += Seat_Click;
            // 
            // button34
            // 
            button34.Location = new Point(642, 528);

            button34.Font = new Font("맑은 고딕", 13F, FontStyle.Bold, GraphicsUnit.Point);
            button34.ForeColor = Color.FromArgb(248, 249, 252);
            button34.BackColor = Color.FromArgb(31, 34, 44);
            button34.FlatStyle = FlatStyle.Flat;
            button34.Cursor = Cursors.Hand;
            button34.TextAlign = ContentAlignment.MiddleCenter;
            button34.FlatAppearance.BorderSize = 0;
            button34.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
            button34.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            button34.Name = "button34";
            button34.Size = new Size(68, 51);

            button34.TabIndex = 5;
            button34.Text = "D8";
            button34.UseVisualStyleBackColor = false;

            button34.Click += Seat_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);

            btnBack.Location = new Point(36, 666);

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

            btnBack.TabIndex = 6;
            btnBack.Text = "← 이전으로";

            btnBack.UseVisualStyleBackColor = false;

            btnBack.Click += btnBack_Click;
            // 
            // SeatForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.None;

            ClientSize = new Size(1178, 744);

            Controls.Add(btnBack);
            Controls.Add(button34);
            Controls.Add(button25);
            Controls.Add(button16);
            Controls.Add(button7);
            Controls.Add(button33);
            Controls.Add(button24);
            Controls.Add(button15);
            Controls.Add(button6);
            Controls.Add(button32);
            Controls.Add(button23);
            Controls.Add(button14);
            Controls.Add(button5);
            Controls.Add(button31);
            Controls.Add(button22);
            Controls.Add(button13);
            Controls.Add(button4);
            Controls.Add(button30);
            Controls.Add(button21);
            Controls.Add(button12);
            Controls.Add(button3);
            Controls.Add(button29);
            Controls.Add(button20);
            Controls.Add(button11);
            Controls.Add(button2);
            Controls.Add(button28);
            Controls.Add(button19);
            Controls.Add(button10);
            Controls.Add(button1);
            Controls.Add(button27);
            Controls.Add(button18);
            Controls.Add(button9);
            Controls.Add(btnA1);
            Controls.Add(btnNext);
            Controls.Add(lblPrice);
            Controls.Add(lblSelectedSeat);
            Controls.Add(btnAdultPlus);
            Controls.Add(btnTeenMinus);
            Controls.Add(btnTeenPlus);
            Controls.Add(btnAdultMinus);
            Controls.Add(label6);
            Controls.Add(lblTeen);
            Controls.Add(lblAdult);
            Controls.Add(label5);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(lblMovie);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            BackColor = Color.FromArgb(18, 19, 25);
            ForeColor = Color.FromArgb(248, 249, 252);
            Name = "SeatForm";
            StartPosition = FormStartPosition.CenterScreen;

            Text = "MOVIE CINEMA | 좌석 선택";

            Load += SeatForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblMovie;
        private Label lblDate;
        private Label lblTime;
        private Label label5;
        private Label label6;
        private Label lblAdult;
        private Label lblTeen;
        private Button btnAdultMinus;
        private Button btnTeenPlus;
        private Button btnAdultPlus;
        private Button btnTeenMinus;
        private Label lblSelectedSeat;
        private Label lblPrice;
        private Button btnNext;
        private Button btnA1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button18;
        private Button button19;
        private Button button20;
        private Button button21;
        private Button button22;
        private Button button23;
        private Button button24;
        private Button button25;
        private Button button27;
        private Button button28;
        private Button button29;
        private Button button30;
        private Button button31;
        private Button button32;
        private Button button33;
        private Button button34;
        private Button btnBack;
    }
}