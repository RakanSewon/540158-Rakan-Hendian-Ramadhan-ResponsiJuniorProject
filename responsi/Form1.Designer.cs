namespace responsi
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label9 = new Label();
            label10 = new Label();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label8 = new Label();
            label11 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label12 = new Label();
            dataGridView1 = new DataGridView();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.Location = new Point(270, 28);
            label1.Name = "label1";
            label1.Size = new Size(132, 28);
            label1.TabIndex = 0;
            label1.Text = "MyGajiGweh";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(241, 56);
            label2.Name = "label2";
            label2.Size = new Size(202, 15);
            label2.TabIndex = 1;
            label2.Text = "Developer Team Performance Tracker";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.Location = new Point(74, 94);
            label3.Name = "label3";
            label3.Size = new Size(125, 19);
            label3.TabIndex = 2;
            label3.Text = "DATA DEVELOPER";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.Location = new Point(74, 182);
            label4.Name = "label4";
            label4.Size = new Size(105, 19);
            label4.TabIndex = 3;
            label4.Text = "DATA KINERJA";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(79, 118);
            label5.Name = "label5";
            label5.Size = new Size(95, 15);
            label5.TabIndex = 4;
            label5.Text = "Nama Developer";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(79, 141);
            label6.Name = "label6";
            label6.Size = new Size(69, 15);
            label6.TabIndex = 5;
            label6.Text = "Pilih Proyek";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(79, 164);
            label7.Name = "label7";
            label7.Size = new Size(83, 15);
            label7.TabIndex = 6;
            label7.Text = "Status Kontrak";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(79, 223);
            label9.Name = "label9";
            label9.Size = new Size(69, 15);
            label9.TabIndex = 8;
            label9.Text = "Jumlah Bug";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(79, 204);
            label10.Name = "label10";
            label10.Size = new Size(69, 15);
            label10.TabIndex = 7;
            label10.Text = "Fitur Selesai";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(242, 112);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(180, 23);
            textBox1.TabIndex = 9;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(242, 136);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(180, 23);
            comboBox1.TabIndex = 10;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(242, 161);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(180, 23);
            comboBox2.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(242, 199);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(48, 23);
            textBox2.TabIndex = 12;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(242, 223);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(48, 23);
            textBox3.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(313, 202);
            label8.Name = "label8";
            label8.Size = new Size(164, 15);
            label8.TabIndex = 14;
            label8.Text = "(Jumlah fitur yang dikerjakan)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(313, 226);
            label11.Name = "label11";
            label11.Size = new Size(166, 15);
            label11.TabIndex = 15;
            label11.Text = "(Jumlah bug yang ditemukan)";
            // 
            // button1
            // 
            button1.Location = new Point(71, 281);
            button1.Name = "button1";
            button1.Size = new Size(128, 23);
            button1.TabIndex = 16;
            button1.Text = "INSERT";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(266, 281);
            button2.Name = "button2";
            button2.Size = new Size(128, 23);
            button2.TabIndex = 17;
            button2.Text = "UPDATE";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(463, 281);
            button3.Name = "button3";
            button3.Size = new Size(128, 23);
            button3.TabIndex = 18;
            button3.Text = "DELETE";
            button3.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label12.Location = new Point(74, 320);
            label12.Name = "label12";
            label12.Size = new Size(170, 19);
            label12.TabIndex = 19;
            label12.Text = "DAFTAR PERFORMA TIM";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(71, 342);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(520, 150);
            dataGridView1.TabIndex = 20;
            // 
            // pictureBox1
            // 
            pictureBox1.ImageLocation = "my-logo.jfif";
            pictureBox1.Location = new Point(48, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 21;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 530);
            Controls.Add(pictureBox1);
            Controls.Add(dataGridView1);
            Controls.Add(label12);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label11);
            Controls.Add(label8);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label9;
        private Label label10;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label8;
        private Label label11;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label12;
        private DataGridView dataGridView1;
        private PictureBox pictureBox1;
    }
}
