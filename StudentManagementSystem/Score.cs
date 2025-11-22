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
    public partial class Score : Form
    {
        public Score()
        {
            InitializeComponent();
        }
        string con = "Data Source=SALLYKHEIR\\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True";
        public event EventHandler DataChange;
        private void Score_Load(object sender, EventArgs e)
        {
            LoadCourses();
            LoadDatastd();
            LoadDatascore();
        }
        public void LoadCourses()
        {
            //string con = "Data Source=SALLYKHEIR\\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(con))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT CourseId, CourseName FROM coursetab";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    comboBox_select.DataSource = dt;
                    comboBox_select.DisplayMember = "CourseName"; // ce que l'utilisateur voit
                    comboBox_select.ValueMember = "CourseId";     // la vraie valeur (id)
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur de chargement des cours : " + ex.Message);
                }
            }
        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            textBox_id.Clear();
            textBox_description.Clear();
            textBox_score.Clear();


        }
        public void LoadDatastd()
        {
            using (SqlConnection connection = new SqlConnection(con))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM schooltab", connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView_student.DataSource = dt;

                // تحويل عمود Photo إلى صورة في DataGridView فقط
                if (dataGridView_student.Columns["Photo"] is DataGridViewImageColumn imgCol)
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
                    dataGridView_student.Columns.Remove("Photo");
                    dataGridView_student.Columns.Add(picCol);
                }
            }
        }

       

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public void LoadDatascore()
        {
            using (SqlConnection connection = new SqlConnection(con))
            {
                try
                {
                    string query = "SELECT * FROM scoretab"; // Replace with your actual table name
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView_score.DataSource = dt;

                    // No image column anymore, so remove that part
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }

        }



        private void button_add_Click(object sender, EventArgs e)
        {
            // Vérification des champs
            if (string.IsNullOrWhiteSpace(textBox_id.Text) ||
                comboBox_select.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(textBox_score.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires.");
                return;
            }

            if (!float.TryParse(textBox_score.Text, out float score))
            {
                MessageBox.Show("Score doit être un nombre décimal (float).");
                return;
            }

            int studentId = Convert.ToInt32(textBox_id.Text);
            string courseName = comboBox_select.Text;

            string description = textBox_description.Text;

            using (SqlConnection connection = new SqlConnection(con))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO scoretab (StudentId, CourseName, Score, Description) " +
                                   "VALUES (@StudentId, @CourseName, @Score, @Description)";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@StudentId", studentId);
                    cmd.Parameters.AddWithValue("@CourseName", courseName);
                    cmd.Parameters.AddWithValue("@Score", score);
                    cmd.Parameters.AddWithValue("@Description", description);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Score ajouté avec succès.");
                    DataChange?.Invoke(this, EventArgs.Empty);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l’ajout du score : " + ex.Message);
                }
            }

            LoadDatastd();
            LoadDatascore();
        }

        private void dataGridView_student_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0) // pour ignorer l’en-tête
            {
                DataGridViewRow row = dataGridView_student.Rows[e.RowIndex];

                // Suppose que la colonne est "StudentId"
                textBox_id.Text = row.Cells["StudentId"].Value.ToString();
            }
        }

        private void dataGridView_score_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}


