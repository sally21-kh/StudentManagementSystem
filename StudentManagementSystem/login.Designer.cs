namespace StudentManagementSystem
{
    partial class login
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
            panel1 = new Panel();
            label_x = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            textBox_name = new TextBox();
            textBox_pass = new TextBox();
            label_name = new Label();
            label3 = new Label();
            button_login = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 75, 150);
            panel1.Controls.Add(label_x);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 45);
            panel1.TabIndex = 0;
            // 
            // label_x
            // 
            label_x.AutoSize = true;
            label_x.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label_x.ForeColor = Color.White;
            label_x.Location = new Point(780, 0);
            label_x.Name = "label_x";
            label_x.Size = new Size(20, 19);
            label_x.TabIndex = 3;
            label_x.Text = "X";
            label_x.Click += label_x_Click;
            label_x.MouseEnter += label_x_MouseEnter;
            label_x.MouseLeave += label_x_MouseLeave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(70, 23);
            label1.Name = "label1";
            label1.Size = new Size(226, 19);
            label1.TabIndex = 2;
            label1.Text = "Mdemy International School";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.tt;
            pictureBox1.Location = new Point(3, 7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(48, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.tt;
            pictureBox2.Location = new Point(306, 63);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(207, 141);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 75, 150);
            label2.Location = new Point(346, 207);
            label2.Name = "label2";
            label2.Size = new Size(136, 19);
            label2.TabIndex = 2;
            label2.Text = "Please Login First";
            // 
            // textBox_name
            // 
            textBox_name.Location = new Point(268, 271);
            textBox_name.Name = "textBox_name";
            textBox_name.Size = new Size(290, 23);
            textBox_name.TabIndex = 3;
            // 
            // textBox_pass
            // 
            textBox_pass.Location = new Point(268, 335);
            textBox_pass.Name = "textBox_pass";
            textBox_pass.Size = new Size(290, 23);
            textBox_pass.TabIndex = 4;
            textBox_pass.UseSystemPasswordChar = true;
            // 
            // label_name
            // 
            label_name.AutoSize = true;
            label_name.Font = new Font("Centaur", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label_name.ForeColor = Color.FromArgb(0, 75, 150);
            label_name.Location = new Point(268, 249);
            label_name.Name = "label_name";
            label_name.Size = new Size(81, 18);
            label_name.TabIndex = 5;
            label_name.Text = "User Name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Centaur", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 75, 150);
            label3.Location = new Point(268, 314);
            label3.Name = "label3";
            label3.Size = new Size(65, 18);
            label3.TabIndex = 6;
            label3.Text = "Password:";
            // 
            // button_login
            // 
            button_login.BackColor = Color.FromArgb(0, 75, 150);
            button_login.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button_login.ForeColor = Color.White;
            button_login.Location = new Point(354, 376);
            button_login.Name = "button_login";
            button_login.Size = new Size(128, 36);
            button_login.TabIndex = 7;
            button_login.Text = "Login";
            button_login.UseVisualStyleBackColor = false;
            button_login.Click += button_login_Click;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button_login);
            Controls.Add(label3);
            Controls.Add(label_name);
            Controls.Add(textBox_pass);
            Controls.Add(textBox_name);
            Controls.Add(label2);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Name = "login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "login";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label2;
        private TextBox textBox_name;
        private TextBox textBox_pass;
        private Label label_name;
        private Label label3;
        private Button button_login;
        private Label label_x;
    }
}