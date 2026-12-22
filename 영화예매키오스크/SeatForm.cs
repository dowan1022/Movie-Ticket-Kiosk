using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace 영화예매키오스크
{
    public partial class SeatForm : Form
    {
        string movie;
        string date;
        string time;

        int adult = 0;
        int teen = 0;

        List<string> seats = new List<string>();

        Form previousForm;

        public SeatForm()
        {
            InitializeComponent();
            CinemaChrome.Attach(this, 3);
        }
        public SeatForm(string movie, string date, string time, Form previousForm)
        {
            InitializeComponent();
            CinemaChrome.Attach(this, 3);

            this.movie = movie;
            this.date = date;
            this.time = time;
            this.previousForm = previousForm;
        }
        private void SeatForm_Load(object sender, EventArgs e)
        {

            lblMovie.Text = "선택 영화 : " + movie;
            lblDate.Text = "날짜 : " + date;
            lblTime.Text = "시간 : " + time;
        }

        private void btnAdultPlus_Click(object sender, EventArgs e)
        {
            adult++;

            lblAdult.Text = adult.ToString();

            ShowPrice();
        }

        private void btnAdultMinus_Click(object sender, EventArgs e)
        {
            if (adult > 0)
            {
                if (adult + teen - 1 < seats.Count)
                {
                    MessageBox.Show("먼저 좌석 선택을 취소해주세요.");
                    return;
                }

                adult--;
            }

            lblAdult.Text = adult.ToString();

            ShowPrice();
        }

        private void btnTeenPlus_Click(object sender, EventArgs e)
        {

            teen++;

            lblTeen.Text = teen.ToString();

            ShowPrice();
        }

        private void btnTeenMinus_Click(object sender, EventArgs e)
        {
            if (teen > 0)
            {
                if (adult + teen - 1 < seats.Count)
                {
                    MessageBox.Show("먼저 좌석 선택을 취소해주세요.");
                    return;
                }

                teen--;
            }

            lblTeen.Text = teen.ToString();

            ShowPrice();
        }
        private void ShowPrice()
        {
            int price = adult * 15000 + teen * 12000;

            lblPrice.Text = "총 금액 : " + price.ToString("N0") + "원";
        }

        private void Seat_Click(object sender, EventArgs e)
        {

            Button btn = (Button)sender;

            int people = adult + teen;

            if (people == 0)
            {
                MessageBox.Show("먼저 인원을 선택해주세요.");
                return;
            }

            // 이미 선택한 좌석을 다시 누른 경우
            if (seats.Contains(btn.Text))
            {
                seats.Remove(btn.Text);

                btn.BackColor = Color.FromArgb(31, 34, 44);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 61, 78);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 46, 60);
            }
            else
            {
                // 인원수보다 많이 선택하려는 경우
                if (seats.Count >= people)
                {
                    MessageBox.Show("인원수만큼만 좌석을 선택할 수 있습니다.");
                    return;
                }

                seats.Add(btn.Text);

                btn.BackColor = Color.FromArgb(193, 38, 57);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(218, 52, 71);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(160, 29, 44);
            }

            lblSelectedSeat.Text =
                "선택 좌석 : " + string.Join(", ", seats);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int people = adult + teen;

            if (people == 0)
            {
                MessageBox.Show("인원을 선택해주세요.");
                return;
            }

            if (seats.Count != people)
            {
                MessageBox.Show("인원수에 맞게 좌석을 선택해주세요.");
                return;
            }

            PayForm payForm = new PayForm(
                movie,
                date,
                time,
                adult,
                teen,
                seats,
                this
            );

            payForm.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            previousForm.Show();

            this.Close();
        }
    }
}
