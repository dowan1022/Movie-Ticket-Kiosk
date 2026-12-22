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

namespace 영화예매키오스크
{
    public partial class TimeForm : Form
    {
        string movie;

        Form previousForm;

        public TimeForm(string movie, Form previousForm)
        {
            InitializeComponent();
            CinemaChrome.Attach(this, 2);

            this.movie = movie;

            this.previousForm = previousForm;
        }

        private void TimeForm_Load(object sender, EventArgs e)
        {
            // 영화 제목
            lblMovie.Text = "선택 영화 : " + movie;

            // 날짜 초기화
            cmbDate.Items.Clear();

            // 오늘부터 5일
            for (int i = 0; i < 5; i++)
            {
                DateTime date = DateTime.Today.AddDays(i);

                cmbDate.Items.Add(date.ToString("M월 d일 (ddd)"));
            }

            // 첫 번째 날짜 선택
            cmbDate.SelectedIndex = 0;

            // 첫 번째 시간 선택
            if (cmbTime.Items.Count > 0)
            {
                cmbTime.SelectedIndex = 0;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string date = cmbDate.SelectedItem.ToString();
            string time = cmbTime.SelectedItem.ToString();

            SeatForm seatForm = new SeatForm(movie, date, time, this);

            seatForm.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            previousForm.Show();

            this.Close();
        }
    }
}
