using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 영화예매키오스크
{

    public partial class PayForm : Form
    {
        string movie;
        string date;
        string time;

        int adult;
        int teen;

        List<string> seats;

        Form previousForm;

        public PayForm(
            string movie,
            string date,
            string time,
            int adult,
            int teen,
            List<string> seats,
            Form previousForm)
        {
            InitializeComponent();
            CinemaChrome.Attach(this, 4);

            this.movie = movie;
            this.date = date;
            this.time = time;

            this.adult = adult;
            this.teen = teen;

            this.seats = seats;
            this.previousForm = previousForm;
        }

        private void PayForm_Load(object sender, EventArgs e)
        {
            lblMovie.Text = movie;

            lblDate.Text = date;

            lblTime.Text = time;

            lblPeople.Text =
                "성인 " + adult + "명 / 청소년 " + teen + "명";

            lblSeat.Text =
                string.Join(", ", seats);

            int price = adult * 15000 + teen * 12000;

            lblPrice.Text =
                price.ToString("N0") + "원";

            cmbPay.SelectedIndex = 0;
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            string payment =
                cmbPay.SelectedItem.ToString();

            DialogResult result = MessageBox.Show(
                payment + "로 결제하시겠습니까?",
                "결제 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "결제가 완료되었습니다.\n영화 티켓을 출력합니다.",
                    "결제 완료",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // 영화티켓 화면으로 이동
                FinalForm finalForm = new FinalForm(
                    movie,
                    date,
                    time,
                    adult,
                    teen,
                    seats,
                    payment
                );

                finalForm.Show();

                this.Hide();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }
    }
}
