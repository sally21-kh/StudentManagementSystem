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
    public partial class manageScore : Form
    {
        public manageScore()
        {
            InitializeComponent();
            LoadDatascore();
            LoadCourses();
        }
        private void manageScore_Load(object sender, EventArgs e)
        {
           
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        string con = "Data Source=SALLYKHEIR\\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True";
        public event EventHandler DataChange;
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
                    comboBox_select.ValueMember = "CourseName";     // la vraie valeur (id)
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur de chargement des cours : " + ex.Message);
                }
            }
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

                    dataGridView1.DataSource = dt;

                    // No image column anymore, so remove that part
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Remplir StudentId
                if (row.Cells["StudentId"] != null && row.Cells["StudentId"].Value != null)
                    textBox_id.Text = row.Cells["StudentId"].Value.ToString();

                // Remplir CourseName dans le ComboBox
                if (row.Cells["CourseName"] != null && row.Cells["CourseName"].Value != null)
                {
                    string course = row.Cells["CourseName"].Value.ToString().Trim();
                    int index = comboBox_select.FindStringExact(course);
                    if (index >= 0)
                        comboBox_select.SelectedIndex = index;
                    else
                        comboBox_select.Text = course;
                }

                // ✅ Remplir Score
                if (row.Cells["Score"] != null && row.Cells["Score"].Value != null)
                    textBox_score.Text = row.Cells["Score"].Value.ToString();

                // ✅ Remplir Description
                if (row.Cells["Description"] != null && row.Cells["Description"].Value != null)
                    textBox_description.Text = row.Cells["Description"].Value.ToString();
            }
        }



        private void button_clear_Click(object sender, EventArgs e)
        {

            textBox_id.Clear();
            textBox_description.Clear();
            textBox_score.Clear();
        }
        private bool UpdateStudentCourse(int studentId, string courseName, float score, string description)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(con))
                {
                    string query = @"UPDATE scoretab
                             SET Score = @score, 
                                 Description = @desc 
                             WHERE StudentId = @studentId AND CourseName = @courseName";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@score", score);
                        cmd.Parameters.AddWithValue("@desc", description);
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@courseName", courseName);

                        connection.Open();
                        int affectedRows = cmd.ExecuteNonQuery();
                        connection.Close();

                        return affectedRows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la mise à jour : " + ex.Message);
                return false;
            }
        }


        private bool VerifyStudentCourseFields()
        {
            if (string.IsNullOrWhiteSpace(textBox_id.Text) ||
                comboBox_select.SelectedItem == null ||
                string.IsNullOrWhiteSpace(textBox_score.Text) ||
                string.IsNullOrWhiteSpace(textBox_description.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(textBox_id.Text, out _) ||
                !float.TryParse(textBox_score.Text, out _))
            {
                MessageBox.Show("L'ID doit être un entier et la note doit être un nombre réel.", "Erreur de format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void button_update_Click(object sender, EventArgs e)
        {
            if (!VerifyStudentCourseFields())
                return;

            int studentId = int.Parse(textBox_id.Text);
            string courseName = comboBox_select.SelectedValue.ToString(); // 👈 CORRECT ICI
            float score = float.Parse(textBox_score.Text);
            string description = textBox_description.Text.Trim();

            // Debug facultatif
            MessageBox.Show($"ID: {studentId}\nCourse: {courseName}\nScore: {score}\nDescription: {description}", "Debug");

            bool success = UpdateStudentCourse(studentId, courseName, score, description);

            if (success)
            {
                MessageBox.Show("Note mise à jour avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                button_clear_Click(null, null); // Réinitialiser les champs
                LoadDatascore(); // Recharger les données si tu as une méthode pour ça
                DataChange?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show("Échec de la mise à jour. Vérifiez que l'étudiant est bien inscrit à ce cours.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool DeleteStudentCourse(int studentId, string courseName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(con))
                {
                    string query = "DELETE FROM scoretab WHERE StudentId = @studentId AND CourseName = @courseName";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@courseName", courseName.Trim()); // <- Trim ici pour éviter les espaces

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
            // Vérification des champs
            if (string.IsNullOrWhiteSpace(textBox_id.Text) || string.IsNullOrWhiteSpace(comboBox_select.Text))
            {
                MessageBox.Show("Veuillez sélectionner un étudiant et un cours à supprimer.", "Avertissement", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox_id.Text, out int studentId))
            {
                MessageBox.Show("ID étudiant invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string courseName = comboBox_select.Text.Trim();

            // DEBUG : voir les valeurs utilisées
            MessageBox.Show($"DEBUG : Tentative de suppression\nStudentId = {studentId}\nCourseName = '{courseName}'");

            // Confirmation
            DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cette note ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                bool success = DeleteStudentCourse(studentId, courseName);

                if (success)
                {
                    MessageBox.Show("Note supprimée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDatascore(); // Recharger le DataGridView
                    button_clear_Click(null, null); // Réinitialiser les champs
                    DataChange?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    MessageBox.Show("La suppression a échoué.\nVérifiez que la combinaison Étudiant/Cours existe bien.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private void button_search_Click(object sender, EventArgs e)
        {
            string studentIdInput = textBox_search.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentIdInput))
            {
                MessageBox.Show("Vous devez entrer l'ID de l'étudiant !", "Recherche", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(studentIdInput, out int studentId))
            {
                MessageBox.Show("L'ID de l'étudiant doit être un nombre entier !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(con))
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT StudentId, CourseName, Score, Description
                FROM scoretab
                WHERE StudentId = @studentId";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Aucune note trouvée pour cet étudiant !", "Résultat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        textBox_search.Clear(); // Facultatif
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la recherche : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }

}



    



    








