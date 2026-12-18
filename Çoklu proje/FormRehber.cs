using Çoklu_proje;
using formcalc;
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

namespace WindowsFormsApp1
{
    public partial class FormRehber : Form
    {
        private string duzenlenecekEskiSehir = "";
        private string aktifKullanici;
        public FormRehber(string kullaniciAdi)
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();

            aktifKullanici = kullaniciAdi;
            KullanicilariYukle();
            SehirleriYukle();
        }
        private void KullanicilariYukle()
        {
            using (MySqlConnection baglanti = new MySqlConnection(connectionString))
            {
                try
                {
                    baglanti.Open();
                    string query = "SELECT kullanici_adi FROM kullanicilar";

                    using (MySqlCommand komut = new MySqlCommand(query, baglanti))
                    using (MySqlDataReader reader = komut.ExecuteReader())
                    {
                        listBox1.Items.Clear();

                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(reader.GetOrdinal("kullanici_adi")))
                            {
                                string kullaniciAdi = reader.GetString("kullanici_adi");

                                if (string.Equals(kullaniciAdi, aktifKullanici, StringComparison.OrdinalIgnoreCase))
                                {
                                    listBox1.Items.Add($"{kullaniciAdi} (aktif)");
                                }
                                else
                                {
                                    listBox1.Items.Add(kullaniciAdi);
                                }
                            }
                        }
                    }


                    for (int i = 0; i < listBox1.Items.Count; i++)
                    {
                        string itemText = listBox1.Items[i].ToString() ?? "";
                        if (itemText.EndsWith(" (aktif)", StringComparison.OrdinalIgnoreCase))
                        {
                            listBox1.SelectedIndex = i;
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kullanıcıları yüklerken hata oluştu: " + ex.Message);
                }
            }
        }
        string connectionString = "Server=localhost;Database=proje;Uid=root;Pwd=123321;";


