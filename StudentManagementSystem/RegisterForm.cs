using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            LoadData();
        }
        public event EventHandler DataChange;
        private void radioButton_male_CheckedChanged(object sender, EventArgs e) { }
        private void radioButton_female_CheckedChanged(object sender, EventArgs e) { }
        private void textBox_address_TextChanged(object sender, EventArgs e) { }
        private void pictureBox_student_Click(object sender, EventArgs e) { }
        private void RegisterForm_Load(object sender, EventArgs e) { }


        string con = "Data Source=SALLYKHEIR\\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True";

        public void LoadData()
        {
            using (SqlConnection connection = new SqlConnection(con))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM schooltab", connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView2.DataSource = dt;

                // تحويل عمود Photo إلى صورة في DataGridView فقط
                if (dataGridView2.Columns["Photo"] is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                }
                else
                {
                    DataGridViewImageColumn picCol = new DataGridViewImageColumn();
                    picCol.Name = "Photo";
                    picCol.HeaderText = "Photo";
                    picCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    picCol.DataPropertyName = "Photo";
                    dataGridView2.Columns.Remove("Photo");
                    dataGridView2.Columns.Add(picCol);
                }
            }
        }
        private void button_upload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();


            ofd.Filter = "Select Photo(*.jpg;*.png;*.gif)|*.jpg;*.png;*.gif";



            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pictureBox_student.Image = Image.FromFile(ofd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cannot load image: " + ex.Message);
                }
            }
        }


        private bool InsertStudent(
    string fname, string lname, DateTime bdate, string gender,
    string phone, string address, byte[] img)
        {
            try
            {
                string conString = @"Data Source=SALLYKHEIR\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True";
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = "INSERT INTO schooltab (FirstName, LastName, Birthdate, Gender, Phone, Address, Photo) " +
                                   "VALUES (@FirstName, @LastName, @Birthdate, @Gender, @Phone, @Address, @Photo)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FirstName", fname);
                        cmd.Parameters.AddWithValue("@LastName", lname);
                        cmd.Parameters.AddWithValue("@Birthdate", bdate);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = img;

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
                LoadData();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }

        }
        private bool VerifyAllFields()
        {
            if (string.IsNullOrWhiteSpace(textBox_firstname.Text) ||
                string.IsNullOrWhiteSpace(textBox_lastname.Text) ||
                string.IsNullOrWhiteSpace(textBox_phone.Text) ||
                string.IsNullOrWhiteSpace(textBox_address.Text) ||
                (radioButton_male.Checked == false && radioButton_female.Checked == false) ||
                pictureBox_student.Image == null)
            {
                MessageBox.Show("Please fill in all fields and select a photo.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // عمر الطالب
            int age = DateTime.Now.Year - dateTimePicker1.Value.Year;
            if (age < 10 || age > 100)
            {
                MessageBox.Show("Student age must be between 10 and 100.", "Invalid Age", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!VerifyAllFields()) return; // إذا هناك خطأ يرجع فوراً

            string fname = textBox_firstname.Text;
            string lname = textBox_lastname.Text;
            DateTime bdate = dateTimePicker1.Value;
            string phone = textBox_phone.Text;
            string address = textBox_address.Text;
            string gender = radioButton_male.Checked ? "Male" : "Female";

            MemoryStream ms = new MemoryStream();
            pictureBox_student.Image.Save(ms, pictureBox_student.Image.RawFormat);
            byte[] img = ms.ToArray();

            if (InsertStudent(fname, lname, bdate, gender, phone, address, img))
            {
                MessageBox.Show("New student added successfully!", "Add Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DataChange?.Invoke(this, EventArgs.Empty);
            }
            LoadData();
        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            textBox_firstname.Clear();
            textBox_lastname.Clear();
            textBox_address.Clear();
            textBox_phone.Clear();
            pictureBox_student.Image = null;

            // Uncheck radio buttons
            radioButton_male.Checked = false;
            radioButton_female.Checked = false;
        }



        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void RegisterForm_Activated(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
