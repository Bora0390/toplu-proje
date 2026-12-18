using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;

namespace Çoklu_proje
{
    public partial class Form1 : Form
    {
        public Form1(string secilenKullanici = "")
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();

            if (!string.IsNullOrWhiteSpace(secilenKullanici))
            {
                textBox1.Text = secilenKullanici;
                textBox2.Focus(); 
            }
        }

        string connectionString = "Server=localhost;Database=proje;Uid=root;Pwd=123321;";

        private void button1_Click(object sender, EventArgs e)
        {
            string kadi = textBox1.Text.Trim();
            string sifre = textBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(kadi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifreyi boş bırakmayın!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection baglanti = new MySqlConnection(connectionString))
            {
                try
                {
                    baglanti.Open();

                    string query = "SELECT COUNT(*) FROM kullanicilar WHERE kullanici_adi = @kadi AND sifre = @sifre";

                    using (MySqlCommand komut = new MySqlCommand(query, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", kadi);
                        komut.Parameters.AddWithValue("@sifre", sifre);

                        int sonuc = Convert.ToInt32(komut.ExecuteScalar());
                        if (sonuc > 0)
                        {
                            MessageBox.Show("Giriş başarılı! Hoş geldiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            
                            FormRehber rehberForm = new FormRehber(kadi);
                            rehberForm.Show();              
                            this.Hide();                    
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message);
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Çıkmak istediğinizden emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}