        private void AyarSehirleriniYukle(string secilecekSehir = "")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=proje;Uid=root;Pwd=123321;"))
                {
                    conn.Open();
                    string sorgu = "SELECT sehir_adi FROM sehirler ORDER BY sehir_adi ASC";

                    using (MySqlCommand cmd = new MySqlCommand(sorgu, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        comboBox2.Items.Clear();
                        while (dr.Read())
                        {
                            if (dr["sehir_adi"] != DBNull.Value)
                            {
                                comboBox2.Items.Add(dr["sehir_adi"].ToString()!.Trim());
                            }
                        }
                    }
                }

                if (!string.IsNullOrWhiteSpace(secilecekSehir) && comboBox2.Items.Contains(secilecekSehir))
                {
                    comboBox2.SelectedItem = secilecekSehir;
                }
                else if (comboBox2.Items.Count > 0)
                {
                    comboBox2.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ayar şehirleri yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void VerileriListele()
        {
            using (MySqlConnection baglanti = new MySqlConnection(connectionString))
            {
                try
                {
                    baglanti.Open();
                    string query = "SELECT id, ad, soyad, telefon_no, adres, notlar, sehir FROM rehber";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.Columns.Clear();
                    dataGridView1.DataSource = dt;


                    if (dataGridView1.Columns["id"] != null)
                    {
                        dataGridView1.Columns["id"].Visible = false;
                    }


                    if (dataGridView1.Columns["ad"] != null) dataGridView1.Columns["ad"].HeaderText = "Ad";
                    if (dataGridView1.Columns["soyad"] != null) dataGridView1.Columns["soyad"].HeaderText = "Soyad";
                    if (dataGridView1.Columns["telefon_no"] != null) dataGridView1.Columns["telefon_no"].HeaderText = "Telefon No";
                    if (dataGridView1.Columns["adres"] != null) dataGridView1.Columns["adres"].HeaderText = "Adres";
                    if (dataGridView1.Columns["notlar"] != null) dataGridView1.Columns["notlar"].HeaderText = "Not";
                    if (dataGridView1.Columns["sehir"] != null) dataGridView1.Columns["sehir"].HeaderText = "Şehir";

                    KisiSayisiniGuncelle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message);
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || !maskedTextBox1.MaskCompleted)
            {
                MessageBox.Show("Lütfen tüm alanları eksiksiz doldurun!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection baglanti = new MySqlConnection(connectionString))
            {
                try
                {
                    baglanti.Open();
                    string query = "INSERT INTO rehber (ad, soyad, telefon_no, adres, notlar, sehir) VALUES (@ad, @soyad, @tel, @adres, @not, @sehir)";

                    using (MySqlCommand komut = new MySqlCommand(query, baglanti))
                    {
                        komut.Parameters.AddWithValue("@ad", textBox1.Text);
                        komut.Parameters.AddWithValue("@soyad", textBox2.Text);
                        komut.Parameters.AddWithValue("@tel", maskedTextBox1.Text);
                        komut.Parameters.AddWithValue("@adres", richTextBox1.Text);
                        komut.Parameters.AddWithValue("@not", richTextBox2.Text);
                        komut.Parameters.AddWithValue("@sehir", comboBox1.Text);

                        komut.ExecuteNonQuery();
                    }

                    VerileriListele();

                    textBox1.Clear();
                    textBox2.Clear();
                    maskedTextBox1.Clear();
                    richTextBox1.Clear();
                    richTextBox2.Clear();
                    comboBox1.SelectedIndex = -1;
                    textBox1.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kayıt eklenirken hata oluştu: " + ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0 && !dataGridView1.SelectedRows[0].IsNewRow)
            {

                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

                DialogResult onay = MessageBox.Show("Seçilen kişiyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    using (MySqlConnection baglanti = new MySqlConnection(connectionString))
                    {
                        try
                        {
                            baglanti.Open();
                            string query = "DELETE FROM rehber WHERE id = @id";

                            using (MySqlCommand komut = new MySqlCommand(query, baglanti))
                            {
                                komut.Parameters.AddWithValue("@id", id);
                                komut.ExecuteNonQuery();
                            }

                            VerileriListele();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Silme hatası: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek için listeden bir kişi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0 && !dataGridView1.SelectedRows[0].IsNewRow)
            {

                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                string seciliKisi = dataGridView1.SelectedRows[0].Cells["ad"].Value + " " + dataGridView1.SelectedRows[0].Cells["soyad"].Value;

                DialogResult onay = MessageBox.Show($"{seciliKisi} adlı kişinin bilgilerini güncellemek istiyor musunuz?", "Güncelleme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onay == DialogResult.Yes)
                {
                    using (MySqlConnection baglanti = new MySqlConnection(connectionString))
                    {
                        try
                        {
                            baglanti.Open();

                            string query = "UPDATE rehber SET ad=@ad, soyad=@soyad, telefon_no=@tel, adres=@adres, notlar=@not, sehir=@sehir WHERE id=@id";

                            using (MySqlCommand komut = new MySqlCommand(query, baglanti))
                            {
                                komut.Parameters.AddWithValue("@ad", textBox1.Text);
                                komut.Parameters.AddWithValue("@soyad", textBox2.Text);
                                komut.Parameters.AddWithValue("@tel", maskedTextBox1.Text);
                                komut.Parameters.AddWithValue("@adres", richTextBox1.Text);
                                komut.Parameters.AddWithValue("@not", richTextBox2.Text);
                                komut.Parameters.AddWithValue("@sehir", comboBox1.Text);
                                komut.Parameters.AddWithValue("@id", id);

                                komut.ExecuteNonQuery();
                            }

                            VerileriListele();


                            textBox1.Clear();
                            textBox2.Clear();
                            maskedTextBox1.Clear();
                            richTextBox1.Clear();
                            richTextBox2.Clear();
                            comboBox1.SelectedIndex = -1;
                            dataGridView1.ClearSelection();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Güncelleme hatası: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir kişi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {

                textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value?.ToString(); //  ad
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value?.ToString(); // soyad
                maskedTextBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value?.ToString(); // telefon_no
                richTextBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value?.ToString(); // adres
                richTextBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value?.ToString(); // notlar
                comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[6].Value?.ToString(); // şehir
            }
        }



        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string aranan = textBox3.Text.Trim();

            using (MySqlConnection baglanti = new MySqlConnection(connectionString))
            {
                try
                {
                    baglanti.Open();

                    string query = "SELECT id, ad, soyad, telefon_no, adres, notlar, sehir FROM rehber WHERE ad LIKE @aranan OR soyad LIKE @aranan OR telefon_no LIKE @aranan OR adres LIKE @aranan OR notlar LIKE @aranan OR sehir LIKE @aranan";

                    using (MySqlCommand komut = new MySqlCommand(query, baglanti))
                    {

                        komut.Parameters.AddWithValue("@aranan", "%" + aranan + "%");

                        MySqlDataAdapter da = new MySqlDataAdapter(komut);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.Columns.Clear();
                        dataGridView1.DataSource = dt;


                        if (dataGridView1.Columns["id"] != null)
                        {
                            dataGridView1.Columns["id"].Visible = false;
                        }


                        if (dataGridView1.Columns["ad"] != null) dataGridView1.Columns["ad"].HeaderText = "Ad";
                        if (dataGridView1.Columns["soyad"] != null) dataGridView1.Columns["soyad"].HeaderText = "Soyad";
                        if (dataGridView1.Columns["telefon_no"] != null) dataGridView1.Columns["telefon_no"].HeaderText = "Telefon No";
                        if (dataGridView1.Columns["adres"] != null) dataGridView1.Columns["adres"].HeaderText = "Adres";
                        if (dataGridView1.Columns["notlar"] != null) dataGridView1.Columns["notlar"].HeaderText = "Not";
                        if (dataGridView1.Columns["sehir"] != null) dataGridView1.Columns["sehir"].HeaderText = "Şehir";

                        KisiSayisiniGuncelle();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Arama sırasında hata oluştu: " + ex.Message);
                }
            }
        }

        private void KisiSayisiniGuncelle()
        {
            int sayi = dataGridView1.Rows.Count;

            if (dataGridView1.AllowUserToAddRows && sayi > 0)
            {
                sayi--;
            }

            label6.Text = "Kayıtlı Kişiler: " + sayi;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            VerileriListele();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void Form1_Shown(object sender, EventArgs e)
        {
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            textBox3.Focus();
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string yeniSehir = textBox4.Text.Trim(); // Kendi şehir ekleme TextBox adın neyse onu yaz

            if (string.IsNullOrWhiteSpace(yeniSehir))
            {
                MessageBox.Show("Lütfen eklenecek şehir adını girin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=proje;Uid=root;Pwd=123321;"))
                {
                    conn.Open();

                    // Aynı şehir zaten var mı kontrol et
                    string kontrolSql = "SELECT COUNT(*) FROM sehirler WHERE LOWER(sehir_adi) = LOWER(@sehir)";
                    using (MySqlCommand kontrolCmd = new MySqlCommand(kontrolSql, conn))
                    {
                        kontrolCmd.Parameters.AddWithValue("@sehir", yeniSehir);
                        int varMi = Convert.ToInt32(kontrolCmd.ExecuteScalar());

                        if (varMi > 0)
                        {
                            MessageBox.Show("Bu şehir zaten kayıtlı.",
                                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    // Yeni şehri sehirler tablosuna ekle
                    string ekleSql = "INSERT INTO sehirler (sehir_adi) VALUES (@sehir)";
                    using (MySqlCommand ekleCmd = new MySqlCommand(ekleSql, conn))
                    {
                        ekleCmd.Parameters.AddWithValue("@sehir", yeniSehir);
                        ekleCmd.ExecuteNonQuery();
                    }
                }

                textBox4.Clear();
                SehirleriYukle(yeniSehir);
                AyarSehirleriniYukle(yeniSehir);

                MessageBox.Show("Yeni şehir eklendi.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şehir eklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }
        private void AyarlarPaneliniOrtala()
        {
            int x = (this.ClientSize.Width - panel1.Width) / 2;
            int y = (this.ClientSize.Height - panel1.Height) / 2;

            panel1.Location = new Point(Math.Max(0, x), Math.Max(0, y));
        }
        private string KullaniciAdiniTemizle(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return "";

            int parantezYeri = metin.IndexOf('(');
            if (parantezYeri >= 0)
            {
                metin = metin.Substring(0, parantezYeri);
            }

            return metin.Trim();
        }
        private void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            string secilenKullanici = KullaniciAdiniTemizle(listBox1.SelectedItem.ToString() ?? "");
            string mevcutAktif = KullaniciAdiniTemizle(aktifKullanici);


            if (string.Equals(secilenKullanici, mevcutAktif, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }


            Form1 girisEkrani = new Form1(secilenKullanici);
            girisEkrani.Show();
            this.Hide();
        }
        private void SehirleriYukle(string secilecekSehir = "")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=proje;Uid=root;Pwd=123321;"))
                {
                    conn.Open();
                    string sorgu = "SELECT sehir_adi FROM sehirler ORDER BY sehir_adi ASC";

                    using (MySqlCommand cmd = new MySqlCommand(sorgu, conn))
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        comboBox1.Items.Clear();
                        while (dr.Read())
                        {
                            comboBox1.Items.Add(dr["sehir_adi"].ToString());
                        }
                    }
                }

                // Yeni eklenen veya belirtilen şehir varsa ComboBox'ta seçili yap
                if (!string.IsNullOrWhiteSpace(secilecekSehir) && comboBox1.Items.Contains(secilecekSehir))
                {
                    comboBox1.SelectedItem = secilecekSehir;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şehirler yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Formcalc hesapFormu = new Formcalc();
            hesapFormu.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen önce listeden düzenlenecek bir şehir seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            duzenlenecekEskiSehir = comboBox1.SelectedItem.ToString() ?? "";
            comboBox2.Text = duzenlenecekEskiSehir;
            comboBox2.Focus();
            comboBox2.SelectAll();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Lütfen değiştirilecek şehri ComboBox'tan seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string eskiSehir = comboBox2.SelectedItem.ToString()!.Trim();
            string yeniSehir = textBox4.Text.Trim();

            if (string.IsNullOrWhiteSpace(yeniSehir))
            {
                MessageBox.Show("Lütfen yeni şehir adını girin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            if (string.Equals(eskiSehir, yeniSehir, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Yeni şehir adı seçili şehirle aynı.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=proje;Uid=root;Pwd=123321;"))
                {
                    conn.Open();
                    using (MySqlTransaction tr = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1) sehirler tablosundaki şehri yeni adla güncelle
                            string sehirSql = "UPDATE sehirler SET sehir_adi = @yeniSehir WHERE sehir_adi = @eskiSehir";
                            using (MySqlCommand sehirCmd = new MySqlCommand(sehirSql, conn, tr))
                            {
                                sehirCmd.Parameters.AddWithValue("@yeniSehir", yeniSehir);
                                sehirCmd.Parameters.AddWithValue("@eskiSehir", eskiSehir);
                                sehirCmd.ExecuteNonQuery();
                            }

                            // 2) rehber tablosunda bu eski şehirde kayıtlı kişilerin şehrini güncelle
                            string rehberSql = "UPDATE rehber SET sehir = @yeniSehir WHERE sehir = @eskiSehir";
                            using (MySqlCommand rehberCmd = new MySqlCommand(rehberSql, conn, tr))
                            {
                                rehberCmd.Parameters.AddWithValue("@yeniSehir", yeniSehir);
                                rehberCmd.Parameters.AddWithValue("@eskiSehir", eskiSehir);
                                rehberCmd.ExecuteNonQuery();
                            }

                            tr.Commit();
                        }
                        catch
                        {
                            tr.Rollback();
                            throw;
                        }
                    }
                }

                textBox4.Clear();
                SehirleriYukle(yeniSehir);
                AyarSehirleriniYukle(yeniSehir);

                VerileriListele();

                MessageBox.Show("Şehir adı güncellendi",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şehir güncellenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            panel3.Visible = !panel3.Visible;

            if (panel3.Visible)
            {
                panel3.BringToFront();
                textBox5.Clear();
                textBox6.Clear();
                textBox5.Focus();
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox5.Clear();
            textBox6.Clear();
            panel3.Visible = false;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string yeniKadi = textBox5.Text.Trim();
            string yeniSifre = textBox6.Text.Trim();

            if (string.IsNullOrWhiteSpace(yeniKadi) || string.IsNullOrWhiteSpace(yeniSifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=proje;Uid=root;Pwd=123321;"))
                {
                    conn.Open();


                    string kontrolSql = "SELECT COUNT(*) FROM kullanicilar WHERE LOWER(kullanici_adi) = LOWER(@kadi)";
                    using (MySqlCommand kontrolCmd = new MySqlCommand(kontrolSql, conn))
                    {
                        kontrolCmd.Parameters.AddWithValue("@kadi", yeniKadi);
                        int varMi = Convert.ToInt32(kontrolCmd.ExecuteScalar());

                        if (varMi > 0)
                        {
                            MessageBox.Show("Bu kullanıcı adı zaten kayıtlı.",
                                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }


                    string ekleSql = "INSERT INTO kullanicilar (kullanici_adi, sifre) VALUES (@kadi, @sifre)";
                    using (MySqlCommand ekleCmd = new MySqlCommand(ekleSql, conn))
                    {
                        ekleCmd.Parameters.AddWithValue("@kadi", yeniKadi);
                        ekleCmd.Parameters.AddWithValue("@sifre", yeniSifre);
                        ekleCmd.ExecuteNonQuery();
                    }
                }


                textBox5.Clear();
                textBox6.Clear();
                panel3.Visible = false;

                KullanicilariYukle();

                MessageBox.Show("Yeni kullanıcı eklendi.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı eklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel1.Visible = !panel1.Visible;

            if (panel1.Visible)
            {
                panel1.BringToFront();
                AyarSehirleriniYukle();
            }
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silinecek şehri ComboBox'tan seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string silinecekSehir = comboBox2.SelectedItem.ToString()!.Trim();

            DialogResult onay = MessageBox.Show(
        $"'{silinecekSehir}' şehrini silmek istiyor musunuz?",
        "Silme Onayı",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
            {
                return;
            }
 
            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=proje;Uid=root;Pwd=123321;"))
                {
                    conn.Open();
                    using (MySqlTransaction tr = conn.BeginTransaction())
                    {
                        try
                        {
                            
                            string rehberGuncelleSql = "UPDATE rehber SET sehir = 'Silindi' WHERE sehir = @sehir";
                            using (MySqlCommand rehberCmd = new MySqlCommand(rehberGuncelleSql, conn, tr))
                            {
                                rehberCmd.Parameters.AddWithValue("@sehir", silinecekSehir);
                                rehberCmd.ExecuteNonQuery();
                            }

                            
                            string sehirSilSql = "DELETE FROM sehirler WHERE sehir_adi = @sehir";
                            using (MySqlCommand sehirCmd = new MySqlCommand(sehirSilSql, conn, tr))
                            {
                                sehirCmd.Parameters.AddWithValue("@sehir", silinecekSehir);
                                sehirCmd.ExecuteNonQuery();
                            }

                            tr.Commit();
                        }
                        catch
                        {
                            tr.Rollback();
                            throw;
                        }
                    }
                }

                
                SehirleriYukle();
                AyarSehirleriniYukle();
                VerileriListele();

                MessageBox.Show("Şehir silindi.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şehir silinirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}