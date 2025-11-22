using Microsoft.VisualBasic.Logging;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class splash : Form
    {
        private System.Windows.Forms.Timer timer;
        private int progress = 0;
        private Label lblLoading;

        public splash()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            // Label أسفل الدائرة
            lblLoading = new Label();
            lblLoading.Text = "Loading...";
            lblLoading.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblLoading.ForeColor = Color.Gray;
            lblLoading.AutoSize = true;
            lblLoading.Location = new Point((this.ClientSize.Width - lblLoading.PreferredWidth) / 2, 300);
            this.Controls.Add(lblLoading);

            // Timer لتحريك الـ Loading
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 100 ;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            progress += 1;
            if (progress >= 100)
            {
                timer.Stop();
                this.Hide(); // اخفاء Splash

                // فتح الفورم login
                login loginForm = new login(); // تأكد أن لديك Form باسم Login
                loginForm.Show();
            }
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int size = 150;
            int x = (this.ClientSize.Width - size) / 2;
            int y = 100;
            Rectangle rect = new Rectangle(x, y, size, size);

            // خلفية الدائرة
            using (Pen backPen = new Pen(Color.LightGray, 15))
            {
                g.DrawEllipse(backPen, rect);
            }

            // الجزء المتحرك مع Gradient
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(rect, -90, (int)(progress * 3.6));
                using (Pen progressPen = new Pen(new LinearGradientBrush(rect, Color.DeepSkyBlue, Color.CornflowerBlue, LinearGradientMode.ForwardDiagonal), 15))
                {
                    progressPen.StartCap = LineCap.Round;
                    progressPen.EndCap = LineCap.Round;
                    g.DrawPath(progressPen, path);
                }
            }

            // كتابة النسبة داخل الدائرة
            string text = progress + "%";
            Font font = new Font("Segoe UI", 16, FontStyle.Bold);
            SizeF textSize = g.MeasureString(text, font);
            g.DrawString(text, font, Brushes.Black,
                this.ClientSize.Width / 2 - textSize.Width / 2,
                y + size / 2 - textSize.Height / 2);
        }
    }
}
