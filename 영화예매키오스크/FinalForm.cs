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
    public partial class FinalForm : Form
    {
        string movie;
        string date;
        string time;

        int adult;
        int teen;

        List<string> seats;

        string payment;
        public FinalForm(string movie,
            string date,
            string time,
            int adult,
            int teen,
            List<string> seats,
            string payment)
        {
            InitializeComponent();
            CinemaChrome.Attach(this, 5);
            panel1.Paint += CinemaChrome.TicketPaint;

            this.movie = movie;
            this.date = date;
            this.time = time;

            this.adult = adult;
            this.teen = teen;

            this.seats = seats;

            this.payment = payment;
        }

        private void FinalForm_Load(object sender, EventArgs e)
        {
            lblMovie.Text =
                "영화 : " + movie;
            lblDate.Text =
                "날짜 : " + date;
            lblTime.Text =
                "시간 : " + time;
            lblPeople.Text =
                "인원 : 성인 " + adult + "명 / 청소년 " + teen + "명";
            lblSeat.Text =
                "좌석 : " + string.Join(", ", seats);
            lblPayment.Text =
                "결제 방법 : " + payment;
            int price =
                adult * 15000 + teen * 12000;

            lblPrice.Text =
                "결제 금액 : " + price.ToString("N0") + "원";
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}
