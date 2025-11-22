using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentManagementSystem
{


    public partial class Form1 : Form
    {
        private RegisterForm form1;
        private manageStd man;
        private Print p;
        private course c;
        managecourse m;
        PrintCourse print;
        private Score score;
        private manageScore maan;
        private PrintScore sp;
       
        
        public Form1()
        {
            InitializeComponent();
            customizeDesign();
            form1 = new RegisterForm();
            man = new manageStd();
            p = new Print();
            c = new course();
            m = new managecourse();
            print = new PrintCourse();
            score = new Score();
            maan = new manageScore();
            sp = new PrintScore();
            
            form1.DataChange += (s, e) =>
            {
                man.LoadData();
                p.LoadData();
                score.LoadDatastd();
                UpdateStudentStatistics();


            };

            man.DataChange += (s, e) =>
            {
                form1.LoadData();
                p.LoadData();
                score.LoadDatastd();
                UpdateStudentStatistics();


            };
            c.DataChange += (s, e) =>
            {
                m.LoadData();
                print.LoadData();
                maan.LoadCourses();
                score.LoadCourses();
            };

            m.DataChange += (s, e) =>
            {
                c.LoadData();
                print.LoadData();
                maan.LoadCourses();
                score.LoadCourses();
            };
            score.DataChange += (s, e) =>
            {
                maan.LoadDatascore();
                sp.LoadDatascore();
            };
            maan.DataChange += (s, e) =>
            {
                score.LoadDatascore();
                sp.LoadDatascore();
            };


        }
        private void PrepareForm(Form f)
        {
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            panel_cover.Controls.Add(f);
            f.BringToFront();  // ← هذا السطر الجديد المهم
        }
        private Form activeForm = null; // لتتبع الفورم الظاهر حالياً

        private void ShowForm(Form f)
        {
            // إخفاء الفورم الحالي إذا موجود
            if (activeForm != null)
                activeForm.Hide();

            activeForm = f;
            f.Show();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateStudentStatistics();

        }

        private void panel_logo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            showSubmenu(panel_scoreSubmenu);
        }
        private void customizeDesign()
        {
            panel_stdsubmenu.Visible = false;
            panel_courseSubmenu.Visible = false;
            panel_scoreSubmenu.Visible = false;
        }
        private void hideSubmenu()
        {
            if (panel_stdsubmenu.Visible == true)
                panel_stdsubmenu.Visible = false;

            if (panel_courseSubmenu.Visible == true)
                panel_courseSubmenu.Visible = false;

            if (panel_scoreSubmenu.Visible == true)
                panel_scoreSubmenu.Visible = false;
        }
        private void showSubmenu(Panel submenu)
        {
            if (submenu.Visible == false)
            {
                hideSubmenu();
                submenu.Visible = true;
            }
            else
            {
                submenu.Visible = false;
            }
        }

        private void button_std_Click(object sender, EventArgs e)
        {

            showSubmenu(panel_stdsubmenu);
        }

        private void button_registration_Click(object sender, EventArgs e)
        {
            //RegisterForm form1 = new RegisterForm();
            // form1.Show();
            // this.Hide();
            PrepareForm(form1);
            ShowForm(form1);
            hideSubmenu();
            form1.FormClosed += (s, args) => UpdateStudentStatistics();
        }

        private void button_manageStd_Click(object sender, EventArgs e)
        {
            /* manageStd man = new manageStd();
              man.Show();
              this.Hide();
             */
            PrepareForm(man);
            ShowForm(man);
            hideSubmenu();

        }



        private void button_stdPrint_Click(object sender, EventArgs e)
        {
            // Print p = new Print();
            //p.Show();
            //this.Hide();

            PrepareForm(p);
            ShowForm(p);
            hideSubmenu();
        }

        private void button_course_Click(object sender, EventArgs e)
        {
            showSubmenu(panel_courseSubmenu);
        }

        private void button_newCourse_Click(object sender, EventArgs e)
        {
            //    course c = new course();
            //  c.Show();
            //this.Hide();

            PrepareForm(c);
            ShowForm(c);
            hideSubmenu();
        }

        private void button_manageCourse_Click(object sender, EventArgs e)
        {
            // managecourse m = new managecourse();
            //m.Show();
            //this.Hide();

            PrepareForm(m);
            ShowForm(m);
            hideSubmenu();
        }

        private void button_coursePrint_Click(object sender, EventArgs e)
        {
            //PrintCourse print = new PrintCourse();
            //  print.Show();
            //this.Hide();

            PrepareForm(print);
            ShowForm(print);
            hideSubmenu();
        }

        private void button_newScore_Click(object sender, EventArgs e)
        {
            //Score score = new Score();
            //score.Show();
            //this.Hide();
            PrepareForm(score);
            ShowForm(score);
            hideSubmenu();
        }

        private void button_manageScore_Click(object sender, EventArgs e)
        {

            PrepareForm(maan);
            ShowForm(maan);
            hideSubmenu();
        }

        private void button_scorePrint_Click(object sender, EventArgs e)
        {
            PrepareForm(sp);
            ShowForm(sp);

            hideSubmenu();
        }

        private void label3_Click(object sender, EventArgs e)//je veux pas
        {

        }

        private void label2_Click(object sender, EventArgs e)// je veux Pas
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button_exit_Click(object sender, EventArgs e)
        {
            login l = new login();
            this.Hide();
            l.Show();

        }
        private void UpdateStudentStatistics()
        {
            using (SqlConnection con = new SqlConnection("Data Source=SALLYKHEIR\\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True;Encrypt=True"))
            {
                con.Open();


                SqlCommand cmd_total = new SqlCommand("SELECT COUNT(*) FROM schooltab", con);
                int total = (int)cmd_total.ExecuteScalar();


                SqlCommand cmd_male = new SqlCommand("SELECT COUNT(*) FROM schooltab WHERE Gender = 'Male'", con);
                int male = (int)cmd_male.ExecuteScalar();


                SqlCommand cmd_female = new SqlCommand("SELECT COUNT(*) FROM schooltab WHERE Gender = 'Female'", con);
                int female = (int)cmd_female.ExecuteScalar();


                label_total.Text = $"Total: {total}";
                label_M.Text = $" Male: {male}";
                label_f.Text = $" Female: {female}";
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
           // PrepareForm(ff);
            //ShowForm(ff);
        }
    }
}