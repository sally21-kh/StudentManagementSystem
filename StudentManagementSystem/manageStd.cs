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
using System.IO;

namespace StudentManagementSystem
{
    public partial class manageStd : Form
    {
        public manageStd()
        {
            InitializeComponent();
            LoadData();
        }
        public event EventHandler DataChange;
        string con = "Data Source=SALLYKHEIR\\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True";
        public void LoadData()
        {
            using (SqlConnection connection = new SqlConnection(con))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM schooltab", connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView2.DataSource = null;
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

        private void pictureBox_student_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            textBox_firstname.Clear();
            textBox_lastname.Clear();
            textBox_address.Clear();
            textBox_phone.Clear();
            pictureBox_student.Image = null;
            textBox_id.Clear();

            // Uncheck radio buttons
            radioButton_male.Checked = false;
            radioButton_female.Checked = false;
        }



        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox_id.Text = dataGridView2.CurrentRow.Cells[0].Value.ToString();
            textBox_firstname.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
            textBox_lastname.Text = dataGridView2.CurrentRow.Cells[2].Value.ToString();
            textBox_phone.Text = dataGridView2.CurrentRow.Cells[3].Value.ToString();
            textBox_address.Text = dataGridView2.CurrentRow.Cells[4].Value.ToString();
            dateTimePicker1.Value = (DateTime)dataGridView2.CurrentRow.Cells[5].Value;
            string gender = dataGridView2.CurrentRow.Cells[6].Value.ToString().Trim().ToLower();
            if (gender == "male")
            {
                radioButton_male.Checked = true;
            }
            else if (gender == "female")
            {
                radioButton_female.Checked = true;
            }

            byte[] img = (byte[])dataGridView2.CurrentRow.Cells[7].Value;
            MemoryStream ms = new MemoryStream(img);
            pictureBox_student.Image = Image.FromStream(ms);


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

        private void button_search_Click(object sender, EventArgs e)
        {
            string searchName = textBox_search.Text.Trim();

            if (string.IsNullOrEmpty(searchName))
            {
                MessageBox.Show(" you have to enter a student name !");
                return;
            }

            using (SqlConnection connection = new SqlConnection(con))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT * FROM schooltab WHERE FirstName LIKE @FirstName";

                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    da.SelectCommand.Parameters.AddWithValue("@FirstName", "%" + searchName + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView2.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("student not found it !");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex.Message);
                }

            }
        }

        private bool UpdateStudent(int id, string fname, string lname, DateTime bdate, string gender,
                           string phone, string address, byte[] img)
        {
            try
            {
                string conString = @"Data Source=SALLYKHEIR\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True";
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = @"UPDATE schooltab 
                             SET FirstName = @FirstName, 
                                 LastName = @LastName, 
                                 Birthdate = @Birthdate, 
                                 Gender = @Gender, 
                                 Phone = @Phone, 
                                 Address = @Address, 
                                 Photo = @Photo 
                             WHERE StudentId = @StudentId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FirstName", fname);
                        cmd.Parameters.AddWithValue("@LastName", lname);
                        cmd.Parameters.AddWithValue("@Birthdate", bdate);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@Phone", phone);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.Add("@Photo", SqlDbType.VarBinary).Value = img;
                        cmd.Parameters.AddWithValue("@StudentId", id);  // Add the missing ID

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                    }
                }

                LoadData(); // This should be outside the catch block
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
                string.IsNullOrWhiteSpace(textBox_id.Text) ||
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

        private void button_update_Click(object sender, EventArgs e)
        {

            // Step 1: Validate input fields
            if (!VerifyAllFields())
            {
                return; // Stop if validation fails
            }

            // Step 2: Parse ID
            if (!int.TryParse(textBox_id.Text, out int id))
            {
                MessageBox.Show("Invalid ID format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Step 3: Gather values from form
            string fname = textBox_firstname.Text.Trim();
            string lname = textBox_lastname.Text.Trim();
            string phone = textBox_phone.Text.Trim();
            string address = textBox_address.Text.Trim();
            DateTime bdate = dateTimePicker1.Value;
            string gender = radioButton_male.Checked ? "Male" : "Female";

            // Step 4: Convert image to byte array
            byte[] img;
            using (MemoryStream ms = new MemoryStream())
            {
                pictureBox_student.Image.Save(ms, pictureBox_student.Image.RawFormat);
                img = ms.ToArray();
            }

            // Step 5: Call the update method
            bool success = UpdateStudent(id, fname, lname, bdate, gender, phone, address, img);

            if (success)
            {
           
                MessageBox.Show("Student updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DataChange?.Invoke(this, EventArgs.Empty);

            }
            else
            {
                MessageBox.Show("Failed to update student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return;



            }
        }
        private bool DeleteStudent(int studentId)
        {
            try
            {
                string conString = @"Data Source=SALLYKHEIR\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True";
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query = "DELETE FROM schooltab WHERE StudentId = @StudentId";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentId", studentId);

                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        con.Close();

                        return rowsAffected > 0;
                    }
                }
                LoadData(); // This should be outside the catch block
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null || dataGridView2.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("Please select a student to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get student ID from selected row (assuming it's in column 0)
            int studentId;
            if (!int.TryParse(dataGridView2.CurrentRow.Cells[0].Value.ToString(), out studentId))
            {
                MessageBox.Show("Invalid Student ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Confirm deletion
            DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                bool success = DeleteStudent(studentId);

                if (success)
                {
                    LoadData();
                    MessageBox.Show("Student deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DataChange?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("Failed to delete student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void manageStd_Activated(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}