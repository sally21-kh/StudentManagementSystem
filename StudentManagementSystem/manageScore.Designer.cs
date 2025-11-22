namespace StudentManagementSystem
{
    partial class manageScore
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            textBox_search = new TextBox();
            button_search = new Button();
            label5 = new Label();
            comboBox_select = new ComboBox();
            textBox_description = new TextBox();
            label4 = new Label();
            label3 = new Label();
            textBox_score = new TextBox();
            textBox_id = new TextBox();
            label2 = new Label();
            button_delete = new Button();
            button_update = new Button();
            button_clear = new Button();
            panel3 = new Panel();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 75, 150);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1352, 41);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(602, 9);
            label1.Name = "label1";
            label1.Size = new Size(162, 25);
            label1.TabIndex = 0;
            label1.Text = "Manage Score";
            // 
            // panel2
            // 
            panel2.Controls.Add(textBox_search);
            panel2.Controls.Add(button_search);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(comboBox_select);
            panel2.Controls.Add(textBox_description);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(textBox_score);
            panel2.Controls.Add(textBox_id);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(button_delete);
            panel2.Controls.Add(button_update);
            panel2.Controls.Add(button_clear);
            panel2.Dock = DockStyle.Bottom;
            panel2.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel2.Location = new Point(0, 438);
            panel2.Name = "panel2";
            panel2.Size = new Size(1352, 208);
            panel2.TabIndex = 2;
            // 
            // textBox_search
            // 
            textBox_search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox_search.Location = new Point(1160, 3);
            textBox_search.Name = "textBox_search";
            textBox_search.Size = new Size(100, 22);
            textBox_search.TabIndex = 45;
            // 
            // button_search
            // 
            button_search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_search.BackColor = Color.MidnightBlue;
            button_search.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_search.ForeColor = Color.White;
            button_search.Location = new Point(1266, 3);
            button_search.Name = "button_search";
            button_search.Size = new Size(86, 33);
            button_search.TabIndex = 46;
            button_search.Text = "Search";
            button_search.UseVisualStyleBackColor = false;
            button_search.Click += button_search_Click;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(455, 62);
            label5.Name = "label5";
            label5.Size = new Size(120, 19);
            label5.TabIndex = 44;
            label5.Text = "Select Course :";
            // 
            // comboBox_select
            // 
            comboBox_select.Anchor = AnchorStyles.None;
            comboBox_select.FormattingEnabled = true;
            comboBox_select.Location = new Point(593, 62);
            comboBox_select.Name = "comboBox_select";
            comboBox_select.Size = new Size(209, 25);
            comboBox_select.TabIndex = 43;
            // 
            // textBox_description
            // 
            textBox_description.Anchor = AnchorStyles.None;
            textBox_description.Location = new Point(593, 147);
            textBox_description.Multiline = true;
            textBox_description.Name = "textBox_description";
            textBox_description.Size = new Size(305, 47);
            textBox_description.TabIndex = 42;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(455, 164);
            label4.Name = "label4";
            label4.Size = new Size(106, 19);
            label4.TabIndex = 41;
            label4.Text = "Description  :";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(455, 105);
            label3.Name = "label3";
            label3.Size = new Size(60, 19);
            label3.TabIndex = 40;
            label3.Text = "Score :";
            // 
            // textBox_score
            // 
            textBox_score.Anchor = AnchorStyles.None;
            textBox_score.Location = new Point(593, 105);
            textBox_score.Name = "textBox_score";
            textBox_score.Size = new Size(100, 22);
            textBox_score.TabIndex = 39;
            // 
            // textBox_id
            // 
            textBox_id.Anchor = AnchorStyles.None;
            textBox_id.Location = new Point(593, 15);
            textBox_id.Name = "textBox_id";
            textBox_id.Size = new Size(100, 22);
            textBox_id.TabIndex = 38;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(455, 15);
            label2.Name = "label2";
            label2.Size = new Size(93, 19);
            label2.TabIndex = 37;
            label2.Text = "Student Id :";
            // 
            // button_delete
            // 
            button_delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_delete.BackColor = Color.MidnightBlue;
            button_delete.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_delete.ForeColor = Color.White;
            button_delete.Location = new Point(1082, 175);
            button_delete.Name = "button_delete";
            button_delete.Size = new Size(86, 33);
            button_delete.TabIndex = 36;
            button_delete.Text = "Delete";
            button_delete.UseVisualStyleBackColor = false;
            button_delete.Click += button_delete_Click;
            // 
            // button_update
            // 
            button_update.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_update.BackColor = Color.MidnightBlue;
            button_update.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_update.ForeColor = Color.White;
            button_update.Location = new Point(1266, 175);
            button_update.Name = "button_update";
            button_update.Size = new Size(86, 33);
            button_update.TabIndex = 35;
            button_update.Text = "Update";
            button_update.UseVisualStyleBackColor = false;
            button_update.Click += button_update_Click;
            // 
            // button_clear
            // 
            button_clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_clear.BackColor = Color.MidnightBlue;
            button_clear.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_clear.ForeColor = Color.White;
            button_clear.Location = new Point(1174, 175);
            button_clear.Name = "button_clear";
            button_clear.Size = new Size(86, 33);
            button_clear.TabIndex = 34;
            button_clear.Text = "clear";
            button_clear.UseVisualStyleBackColor = false;
            button_clear.Click += button_clear_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(0, 75, 150);
            panel3.Controls.Add(dataGridView1);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 41);
            panel3.Name = "panel3";
            panel3.Size = new Size(1352, 397);
            panel3.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.None;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(224, 224, 224);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.Location = new Point(162, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.RowTemplate.Height = 70;
            dataGridView1.Size = new Size(1250, 385);
            dataGridView1.TabIndex = 0;
            // 
            // manageScore
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1352, 646);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "manageScore";
            Text = "manageScore";
            Load += manageScore_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Panel panel3;
        private DataGridView dataGridView1;
        private Button button_delete;
        private Button button_update;
        private Button button_clear;
        private Label label5;
        private ComboBox comboBox_select;
        private TextBox textBox_description;
        private Label label4;
        private Label label3;
        private TextBox textBox_score;
        private TextBox textBox_id;
        private Label label2;
        private TextBox textBox_search;
        private Button button_search;
    }
}