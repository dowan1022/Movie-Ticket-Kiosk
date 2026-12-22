namespace 영화예매키오스크
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            CinemaChrome.Attach(this, 0);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            MovieForm movieForm = new MovieForm(this);

            movieForm.Show();
            this.Hide();
        }
    }
}

namespace 영화예매키오스크
{
    // Presentation only: no additional WinForms controls or navigation changes.
    internal static class CinemaChrome
    {
        private static readonly Color Accent = Color.FromArgb(193, 38, 57);
        private static readonly Color Muted = Color.FromArgb(173, 181, 199);
        private static readonly Color Surface = Color.FromArgb(31, 34, 44);
        private static readonly Color Background = Color.FromArgb(18, 19, 25);

        internal static void Attach(Form form, int step)
        {
            form.Paint += (_, e) => Draw(e.Graphics, step);
            form.Invalidate();
        }

        private static void Text(Graphics g, string value, Rectangle r, float size, Color color,
            bool bold = false, ContentAlignment alignment = ContentAlignment.MiddleLeft)
        {
            using var font = new Font("맑은 고딕", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter;
            if (alignment == ContentAlignment.MiddleCenter) flags |= TextFormatFlags.HorizontalCenter;
            TextRenderer.DrawText(g, value, font, r, color, flags);
        }

        private static void Fill(Graphics g, Color color, Rectangle r)
        {
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, r);
        }

        private static void Line(Graphics g, Color color, int x1, int y1, int x2, int y2)
        {
            using var pen = new Pen(color);
            g.DrawLine(pen, x1, y1, x2, y2);
        }

        private static void Draw(Graphics g, int step)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (step == 0)
            {
                Fill(g, Accent, new Rectangle(565, 165, 48, 5));
                Text(g, "PREMIUM MOVIE EXPERIENCE", new Rectangle(139, 178, 900, 30), 11, Muted, true, ContentAlignment.MiddleCenter);
                Text(g, "오늘의 영화, 여기서 시작하세요.", new Rectangle(139, 330, 900, 48), 19, Muted, false, ContentAlignment.MiddleCenter);
                Text(g, "영화 선택  ·  좌석 선택  ·  결제", new Rectangle(139, 555, 900, 35), 12, Muted, false, ContentAlignment.MiddleCenter);
                Line(g, Color.FromArgb(48, 52, 65), 48, 677, 1130, 677);
                Text(g, "SELF TICKETING  /  터치하여 예매를 시작하세요", new Rectangle(48, 686, 1082, 33), 10, Muted, false, ContentAlignment.MiddleCenter);
                return;
            }
            Fill(g, Accent, new Rectangle(36, 24, 6, 34));
            Text(g, "MOVIE CINEMA", new Rectangle(54, 20, 240, 42), 15, Color.White, true);
            string[] stages = { "01 영화", "02 일정", "03 좌석", "04 결제", "05 완료" };
            for (int i = 0; i < stages.Length; i++)
            {
                int x = 365 + i * 151;
                Color c = step == i + 1 ? Color.White : Muted;
                if (step == i + 1) Fill(g, Accent, new Rectangle(x, 19, 140, 43));
                Text(g, stages[i], new Rectangle(x, 19, 140, 43), 12, c, step == i + 1, ContentAlignment.MiddleCenter);
            }
            Line(g, Color.FromArgb(48, 52, 65), 36, 76, 1142, 76);
            if (step == 1)
            {
                Text(g, "상영 영화 선택", new Rectangle(66, 82, 900, 38), 19, Color.White, true);
                foreach (int x in new[] { 66, 436, 806 }) Fill(g, Surface, new Rectangle(x, 122, 306, 518));
            }
            else if (step == 2)
            {
                Text(g, "관람 날짜와 상영시간을 선택하세요", new Rectangle(76, 89, 1026, 43), 18, Color.White, true, ContentAlignment.MiddleCenter);
                Fill(g, Surface, new Rectangle(150, 250, 408, 166));
                Fill(g, Surface, new Rectangle(620, 250, 408, 166));
            }
            else if (step == 3)
            {
                Fill(g, Surface, new Rectangle(790, 116, 334, 540));
                Text(g, "관람 인원", new Rectangle(815, 119, 280, 35), 13, Muted, true);
                Fill(g, Color.FromArgb(108, 117, 137), new Rectangle(100, 269, 570, 5));
                Text(g, "S C R E E N", new Rectangle(100, 277, 570, 34), 12, Muted, true, ContentAlignment.MiddleCenter);
                Fill(g, Surface, new Rectangle(64, 610, 20, 20));
                Text(g, "선택 가능", new Rectangle(91, 605, 125, 30), 11, Muted);
                Fill(g, Accent, new Rectangle(230, 610, 20, 20));
                Text(g, "선택 완료", new Rectangle(257, 605, 125, 30), 11, Muted);
                Line(g, Color.FromArgb(68, 73, 86), 815, 305, 1096, 305);
            }
            else if (step == 4)
            {
                Fill(g, Surface, new Rectangle(64, 159, 680, 450));
                Fill(g, Surface, new Rectangle(781, 159, 343, 450));
                foreach (int y in new[] { 244, 311, 378, 445 }) Line(g, Color.FromArgb(65, 70, 84), 88, y, 715, y);
                Line(g, Color.FromArgb(65, 70, 84), 805, 314, 1090, 314);
            }
            else if (step == 5)
            {
                Text(g, "예매가 완료되었습니다", new Rectangle(129, 89, 920, 48), 21, Color.White, true, ContentAlignment.MiddleCenter);
                Text(g, "즐거운 영화 관람 되세요", new Rectangle(129, 580, 920, 32), 12, Muted, false, ContentAlignment.MiddleCenter);
            }
        }

        internal static void TicketPaint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(160, 153, 145), 1.5f);
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            g.DrawLine(pen, 646, 84, 646, 420);
            using var cutout = new SolidBrush(Background);
            g.FillEllipse(cutout, 634, 418, 24, 24);
            g.FillEllipse(cutout, -12, 64, 24, 24);
            g.FillEllipse(cutout, 908, 64, 24, 24);
        }
    }
}
