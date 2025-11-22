using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;

namespace StudentManagementSystem
{
    public partial class PrintCourse : Form
    {
        public PrintCourse()
        {
            InitializeComponent();
            LoadData();
        }
        PrintDocument printDocument = new PrintDocument();
        Bitmap bitmap;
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





        private void button1_Click(object sender, EventArgs e)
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
            string title = "Liste des matiere";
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

        private void button_main_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

