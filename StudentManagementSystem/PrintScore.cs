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
using System.Drawing.Printing;

namespace StudentManagementSystem
{
    public partial class PrintScore : Form
    {
        public PrintScore()
        {
            InitializeComponent();
            LoadDatascore();
        }
        string con = "Data Source=SALLYKHEIR\\MSSQLSERVER01;Initial Catalog=schoolmanagement;Integrated Security=True";
        PrintDocument printDocument = new PrintDocument();
        Bitmap bitmap;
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
        private void button2_Click(object sender, EventArgs e)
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
        private void button_print_Click_1(object sender, EventArgs e)
        {
            // Create a bitmap of the DataGridView
            int height = dataGridView1.Height;
            dataGridView1.Height = dataGridView1.RowCount * dataGridView1.RowTemplate.Height * 2;

            bitmap = new Bitmap(dataGridView1.Width, dataGridView1.Height);
            dataGridView1.DrawToBitmap(bitmap, new Rectangle(0, 0, dataGridView1.Width, dataGridView1.Height));
            dataGridView1.Height = height;

            PrintPreviewDialog printPreview = new PrintPreviewDialog();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);
            printPreview.Document = printDocument;
            printPreview.ShowDialog();
        }
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Définir une police pour le titre
            Font titleFont = new Font("Arial", 16, FontStyle.Bold);
            Font dateFont = new Font("Arial", 10);

            // Définir la position du titre (en haut, centré)
            string title = "Liste des Score";
            SizeF titleSize = e.Graphics.MeasureString(title, titleFont);
            float titleX = (e.PageBounds.Width - titleSize.Width) / 2;
            float titleY = 20; // 20 pixels du haut

            // Dessiner le titre
            e.Graphics.DrawString(title, titleFont, Brushes.Black, titleX, titleY);

            // Dessiner la date et l’heure en bas à droite
            string dateStr = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            SizeF dateSize = e.Graphics.MeasureString(dateStr, dateFont);
            float dateX = e.PageBounds.Width - dateSize.Width - 20; // 20 pixels du bord droit
            float dateY = e.PageBounds.Height - dateSize.Height - 20; // 20 pixels du bas

            e.Graphics.DrawString(dateStr, dateFont, Brushes.Black, dateX, dateY);

            // Dessiner l’image du DataGridView en dessous du titre
            int offsetY = (int)(titleY + titleSize.Height + 10); // 10 pixels de marge après le titre
            e.Graphics.DrawImage(bitmap, 0, offsetY);
        }



    }
}
