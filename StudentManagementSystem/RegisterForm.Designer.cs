namespace StudentManagementSystem
{
    partial class RegisterForm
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
            panel1 = new Panel();
            label7 = new Label();
            dataGridView2 = new DataGridView();
            panel2 = new Panel();
            radioButton_male = new RadioButton();
            radioButton_female = new RadioButton();
            label_gender = new Label();
            textBox_lastname = new TextBox();
            label2 = new Label();
            pictureBox_student = new PictureBox();
            textBox_phone = new TextBox();
            button_upload = new Button();
            dateTimePicker1 = new DateTimePicker();
            label3 = new Label();
            button_add = new Button();
            button_clear = new Button();
            label5 = new Label();
            textBox_firstname = new TextBox();
            textBox_address = new TextBox();
            label1 = new Label();
            label6 = new Label();
            panel3 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_student).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 75, 150);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Top;
            panel1.ForeColor = Color.White;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1370, 32);
            panel1.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(545, 0);
            label7.Name = "label7";
            label7.Size = new Size(142, 25);
            label7.TabIndex = 0;
            label7.Text = "Registeration";
            // 
            // dataGridView2
            // 
            dataGridView2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView2.BackgroundColor = SystemColors.Control;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Century Gothic", 12F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.ControlLight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView2.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView2.Location = new Point(0, 6);
            dataGridView2.Name = "dataGridView2";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Control;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView2.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView2.RowTemplate.Height = 80;
            dataGridView2.Size = new Size(1370, 279);
            dataGridView2.TabIndex = 20;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 75, 150);
            panel2.Controls.Add(dataGridView2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 32);
            panel2.Name = "panel2";
            panel2.Size = new Size(1370, 291);
            panel2.TabIndex = 24;
            panel2.Paint += panel2_Paint;
            // 
            // radioButton_male
            // 
            radioButton_male.Anchor = AnchorStyles.None;
            radioButton_male.AutoSize = true;
            radioButton_male.ForeColor = Color.Navy;
            radioButton_male.Location = new Point(862, 101);
            radioButton_male.Name = "radioButton_male";
            radioButton_male.Size = new Size(56, 21);
            radioButton_male.TabIndex = 9;
            radioButton_male.TabStop = true;
            radioButton_male.Text = "Male";
            radioButton_male.UseVisualStyleBackColor = true;
            radioButton_male.CheckedChanged += radioButton_male_CheckedChanged;
            // 
            // radioButton_female
            // 
            radioButton_female.Anchor = AnchorStyles.None;
            radioButton_female.AutoSize = true;
            radioButton_female.ForeColor = Color.Navy;
            radioButton_female.Location = new Point(862, 128);
            radioButton_female.Name = "radioButton_female";
            radioButton_female.Size = new Size(70, 21);
            radioButton_female.TabIndex = 10;
            radioButton_female.TabStop = true;
            radioButton_female.Text = "Female";
            radioButton_female.UseVisualStyleBackColor = true;
            radioButton_female.CheckedChanged += radioButton_female_CheckedChanged;
            // 
            // label_gender
            // 
            label_gender.Anchor = AnchorStyles.None;
            label_gender.AutoSize = true;
            label_gender.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label_gender.ForeColor = Color.Navy;
            label_gender.Location = new Point(851, 79);
            label_gender.Name = "label_gender";
            label_gender.Size = new Size(76, 19);
            label_gender.TabIndex = 8;
            label_gender.Text = "Gender :";
            // 
            // textBox_lastname
            // 
            textBox_lastname.Anchor = AnchorStyles.None;
            textBox_lastname.Location = new Point(890, 35);
            textBox_lastname.Name = "textBox_lastname";
            textBox_lastname.Size = new Size(100, 22);
            textBox_lastname.TabIndex = 5;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(890, 13);
            label2.Name = "label2";
            label2.Size = new Size(98, 19);
            label2.TabIndex = 4;
            label2.Text = "Last Name :";
            // 
            // pictureBox_student
            // 
            pictureBox_student.Anchor = AnchorStyles.None;
            pictureBox_student.BorderStyle = BorderStyle.FixedSingle;
            pictureBox_student.Location = new Point(282, 6);
            pictureBox_student.Name = "pictureBox_student";
            pictureBox_student.Size = new Size(141, 107);
            pictureBox_student.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox_student.TabIndex = 13;
            pictureBox_student.TabStop = false;
            pictureBox_student.Click += pictureBox_student_Click;
            // 
            // textBox_phone
            // 
            textBox_phone.Anchor = AnchorStyles.None;
            textBox_phone.Location = new Point(714, 35);
            textBox_phone.Name = "textBox_phone";
            textBox_phone.Size = new Size(100, 22);
            textBox_phone.TabIndex = 16;
            // 
            // button_upload
            // 
            button_upload.Anchor = AnchorStyles.None;
            button_upload.BackColor = Color.MidnightBlue;
            button_upload.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_upload.ForeColor = Color.White;
            button_upload.Location = new Point(282, 142);
            button_upload.Name = "button_upload";
            button_upload.Size = new Size(86, 33);
            button_upload.TabIndex = 14;
            button_upload.Text = "upload";
            button_upload.UseVisualStyleBackColor = false;
            button_upload.Click += button_upload_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Anchor = AnchorStyles.None;
            dateTimePicker1.Location = new Point(545, 119);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(222, 22);
            dateTimePicker1.TabIndex = 7;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(545, 79);
            label3.Name = "label3";
            label3.Size = new Size(107, 19);
            label3.TabIndex = 6;
            label3.Text = "Date of Birth :";
            // 
            // button_add
            // 
            button_add.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_add.BackColor = Color.MidnightBlue;
            button_add.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_add.ForeColor = Color.White;
            button_add.Location = new Point(1284, 272);
            button_add.Name = "button_add";
            button_add.Size = new Size(86, 33);
            button_add.TabIndex = 18;
            button_add.Text = "Add";
            button_add.UseVisualStyleBackColor = false;
            button_add.Click += btnAdd_Click;
            // 
            // button_clear
            // 
            button_clear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_clear.BackColor = Color.MidnightBlue;
            button_clear.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button_clear.ForeColor = Color.White;
            button_clear.Location = new Point(1183, 272);
            button_clear.Name = "button_clear";
            button_clear.Size = new Size(86, 33);
            button_clear.TabIndex = 17;
            button_clear.Text = "Clear";
            button_clear.UseVisualStyleBackColor = false;
            button_clear.Click += button_clear_Click;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(545, 167);
            label5.Name = "label5";
            label5.Size = new Size(74, 19);
            label5.TabIndex = 11;
            label5.Text = "Address:";
            // 
            // textBox_firstname
            // 
            textBox_firstname.Anchor = AnchorStyles.None;
            textBox_firstname.Location = new Point(545, 35);
            textBox_firstname.Name = "textBox_firstname";
            textBox_firstname.Size = new Size(100, 22);
            textBox_firstname.TabIndex = 2;
            // 
            // textBox_address
            // 
            textBox_address.Anchor = AnchorStyles.None;
            textBox_address.Location = new Point(545, 198);
            textBox_address.Multiline = true;
            textBox_address.Name = "textBox_address";
            textBox_address.Size = new Size(305, 47);
            textBox_address.TabIndex = 12;
            textBox_address.TextChanged += textBox_address_TextChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(545, 13);
            label1.Name = "label1";
            label1.Size = new Size(97, 19);
            label1.TabIndex = 1;
            label1.Text = "First Name :";
            label1.Click += label1_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(714, 13);
            label6.Name = "label6";
            label6.Size = new Size(72, 19);
            label6.TabIndex = 24;
            label6.Text = "phone  :";
            label6.Click += label6_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Control;
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(textBox_address);
            panel3.Controls.Add(textBox_firstname);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(button_clear);
            panel3.Controls.Add(button_add);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(dateTimePicker1);
            panel3.Controls.Add(button_upload);
            panel3.Controls.Add(textBox_phone);
            panel3.Controls.Add(pictureBox_student);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(textBox_lastname);
            panel3.Controls.Add(label_gender);
            panel3.Controls.Add(radioButton_female);
            panel3.Controls.Add(radioButton_male);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 323);
            panel3.Name = "panel3";
            panel3.Size = new Size(1370, 308);
            panel3.TabIndex = 23;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1370, 631);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "RegisterForm";
            Text = "RegisterForm";
            Activated += RegisterForm_Activated;
            Load += RegisterForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox_student).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label label7;
        private DataGridView dataGridView2;
        private Panel panel2;
        private RadioButton radioButton_male;
        private RadioButton radioButton_female;
        private Label label_gender;
        private TextBox textBox_lastname;
        private Label label2;
        private PictureBox pictureBox_student;
        private TextBox textBox_phone;
        private Button button_upload;
        private DateTimePicker dateTimePicker1;
        private Label label3;
        private Button button_add;
        private Button button_clear;
        private Label label5;
        private TextBox textBox_firstname;
        private TextBox textBox_address;
        private Label label1;
        private Label label6;
        private Panel panel3;
    }
}