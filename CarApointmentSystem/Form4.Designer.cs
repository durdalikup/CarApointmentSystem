using System.Windows.Forms;

namespace CarApointmentSystem
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            panel1 = new Panel();
            panel2 = new Panel();
            button5 = new Button();
            button4 = new Button();
            button2 = new Button();
            button1 = new Button();
            ContentPanel = new Panel();
            panel3 = new Panel();
            button9 = new Button();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            listBox5 = new ListBox();
            listBox4 = new ListBox();
            listBox3 = new ListBox();
            panel4 = new Panel();
            button8 = new Button();
            listBox2 = new ListBox();
            button7 = new Button();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            panel5 = new Panel();
            button6 = new Button();
            button3 = new Button();
            label2 = new Label();
            label1 = new Label();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            listBox1 = new ListBox();
            panel1.SuspendLayout();
            ContentPanel.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Left;
            panel1.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(225, 597);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(225, 97);
            panel2.TabIndex = 1;
            // 
            // button5
            // 
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button5.ForeColor = SystemColors.ButtonHighlight;
            button5.Image = (Image)resources.GetObject("button5.Image");
            button5.Location = new Point(0, 391);
            button5.Name = "button5";
            button5.Size = new Size(213, 90);
            button5.TabIndex = 5;
            button5.Text = "Log Out";
            button5.TextImageRelation = TextImageRelation.ImageAboveText;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button4.ForeColor = SystemColors.ButtonHighlight;
            button4.Image = (Image)resources.GetObject("button4.Image");
            button4.Location = new Point(0, 295);
            button4.Name = "button4";
            button4.Size = new Size(213, 90);
            button4.TabIndex = 4;
            button4.Text = "Edit Maintenances";
            button4.TextImageRelation = TextImageRelation.ImageAboveText;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button2
            // 
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.ForeColor = SystemColors.ButtonFace;
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.ImageAlign = ContentAlignment.TopCenter;
            button2.Location = new Point(0, 199);
            button2.Name = "button2";
            button2.Size = new Size(213, 90);
            button2.TabIndex = 2;
            button2.Text = "User Assignments";
            button2.TextImageRelation = TextImageRelation.ImageAboveText;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.TopCenter;
            button1.Location = new Point(0, 103);
            button1.Name = "button1";
            button1.Size = new Size(213, 90);
            button1.TabIndex = 1;
            button1.Text = "Dashboard";
            button1.TextImageRelation = TextImageRelation.ImageAboveText;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ContentPanel
            // 
            ContentPanel.Controls.Add(panel3);
            ContentPanel.Controls.Add(panel4);
            ContentPanel.Controls.Add(panel5);
            ContentPanel.Font = new Font("Century Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ContentPanel.Location = new Point(231, 0);
            ContentPanel.Name = "ContentPanel";
            ContentPanel.Size = new Size(867, 597);
            ContentPanel.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.Controls.Add(button9);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(listBox5);
            panel3.Controls.Add(listBox4);
            panel3.Controls.Add(listBox3);
            panel3.Location = new Point(3, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(861, 597);
            panel3.TabIndex = 3;
            // 
            // button9
            // 
            button9.Location = new Point(598, 529);
            button9.Name = "button9";
            button9.Size = new Size(198, 41);
            button9.TabIndex = 6;
            button9.Text = "Update";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = SystemColors.ActiveBorder;
            label9.Location = new Point(56, 358);
            label9.Name = "label9";
            label9.Size = new Size(182, 27);
            label9.TabIndex = 5;
            label9.Text = "All Technicians";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = SystemColors.ActiveBorder;
            label8.Location = new Point(454, 110);
            label8.Name = "label8";
            label8.Size = new Size(207, 27);
            label8.TabIndex = 4;
            label8.Text = "All Appointments";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = SystemColors.ActiveBorder;
            label7.Location = new Point(56, 110);
            label7.Name = "label7";
            label7.Size = new Size(212, 27);
            label7.TabIndex = 3;
            label7.Text = "All Maintenances";
            // 
            // listBox5
            // 
            listBox5.FormattingEnabled = true;
            listBox5.ItemHeight = 27;
            listBox5.Location = new Point(454, 161);
            listBox5.Name = "listBox5";
            listBox5.Size = new Size(342, 328);
            listBox5.TabIndex = 2;
            // 
            // listBox4
            // 
            listBox4.FormattingEnabled = true;
            listBox4.ItemHeight = 27;
            listBox4.Location = new Point(56, 404);
            listBox4.Name = "listBox4";
            listBox4.Size = new Size(342, 166);
            listBox4.TabIndex = 1;
            // 
            // listBox3
            // 
            listBox3.FormattingEnabled = true;
            listBox3.ItemHeight = 27;
            listBox3.Location = new Point(56, 161);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(342, 166);
            listBox3.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Controls.Add(button8);
            panel4.Controls.Add(listBox2);
            panel4.Controls.Add(button7);
            panel4.Controls.Add(textBox6);
            panel4.Controls.Add(textBox5);
            panel4.Controls.Add(textBox4);
            panel4.Controls.Add(textBox3);
            panel4.Controls.Add(label6);
            panel4.Controls.Add(label5);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(label3);
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(867, 597);
            panel4.TabIndex = 4;
            // 
            // button8
            // 
            button8.Location = new Point(601, 518);
            button8.Name = "button8";
            button8.Size = new Size(240, 40);
            button8.TabIndex = 10;
            button8.Text = "Remove Tecnician";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 27;
            listBox2.Location = new Point(38, 338);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(530, 220);
            listBox2.TabIndex = 9;
            // 
            // button7
            // 
            button7.Location = new Point(601, 201);
            button7.Name = "button7";
            button7.Size = new Size(240, 43);
            button7.TabIndex = 8;
            button7.Text = "Add Tecnician";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(206, 206);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(224, 36);
            textBox6.TabIndex = 7;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(206, 152);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(224, 36);
            textBox5.TabIndex = 6;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(206, 101);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(224, 36);
            textBox4.TabIndex = 5;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(206, 52);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(224, 36);
            textBox3.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ActiveBorder;
            label6.Location = new Point(38, 215);
            label6.Name = "label6";
            label6.Size = new Size(124, 27);
            label6.TabIndex = 3;
            label6.Text = "Password:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ActiveBorder;
            label5.Location = new Point(38, 161);
            label5.Name = "label5";
            label5.Size = new Size(132, 27);
            label5.TabIndex = 2;
            label5.Text = "Username:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ActiveBorder;
            label4.Location = new Point(38, 110);
            label4.Name = "label4";
            label4.Size = new Size(117, 27);
            label4.TabIndex = 1;
            label4.Text = "Surname:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ActiveBorder;
            label3.Location = new Point(38, 61);
            label3.Name = "label3";
            label3.Size = new Size(88, 27);
            label3.TabIndex = 0;
            label3.Text = "Name:";
            // 
            // panel5
            // 
            panel5.Controls.Add(button6);
            panel5.Controls.Add(button3);
            panel5.Controls.Add(label2);
            panel5.Controls.Add(label1);
            panel5.Controls.Add(textBox2);
            panel5.Controls.Add(textBox1);
            panel5.Controls.Add(listBox1);
            panel5.Location = new Point(0, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(867, 597);
            panel5.TabIndex = 4;
            // 
            // button6
            // 
            button6.Location = new Point(662, 261);
            button6.Name = "button6";
            button6.Size = new Size(151, 36);
            button6.TabIndex = 6;
            button6.Text = "Delete";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button3
            // 
            button3.Location = new Point(662, 176);
            button3.Name = "button3";
            button3.Size = new Size(151, 36);
            button3.TabIndex = 5;
            button3.Text = "Add ";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ActiveBorder;
            label2.Location = new Point(396, 134);
            label2.Name = "label2";
            label2.Size = new Size(69, 27);
            label2.TabIndex = 4;
            label2.Text = "Price\r\n";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ActiveBorder;
            label1.Location = new Point(38, 134);
            label1.Name = "label1";
            label1.Size = new Size(244, 27);
            label1.TabIndex = 3;
            label1.Text = "Maintenance Name";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(396, 176);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(199, 36);
            textBox2.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(38, 176);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(342, 36);
            textBox1.TabIndex = 1;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 27;
            listBox1.Location = new Point(38, 261);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(557, 220);
            listBox1.TabIndex = 0;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(35, 35, 35);
            ClientSize = new Size(1110, 597);
            Controls.Add(ContentPanel);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form4";
            Text = "Form4";
            panel1.ResumeLayout(false);
            ContentPanel.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button5;
        private Button button4;
        private Button button2;
        private Button button1;
        private Panel panel2;
        private Panel ContentPanel;
        private Panel panel4;
        private Panel panel3;
        private Panel panel5;
        private ListBox listBox1;
        private Button button6;
        private Button button3;
        private Label label2;
        private Label label1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label3;
        private Label label6;
        private Label label5;
        private Label label4;
        private Button button8;
        private ListBox listBox2;
        private Button button7;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private Button button9;
        private Label label9;
        private Label label8;
        private Label label7;
        private ListBox listBox5;
        private ListBox listBox4;
        private ListBox listBox3;
    }
}