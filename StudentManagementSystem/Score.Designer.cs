namespace StudentManagementSystem
{
    partial class Score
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label6 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            dataGridView_score = new DataGridView();
            dataGridView_student = new DataGridView();
            panel3 = new Panel();
            label5 = new Label();
            button_add = new Button();
            button_clear = new Button();
            comboBox_select = new ComboBox();
            textBox_description = new TextBox();
            label4 = new Label();
            label3 = new Label();
            textBox_score = new TextBox();
            textBox_id = new TextBox();
            label1 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_score).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView_student).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 75, 150);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1364, 36);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(871, 11);
            label6.Name = "label6";
            label6.Size = new Size(104, 25);
            label6.TabIndex = 19;
            label6.Text = "Score List";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(350, 8);
            label2.Name = "label2";
            label2.Size = new Size(123, 25);
            label2.TabIndex = 18;
            label2.Text = "Student List";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 75, 150);
            panel2.Controls.Add(dataGridView_score);
            panel2.Controls.Add(dataGridView_student);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 36);
            panel2.Name = "panel2";
            panel2.Size = new Size(1364, 625);
            panel2.TabIndex = 1;
            // 
            // dataGridView_score
            // 
            dataGridView_score.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            dataGridView_score.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView_score.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView_score.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.ControlLight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView_score.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView_score.Location = new Point(702, 0);
            dataGridView_score.Name = "dataGridView_score";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView_score.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView_score.RowTemplate.Height = 70;
            dataGridView_score.Size = new Size(662, 381);
            dataGridView_score.TabIndex = 1;
            dataGridView_score.CellContentClick += dataGridView_score_CellContentClick;
            // 
            // dataGridView_student
            // 
            dataGridView_student.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            dataGridView_student.BackgroundColor = SystemColors.Control;
            dataGridView_student.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.ControlLight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dataGridView_student.DefaultCellStyle = dataGridViewCellStyle4;
            dataGridView_student.Location = new Point(25, 0);
            dataGridView_student.Name = "dataGridView_student";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Control;
            dataGridViewCellStyle5.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dataGridView_student.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGridView_student.RowTemplate.Height = 70;
            dataGridView_student.Size = new Size(671, 381);
            dataGridView_student.TabIndex = 0;
            dataGridView_student.CellContentClick += dataGridView_student_CellContentClick;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Control;
            panel3.Controls.Add(label5);
            panel3.Controls.Add(button_add);
            panel3.Controls.Add(button_clear);
            panel3.Controls.Add(comboBox_select);
            panel3.Controls.Add(textBox_description);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(textBox_score);
            panel3.Controls.Add(textBox_id);
            panel3.Controls.Add(label1);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 423);
            panel3.Name = "panel3";
            panel3.Size = new Size(1364, 238);
            panel3.TabIndex = 2;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(532, 69);
            label5.Name = "label5";
            label5.Size = new Size(120, 19);
            label5.TabIndex = 31;
            label5.Text = "Select Course :";
            // 
            // button_add
            // 
            button_add.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_add.BackColor = Color.MidnightBlue;
            button_add.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_add.ForeColor = Color.White;
            button_add.Location = new Point(1253, 202);
            button_add.Name = "button_add";
            button_add.Size = new Size(86, 33);
            button_add.TabIndex = 29;
            button_add.Text = "Add";
            button_add.UseVisualStyleBackColor = false;
            button_add.Click += button_add_Click;
            // 
            // button_clear
            // 
            button_clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_clear.BackColor = Color.MidnightBlue;
            button_clear.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_clear.ForeColor = Color.White;
            button_clear.Location = new Point(1147, 202);
            button_clear.Name = "button_clear";
            button_clear.Size = new Size(86, 33);
            button_clear.TabIndex = 28;
            button_clear.Text = "clear";
            button_clear.UseVisualStyleBackColor = false;
            button_clear.Click += button_clear_Click;
            // 
            // comboBox_select
            // 
            comboBox_select.Anchor = AnchorStyles.None;
            comboBox_select.FormattingEnabled = true;
            comboBox_select.Location = new Point(670, 69);
            comboBox_select.Name = "comboBox_select";
            comboBox_select.Size = new Size(209, 29);
            comboBox_select.TabIndex = 27;
            // 
            // textBox_description
            // 
            textBox_description.Anchor = AnchorStyles.None;
            textBox_description.Location = new Point(670, 154);
            textBox_description.Multiline = true;
            textBox_description.Name = "textBox_description";
            textBox_description.Size = new Size(305, 47);
            textBox_description.TabIndex = 26;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(532, 171);
            label4.Name = "label4";
            label4.Size = new Size(106, 19);
            label4.TabIndex = 25;
            label4.Text = "Description  :";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(532, 112);
            label3.Name = "label3";
            label3.Size = new Size(60, 19);
            label3.TabIndex = 24;
            label3.Text = "Score :";
            // 
            // textBox_score
            // 
            textBox_score.Anchor = AnchorStyles.None;
            textBox_score.Location = new Point(670, 112);
            textBox_score.Name = "textBox_score";
            textBox_score.Size = new Size(100, 27);
            textBox_score.TabIndex = 23;
            // 
            // textBox_id
            // 
            textBox_id.Anchor = AnchorStyles.None;
            textBox_id.Location = new Point(670, 22);
            textBox_id.Name = "textBox_id";
            textBox_id.Size = new Size(100, 27);
            textBox_id.TabIndex = 22;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(532, 22);
            label1.Name = "label1";
            label1.Size = new Size(93, 19);
            label1.TabIndex = 19;
            label1.Text = "Student Id :";
            // 
            // Score
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1364, 661);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Score";
            Text = "Score";
            Load += Score_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView_score).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView_student).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private DataGridView dataGridView_student;
        private Panel panel3;
        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox textBox_score;
        private TextBox textBox_id;
        private ComboBox comboBox_select;
        private TextBox textBox_description;
        private Label label4;
        private Button button_clear;
        private Button button_add;
        private Label label5;
        private DataGridView dataGridView_score;
        private Label label6;
    }
}