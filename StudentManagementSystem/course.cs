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
    public partial class course : Form
    {
        public course()
        {
            InitializeComponent();
            LoadData();
        }
        public event EventHandler DataChange;


        private void label1_Click(object sender, EventArgs e)
        {

        }
        string con = "Data Source=SALLYKHEIR\\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True";

        public void LoadData()
        {
            using (SqlConnection connection = new SqlConnection(con))
            {
                // 1. Préparer la requête
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM coursetab", connection);

                // 2. Charger les données dans un DataTable
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // 3. Lier au DataGridView
                dataGridView1.DataSource = dt;

                // 4. (Facultatif) Ajuster la hauteur des lignes


            }
        }

        private void button_clear_Click(object sender, EventArgs e)
        {
            textBox_coursename.Clear();
            textBox_description.Clear();
            textBox_hour.Clear();
        }

        private void button_add_Click_1(object sender, EventArgs e)
        {
            // 1. Vérifier les champs
            if (string.IsNullOrWhiteSpace(textBox_coursename.Text) ||
                string.IsNullOrWhiteSpace(textBox_hour.Text) ||
                string.IsNullOrWhiteSpace(textBox_description.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Champs vides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Vérifier que CourseHour est un entier
            if (!int.TryParse(textBox_hour.Text, out int courseHour))
            {
                MessageBox.Show("Le nombre d'heures doit être un entier.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string courseName = textBox_coursename.Text.Trim();
            string description = textBox_description.Text.Trim();

            // 3. Connexion SQL
            using (SqlConnection connection = new SqlConnection(con))
            {
                string query = "INSERT INTO coursetab (CourseName, CourseHour, Description) VALUES (@name, @hour, @desc)";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@name", courseName);
                    cmd.Parameters.AddWithValue("@hour", courseHour);
                    cmd.Parameters.AddWithValue("@desc", description);

                    try
                    {
                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        connection.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cours ajouté avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData(); // Recharger les données
                            DataChange?.Invoke(this, EventArgs.Empty);
                            button_clear_Click(null, null); // Nettoyer les champs
                        }
                        else
                        {
                            MessageBox.Show("Aucun cours ajouté.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur SQL : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

       

        private void textBox_coursename_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

