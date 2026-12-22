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
    public partial class MovieForm : Form
    {

        Form previousForm;
        public MovieForm(Form previousForm)
        {
            InitializeComponent();
            CinemaChrome.Attach(this, 1);

            this.previousForm = previousForm;
        }

        private void btnMovie1_Click(object sender, EventArgs e)
        {
            string movie = "오디세이";
            TimeForm timeForm = new TimeForm(movie, this);
            timeForm.Show();
            this.Hide();
        }

        private void btnMovie2_Click(object sender, EventArgs e)
        {
            string movie = "사랑의 하츄핑 고래보석의 진실";
            TimeForm timeForm = new TimeForm(movie, this);
            timeForm.Show();
            this.Hide();
        }

        private void btnMovie3_Click(object sender, EventArgs e)
        {
            string movie = "스파이더맨 브랜드 뉴 데이";
            TimeForm timeForm = new TimeForm(movie, this);
            timeForm.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            previousForm.Show();
            this.Close();
        }
    }
}
