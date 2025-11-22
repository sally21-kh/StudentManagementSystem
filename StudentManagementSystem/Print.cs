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
    public partial class Print : Form
    {
        public Print()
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

        private void button_search_Click(object sender, EventArgs e)
        {
            string selectQuery;

            if (radioButton_all.Checked)
            {
                selectQuery = "SELECT * FROM schooltab";
            }
            else if (radioButton_male.Checked)
            {
                selectQuery = "SELECT * FROM schooltab WHERE Gender = 'Male'";
            }
            else // female
            {
                selectQuery = "SELECT * FROM schooltab WHERE Gender = 'Female'";
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(con))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(selectQuery, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView2.DataSource = dt;
                    dataGridView2.RowTemplate.Height = 80;
                    dataGridView2.AllowUserToAddRows = false;

                    // Afficher l’image correctement
                    if (dataGridView2.Columns["Photo"] is DataGridViewImageColumn imgCol)
                    {
                        imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
        }

        private void button_print_Click(object sender, EventArgs e)
        {
            // Create a bitmap of the DataGridView
            int height = dataGridView2.Height;
            dataGridView2.Height = dataGridView2.RowCount * dataGridView2.RowTemplate.Height * 2;

            bitmap = new Bitmap(dataGridView2.Width, dataGridView2.Height);
            dataGridView2.DrawToBitmap(bitmap, new Rectangle(0, 0, dataGridView2.Width, dataGridView2.Height));
            dataGridView2.Height = height;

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
            string title = "Liste des Étudiants";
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

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

