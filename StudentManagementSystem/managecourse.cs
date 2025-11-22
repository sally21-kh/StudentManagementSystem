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
    public partial class managecourse : Form
    {
        public managecourse()
        {
            InitializeComponent();
            LoadData();
        }
        public event EventHandler DataChange;
        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void managecourse_Load(object sender, EventArgs e)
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
            textBox_id.Clear();
        }

       

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            // S'assurer qu'une ligne est bien sélectionnée
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox_id.Text = row.Cells["CourseId"].Value.ToString();
                textBox_coursename.Text = row.Cells["CourseName"].Value.ToString();
                textBox_hour.Text = row.Cells["CourseHour"].Value.ToString();
                textBox_description.Text = row.Cells["Description"].Value.ToString();
            }
        }

        private bool UpdateCourse(int id, string name, int hours, string description)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(con))
                {
                    string query = @"UPDATE coursetab 
                             SET CourseName = @name, 
                                 CourseHour = @hours, 
                                 Description = @desc 
                             WHERE CourseId = @id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@hours", hours);
                        cmd.Parameters.AddWithValue("@desc", description);
                        cmd.Parameters.AddWithValue("@id", id);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                        connection.Close();
                    }
                }

                LoadData(); // Recharger le DataGridView
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la mise à jour : " + ex.Message);
                return false;
            }
        }
        private bool VerifyCourseFields()
        {
            if (string.IsNullOrWhiteSpace(textBox_id.Text) ||
                string.IsNullOrWhiteSpace(textBox_coursename.Text) ||
                string.IsNullOrWhiteSpace(textBox_hour.Text) ||
                string.IsNullOrWhiteSpace(textBox_description.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(textBox_hour.Text, out _))
            {
                MessageBox.Show("Le nombre d'heures doit être un entier.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private void button_update_Click_1(object sender, EventArgs e)
        {
            if (!VerifyCourseFields())
                return;

            if (!int.TryParse(textBox_id.Text, out int id))
            {
                MessageBox.Show("ID de cours invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = textBox_coursename.Text.Trim();
            string description = textBox_description.Text.Trim();
            int hours = int.Parse(textBox_hour.Text);

            bool success = UpdateCourse(id, name, hours, description);

            if (success)
            {
                MessageBox.Show("Cours mis à jour avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DataChange?.Invoke(this, EventArgs.Empty);
                button_clear_Click(null, null); // Efface les champs
            }
            else
            {
                MessageBox.Show("La mise à jour du cours a échoué.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox_id.Text = row.Cells["CourseId"].Value.ToString();
                textBox_coursename.Text = row.Cells["CourseName"].Value.ToString();
                textBox_hour.Text = row.Cells["CourseHour"].Value.ToString();
                textBox_description.Text = row.Cells["Description"].Value.ToString();
            }
        }
        private bool DeleteCourse(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(con))
                {
                    string query = "DELETE FROM coursetab WHERE CourseId = @id";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        connection.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        connection.Close();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression : " + ex.Message);
                return false;
            }
        }



        private void button_delete_Click(object sender, EventArgs e)
        {
            // Vérifier que l’ID est sélectionné
            if (string.IsNullOrWhiteSpace(textBox_id.Text) || !int.TryParse(textBox_id.Text, out int id))
            {
                MessageBox.Show("Veuillez sélectionner un cours à supprimer.", "Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirmer la suppression
            DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce cours ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                bool success = DeleteCourse(id);

                if (success)
                {
                    MessageBox.Show("Cours supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData(); // Recharger les données
                    DataChange?.Invoke(this, EventArgs.Empty);
                    button_clear_Click(null, null); // Vider les champs
                }
                else
                {
                    MessageBox.Show("La suppression a échoué.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void button_search_Click(object sender, EventArgs e)
        {
            string searchCourse = textBox_search.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchCourse))
            {
                MessageBox.Show("You must enter a course name!", "Search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(con))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT * FROM coursetab WHERE CourseName LIKE @name";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@name", "%" + searchCourse + "%");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No course found!", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while searching: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}



