namespace CarApointmentSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            timer1 = new System.Windows.Forms.Timer(components);
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            button6 = new Button();
            button3 = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            pictureBox3 = new PictureBox();
            panel2 = new Panel();
            button2 = new Button();
            button1 = new Button();
            pictureBox2 = new PictureBox();
            timer2 = new System.Windows.Forms.Timer(components);
            label4 = new Label();
            label5 = new Label();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            comboBox1 = new ComboBox();
            label6 = new Label();
            button4 = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Interval = 10;
            timer1.Tick += timer1_Tick;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(647, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(256, 256);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(160, 166, 164);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(pictureBox3);
            panel1.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 597);
            panel1.TabIndex = 0;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(218, 226, 223);
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button6.ForeColor = Color.FromArgb(11, 45, 50);
            button6.Location = new Point(319, 482);
            button6.Name = "button6";
            button6.Size = new Size(256, 45);
            button6.TabIndex = 3;
            button6.Text = "Sign Up";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button3
            // 
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button3.ForeColor = Color.FromArgb(16, 126, 123);
            button3.Location = new Point(746, 12);
            button3.Name = "button3";
            button3.Size = new Size(50, 44);
            button3.TabIndex = 9;
            button3.Text = "<";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(210, 424);
            label3.Name = "label3";
            label3.Size = new Size(184, 23);
            label3.TabIndex = 8;
            label3.Text = "Confirm Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(210, 369);
            label2.Name = "label2";
            label2.Size = new Size(103, 23);
            label2.TabIndex = 7;
            label2.Text = "Password";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(210, 321);
            label1.Name = "label1";
            label1.Size = new Size(117, 23);
            label1.TabIndex = 6;
            label1.Text = "User Name";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(417, 416);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(256, 32);
            textBox3.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(417, 367);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(256, 32);
            textBox2.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(417, 322);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(256, 32);
            textBox1.TabIndex = 3;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(319, 12);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(256, 256);
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(16, 126, 123);
            panel2.Controls.Add(panel1);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(pictureBox2);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1000, 597);
            panel2.TabIndex = 0;
            panel2.TabStop = true;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(218, 226, 223);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Century Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button2.ForeColor = Color.FromArgb(11, 45, 50);
            button2.Location = new Point(484, 395);
            button2.Name = "button2";
            button2.Size = new Size(256, 57);
            button2.TabIndex = 2;
            button2.Text = "Sign Up";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(218, 226, 223);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Century Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button1.ForeColor = Color.FromArgb(11, 45, 50);
            button1.Location = new Point(484, 321);
            button1.Name = "button1";
            button1.Size = new Size(256, 57);
            button1.TabIndex = 1;
            button1.Text = "Sign In";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(484, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(256, 256);
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // timer2
            // 
            timer2.Interval = 10;
            timer2.Tick += timer2_Tick;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(555, 424);
            label4.Name = "label4";
            label4.Size = new Size(103, 23);
            label4.TabIndex = 11;
            label4.Text = "Password";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(555, 376);
            label5.Name = "label5";
            label5.Size = new Size(117, 23);
            label5.TabIndex = 10;
            label5.Text = "User Name";
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Century Gothic", 12F);
            textBox4.Location = new Point(719, 421);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(247, 32);
            textBox4.TabIndex = 9;
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Century Gothic", 12F);
            textBox5.Location = new Point(719, 376);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(247, 32);
            textBox5.TabIndex = 8;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Century Gothic", 12F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Customer", "Technician", "Manager" });
            comboBox1.Location = new Point(719, 322);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(247, 31);
            comboBox1.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(555, 325);
            label6.Name = "label6";
            label6.Size = new Size(102, 23);
            label6.TabIndex = 13;
            label6.Text = "User Type";
            // 
            // button4
            // 
            button4.Font = new Font("Century Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button4.Location = new Point(719, 482);
            button4.Name = "button4";
            button4.Size = new Size(247, 45);
            button4.TabIndex = 14;
            button4.Text = "Sign In";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button5.ForeColor = Color.FromArgb(16, 126, 123);
            button5.Location = new Point(428, 12);
            button5.Name = "button5";
            button5.Size = new Size(50, 44);
            button5.TabIndex = 15;
            button5.Text = "<";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(35, 35, 35);
            ClientSize = new Size(1186, 597);
            Controls.Add(panel2);
            Controls.Add(pictureBox1);
            Controls.Add(label6);
            Controls.Add(button4);
            Controls.Add(comboBox1);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(textBox4);
            Controls.Add(textBox5);
            Controls.Add(button5);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = " ";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Panel panel2;
        private Button button2;
        private Button button1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private System.Windows.Forms.Timer timer2;
        private Label label1;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private Button button3;
        private Label label4;
        private Label label5;
        private TextBox textBox4;
        private TextBox textBox5;
        private ComboBox comboBox1;
        private Label label6;
        private Button button4;
        private Button button5;
        private Button button6;
    }
}
