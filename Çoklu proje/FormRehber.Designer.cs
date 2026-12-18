namespace WindowsFormsApp1
{
    partial class FormRehber
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            maskedTextBox1 = new MaskedTextBox();
            textBox3 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            richTextBox1 = new RichTextBox();
            label7 = new Label();
            richTextBox2 = new RichTextBox();
            label8 = new Label();
            comboBox1 = new ComboBox();
            label9 = new Label();
            panel1 = new Panel();
            button8 = new Button();
            textBox4 = new TextBox();
            label14 = new Label();
            comboBox2 = new ComboBox();
            button9 = new Button();
            label11 = new Label();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            panel2 = new Panel();
            listBox1 = new ListBox();
            label10 = new Label();
            button7 = new Button();
            button10 = new Button();
            panel3 = new Panel();
            button12 = new Button();
            button11 = new Button();
            label13 = new Label();
            label12 = new Label();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.LightGray;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 62);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 24;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(768, 464);
            dataGridView1.TabIndex = 0;
            dataGridView1.TabStop = false;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;
            // 
            // button1
            // 
            button1.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button1.Location = new Point(798, 295);
            button1.Name = "button1";
            button1.Size = new Size(115, 63);
            button1.TabIndex = 1;
            button1.Text = "Kişi Ekle\r\n";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button2.Location = new Point(1088, 297);
            button2.Name = "button2";
            button2.Size = new Size(117, 61);
            button2.TabIndex = 2;
            button2.Text = "Kişi Sil";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button3.Location = new Point(940, 295);
            button3.Name = "button3";
            button3.Size = new Size(121, 63);
            button3.TabIndex = 3;
            button3.Text = "Kaydet";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(786, 64);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(127, 27);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(919, 64);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(129, 27);
            textBox2.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(798, 42);
            label1.Name = "label1";
            label1.Size = new Size(32, 19);
            label1.TabIndex = 7;
            label1.Text = "Ad ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(928, 42);
            label2.Name = "label2";
            label2.Size = new Size(50, 19);
            label2.TabIndex = 8;
            label2.Text = "Soyad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(1066, 42);
            label3.Name = "label3";
            label3.Size = new Size(53, 19);
            label3.TabIndex = 9;
            label3.Text = "Tel No";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(1054, 64);
            maskedTextBox1.Mask = "(000) 000 00 00";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(149, 27);
            maskedTextBox1.TabIndex = 10;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(390, 30);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(344, 27);
            textBox3.TabIndex = 11;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(405, 8);
            label4.Name = "label4";
            label4.Size = new Size(60, 19);
            label4.TabIndex = 12;
            label4.Text = "Kişi Ara";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft YaHei", 24F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label5.Location = new Point(12, 7);
            label5.Name = "label5";
            label5.Size = new Size(309, 52);
            label5.TabIndex = 13;
            label5.Text = "Telefon Defteri";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label6.Location = new Point(636, 501);
            label6.Name = "label6";
            label6.Size = new Size(144, 25);
            label6.TabIndex = 17;
            label6.Text = "Kayıtlı Kişiler: 0";
            label6.Click += label6_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(786, 126);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(272, 87);
            richTextBox1.TabIndex = 18;
            richTextBox1.Text = "";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.Location = new Point(798, 104);
            label7.Name = "label7";
            label7.Size = new Size(48, 19);
            label7.TabIndex = 19;
            label7.Text = "Adres";
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(1080, 126);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(130, 87);
            richTextBox2.TabIndex = 20;
            richTextBox2.Text = "";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label8.Location = new Point(1090, 104);
            label8.Name = "label8";
            label8.Size = new Size(34, 19);
            label8.TabIndex = 21;
            label8.Text = "Not";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(798, 243);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(221, 28);
            comboBox1.TabIndex = 22;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label9.Location = new Point(807, 221);
            label9.Name = "label9";
            label9.Size = new Size(61, 19);
            label9.TabIndex = 23;
            label9.Text = "Şehirler";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(button8);
            panel1.Controls.Add(textBox4);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(comboBox2);
            panel1.Controls.Add(button9);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button5);
            panel1.Location = new Point(383, 295);
            panel1.Name = "panel1";
            panel1.Size = new Size(397, 237);
            panel1.TabIndex = 24;
            panel1.Visible = false;
            panel1.Paint += panel1_Paint;
            // 
            // button8
            // 
            button8.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button8.Location = new Point(191, 153);
            button8.Name = "button8";
            button8.Size = new Size(86, 50);
            button8.TabIndex = 35;
            button8.Text = "Şehir Sil";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click_1;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(23, 109);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(264, 27);
            textBox4.TabIndex = 34;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label14.Location = new Point(23, 21);
            label14.Name = "label14";
            label14.Size = new Size(61, 19);
            label14.TabIndex = 31;
            label14.Text = "Şehirler";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(23, 43);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(264, 28);
            comboBox2.TabIndex = 31;
            // 
            // button9
            // 
            button9.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button9.Location = new Point(106, 153);
            button9.Name = "button9";
            button9.Size = new Size(79, 50);
            button9.TabIndex = 31;
            button9.Text = "Şehir Düzenle";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label11.Location = new Point(23, 84);
            label11.Name = "label11";
            label11.Size = new Size(77, 20);
            label11.TabIndex = 29;
            label11.Text = "Yeni Şehir";
            // 
            // button6
            // 
            button6.Location = new Point(293, 200);
            button6.Name = "button6";
            button6.Size = new Size(99, 30);
            button6.TabIndex = 27;
            button6.Text = "Kapat";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button5.Location = new Point(21, 153);
            button5.Name = "button5";
            button5.Size = new Size(79, 50);
            button5.TabIndex = 26;
            button5.Text = "Şehir Ekle";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Location = new Point(798, 463);
            button4.Name = "button4";
            button4.Size = new Size(115, 63);
            button4.TabIndex = 25;
            button4.Text = "Ayarlar";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // panel2
            // 
            panel2.Location = new Point(940, 388);
            panel2.Name = "panel2";
            panel2.Size = new Size(248, 102);
            panel2.TabIndex = 26;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(940, 386);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(250, 104);
            listBox1.TabIndex = 0;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            listBox1.MouseDoubleClick += listBox1_MouseDoubleClick;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(950, 363);
            label10.Name = "label10";
            label10.Size = new Size(82, 20);
            label10.TabIndex = 27;
            label10.Text = "Kullanıcılar";
            // 
            // button7
            // 
            button7.Location = new Point(798, 380);
            button7.Name = "button7";
            button7.Size = new Size(115, 63);
            button7.TabIndex = 28;
            button7.Text = "hesap makinesi";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button10
            // 
            button10.Location = new Point(1006, 501);
            button10.Name = "button10";
            button10.Size = new Size(182, 29);
            button10.TabIndex = 29;
            button10.Text = "Yeni Kullanıcı";
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(button12);
            panel3.Controls.Add(button11);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(textBox6);
            panel3.Controls.Add(textBox5);
            panel3.Location = new Point(689, 293);
            panel3.Name = "panel3";
            panel3.Size = new Size(321, 237);
            panel3.TabIndex = 30;
            panel3.Visible = false;
            // 
            // button12
            // 
            button12.Font = new Font("Microsoft YaHei", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button12.Location = new Point(19, 172);
            button12.Name = "button12";
            button12.Size = new Size(100, 50);
            button12.TabIndex = 32;
            button12.Text = "Kullanıcı Ekle";
            button12.UseVisualStyleBackColor = true;
            button12.Click += button12_Click;
            // 
            // button11
            // 
            button11.Location = new Point(201, 193);
            button11.Name = "button11";
            button11.Size = new Size(108, 38);
            button11.TabIndex = 32;
            button11.Text = "Kapat";
            button11.UseVisualStyleBackColor = true;
            button11.Click += button11_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label13.Location = new Point(29, 105);
            label13.Name = "label13";
            label13.Size = new Size(41, 20);
            label13.TabIndex = 33;
            label13.Text = "Şifre";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label12.Location = new Point(29, 35);
            label12.Name = "label12";
            label12.Size = new Size(96, 20);
            label12.TabIndex = 32;
            label12.Text = "Kullanıcı Adı";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(19, 128);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(280, 27);
            textBox6.TabIndex = 1;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(19, 58);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(280, 27);
            textBox5.TabIndex = 0;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // FormRehber
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1220, 538);
            Controls.Add(panel3);
            Controls.Add(button10);
            Controls.Add(button7);
            Controls.Add(listBox1);
            Controls.Add(comboBox1);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(panel2);
            Controls.Add(button4);
            Controls.Add(panel1);
            Controls.Add(label8);
            Controls.Add(richTextBox2);
            Controls.Add(label7);
            Controls.Add(richTextBox1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBox3);
            Controls.Add(maskedTextBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormRehber";
            Text = "Form1";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RichTextBox richTextBox2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label9;
        private Panel panel1;
        private Button button4;
        private Button button6;
        private Button button5;
        private Panel panel2;
        private ListBox listBox1;
        private Label label10;
        private Button button7;
        private Label label11;
        private Button button9;
        private Button button10;
        private Panel panel3;
        private TextBox textBox5;
        private Label label13;
        private Label label12;
        private TextBox textBox6;
        private Button button12;
        private Button button11;
        private ComboBox comboBox2;
        private TextBox textBox4;
        private Label label14;
        private Button button8;
    }
}

