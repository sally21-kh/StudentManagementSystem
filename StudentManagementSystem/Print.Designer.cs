namespace StudentManagementSystem
{
    partial class Print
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
            label_gender = new Label();
            radioButton_female = new RadioButton();
            radioButton_male = new RadioButton();
            radioButton_all = new RadioButton();
            panel2 = new Panel();
            button_print = new Button();
            panel3 = new Panel();
            dataGridView2 = new DataGridView();
            button_search = new Button();
            comboBox_class = new ComboBox();
            label2 = new Label();
            panel4 = new Panel();
            label3 = new Label();
            panel1 = new Panel();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel4.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label_gender
            // 
            label_gender.Anchor = AnchorStyles.None;
            label_gender.AutoSize = true;
            label_gender.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label_gender.ForeColor = Color.Navy;
            label_gender.Location = new Point(487, 124);
            label_gender.Name = "label_gender";
            label_gender.Size = new Size(76, 19);
            label_gender.TabIndex = 11;
            label_gender.Text = "Gender :";
            // 
            // radioButton_female
            // 
            radioButton_female.Anchor = AnchorStyles.None;
            radioButton_female.AutoSize = true;
            radioButton_female.ForeColor = Color.Navy;
            radioButton_female.Location = new Point(642, 121);
            radioButton_female.Name = "radioButton_female";
            radioButton_female.Size = new Size(85, 25);
            radioButton_female.TabIndex = 13;
            radioButton_female.TabStop = true;
            radioButton_female.Text = "Female";
            radioButton_female.UseVisualStyleBackColor = true;
            // 
            // radioButton_male
            // 
            radioButton_male.Anchor = AnchorStyles.None;
            radioButton_male.AutoSize = true;
            radioButton_male.ForeColor = Color.Navy;
            radioButton_male.Location = new Point(569, 121);
            radioButton_male.Name = "radioButton_male";
            radioButton_male.Size = new Size(67, 25);
            radioButton_male.TabIndex = 12;
            radioButton_male.TabStop = true;
            radioButton_male.Text = "Male";
            radioButton_male.UseVisualStyleBackColor = true;
            // 
            // radioButton_all
            // 
            radioButton_all.Anchor = AnchorStyles.None;
            radioButton_all.AutoSize = true;
            radioButton_all.ForeColor = Color.Navy;
            radioButton_all.Location = new Point(733, 121);
            radioButton_all.Name = "radioButton_all";
            radioButton_all.Size = new Size(47, 25);
            radioButton_all.TabIndex = 14;
            radioButton_all.TabStop = true;
            radioButton_all.Text = "All";
            radioButton_all.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(button_print);
            panel2.Controls.Add(radioButton_all);
            panel2.Controls.Add(radioButton_male);
            panel2.Controls.Add(label_gender);
            panel2.Controls.Add(radioButton_female);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 384);
            panel2.Name = "panel2";
            panel2.Size = new Size(1370, 247);
            panel2.TabIndex = 15;
            // 
            // button_print
            // 
            button_print.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_print.BackColor = Color.MidnightBlue;
            button_print.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_print.ForeColor = Color.White;
            button_print.Location = new Point(1260, 195);
            button_print.Name = "button_print";
            button_print.Size = new Size(107, 40);
            button_print.TabIndex = 15;
            button_print.Text = "Print";
            button_print.UseVisualStyleBackColor = false;
            button_print.Click += button_print_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(0, 75, 150);
            panel3.Controls.Add(dataGridView2);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 79);
            panel3.Name = "panel3";
            panel3.Size = new Size(1370, 305);
            panel3.TabIndex = 16;
            panel3.Paint += panel3_Paint;
            // 
            // dataGridView2
            // 
            dataGridView2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView2.BackgroundColor = SystemColors.Control;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridView2.DefaultCellStyle = dataGridViewCellStyle1;
            dataGridView2.Location = new Point(0, 0);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowTemplate.Height = 80;
            dataGridView2.Size = new Size(1461, 299);
            dataGridView2.TabIndex = 0;
            // 
            // button_search
            // 
            button_search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_search.BackColor = Color.MidnightBlue;
            button_search.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_search.ForeColor = Color.White;
            button_search.Location = new Point(1260, 36);
            button_search.Name = "button_search";
            button_search.Size = new Size(107, 40);
            button_search.TabIndex = 16;
            button_search.Text = "Search";
            button_search.UseVisualStyleBackColor = false;
            button_search.Click += button_search_Click;
            // 
            // comboBox_class
            // 
            comboBox_class.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBox_class.FormattingEnabled = true;
            comboBox_class.Location = new Point(1133, 50);
            comboBox_class.Name = "comboBox_class";
            comboBox_class.Size = new Size(121, 29);
            comboBox_class.TabIndex = 16;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(1006, 54);
            label2.Name = "label2";
            label2.Size = new Size(106, 19);
            label2.TabIndex = 15;
            label2.Text = "Select Class :";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(0, 75, 150);
            panel4.Controls.Add(label3);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1370, 35);
            panel4.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(0, 71, 160);
            label3.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(626, 7);
            label3.Name = "label3";
            label3.Size = new Size(92, 28);
            label3.TabIndex = 0;
            label3.Text = "To Print";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(button_search);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(comboBox_class);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1370, 79);
            panel1.TabIndex = 0;
            // 
            // Print
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1370, 631);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Print";
            Text = "Print";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label_gender;
        private RadioButton radioButton_female;
        private RadioButton radioButton_male;
        private RadioButton radioButton_all;
        private Panel panel2;
        private Panel panel3;
        private Label label2;
        private DataGridView dataGridView2;
        private Button button_print;
        private ComboBox comboBox_class;
        private Button button_search;
        private Panel panel4;
        private Label label3;
        private Panel panel1;
    }
}