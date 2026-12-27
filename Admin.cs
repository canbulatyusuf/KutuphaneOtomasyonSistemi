using KütüphaneOtomasyon.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms;

namespace KütüphaneOtomasyon
{
    public partial class Admin : Form
    {
        List<Kişi> kişilerim;
        List<Kitap> kitaplarım;
        public Admin(List<Kişi>kişilerim, List<Kitap> kitaplarım)
        {
            InitializeComponent();
            this.kişilerim = kişilerim;
            this.kitaplarım = kitaplarım;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Admin_Load(object sender, EventArgs e)
        {
            foreach (var k in kişilerim)
            {
               dataGridView1.Rows.Add(k.getid(),k.getisim(),k.getsoyisim(),k.gettarih(),k.getkullaniciadi(),k.getsifre(),k.getyetki());
            }

            foreach(Kitap kitap in kitaplarım)
            {
                dataGridView2.Rows.Add(kitap.getkitapid(), kitap.getkitapisim(), kitap.getyazar(), kitap.getkitapdili(), kitap.getyayinevi(), kitap.gettur(), kitap.getadet(), kitap.getsayfasayisi(),kitap.getbasimyili());
            }
        }



        private void btn_ekle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_id.Text) ||
      string.IsNullOrWhiteSpace(txt_isim.Text) ||
      string.IsNullOrWhiteSpace(txt_soyisim.Text) ||
      string.IsNullOrWhiteSpace(txt_olusturma_tarihi.Text) ||
      string.IsNullOrWhiteSpace(txt_kullanici_adi.Text) ||
      string.IsNullOrWhiteSpace(txt_sifre.Text) ||
      string.IsNullOrWhiteSpace(txt_yetki.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }
            foreach (char karakter in txt_id.Text)
            {
                if (!char.IsDigit(karakter))
                {
                    MessageBox.Show("Üye ID sadece rakamlardan oluşmalıdır!");
                    return;
                }

                int uyeID = Convert.ToInt32(txt_id.Text);

                foreach (DataGridViewRow satir in dataGridView1.Rows)
                {
                    if (satir.IsNewRow)
                        continue;

                    if (Convert.ToInt32(satir.Cells[0].Value) == uyeID)
                    {
                        MessageBox.Show("Bu ID zaten başka bir üyeye ait!");
                        return;
                    }
                }
                dataGridView1.Rows.Add(
                Convert.ToInt32(txt_id.Text),
                txt_isim.Text,
                txt_soyisim.Text,
                txt_olusturma_tarihi.Text,
                txt_kullanici_adi.Text,
                txt_sifre.Text,
                txt_yetki.Text
            );
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
       dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen silmek için bir üye seçin!");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili üyeyi silmek istediğinize emin misiniz?",
                "Üye Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                MessageBox.Show("Üye başarıyla silindi!");
            }
        }

        public void TextleriDoldur()
        {
            txt_id.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txt_isim.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txt_soyisim.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txt_olusturma_tarihi.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txt_kullanici_adi.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txt_sifre.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txt_yetki.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_id.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txt_isim.Text= dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txt_soyisim.Text= dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txt_olusturma_tarihi.Text= dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txt_kullanici_adi.Text= dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txt_sifre.Text= dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txt_yetki.Text= dataGridView1.CurrentRow.Cells[6].Value.ToString();
        }

        private void btn_güncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
        dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen güncellemek için bir üye seçin!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_id.Text) ||
                string.IsNullOrWhiteSpace(txt_isim.Text) ||
                string.IsNullOrWhiteSpace(txt_soyisim.Text) ||
                string.IsNullOrWhiteSpace(txt_olusturma_tarihi.Text) ||
                string.IsNullOrWhiteSpace(txt_kullanici_adi.Text) ||
                string.IsNullOrWhiteSpace(txt_sifre.Text) ||
                string.IsNullOrWhiteSpace(txt_yetki.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            string id = txt_id.Text;
            string isim = txt_isim.Text;
            string soyisim = txt_soyisim.Text;
            string tarih = txt_olusturma_tarihi.Text;
            string kullanici_adi = txt_kullanici_adi.Text;
            string sifre = txt_sifre.Text;
            string yetki = txt_yetki.Text;

            int secilenSatir = dataGridView1.CurrentRow.Index;

            dataGridView1.Rows.RemoveAt(secilenSatir);

            dataGridView1.Rows.Insert(secilenSatir, id, isim, soyisim,
                tarih, kullanici_adi, sifre, yetki);

            MessageBox.Show("Üye başarıyla güncellendi!");

        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < grp_bx_üye_isimleri.Controls.Count; i++)
            {
                if (grp_bx_üye_isimleri.Controls[i] is TextBox|| grp_bx_üye_isimleri.Controls[i] is MaskedTextBox)
                {
                    grp_bx_üye_isimleri.Controls[i].Text = string.Empty;
                }
            }
        }

        private void grp_bx_üye_isimleri_Enter(object sender, EventArgs e)
        {

        }

        private void txt_id_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_kitap_sil_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null ||
       dataGridView2.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen silmek için bir kitap seçin!");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili kitabı silmek istediğinize emin misiniz?",
                "Kitap Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap == DialogResult.Yes)
            {
                dataGridView2.Rows.Remove(dataGridView2.CurrentRow);
                MessageBox.Show("Kitap başarıyla silindi!");
            }
        }

        private void btn_kitap_ekle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_id.Text) ||
          string.IsNullOrWhiteSpace(txt_kitap_isim.Text) ||
          string.IsNullOrWhiteSpace(txt_kitap_yazar.Text) ||
          string.IsNullOrWhiteSpace(txt_kitap_dil.Text) ||
          string.IsNullOrWhiteSpace(txt_kitap_yayinevi.Text) ||
          string.IsNullOrWhiteSpace(txt_kitap_tür.Text) ||
          string.IsNullOrWhiteSpace(txt_kitap_adet.Text) ||
          string.IsNullOrWhiteSpace(txt_kitap_sayfa.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            foreach (char karakter in txt_kitap_adet.Text)
            {
                if (!char.IsDigit(karakter))
                {
                    MessageBox.Show("Kitap adedi sadece rakam olmalıdır!");
                    return;
                }
            }

            foreach (char karakter in txt_kitap_sayfa.Text)
            {
                if (!char.IsDigit(karakter))
                {
                    MessageBox.Show("Sayfa sayısı sadece rakam olmalıdır!");
                    return;
                }
            }
            int kitapAdet = int.Parse(txt_kitap_adet.Text);
            int kitapSayfa = int.Parse(txt_kitap_sayfa.Text);

            if (kitapAdet < 0 || kitapSayfa <= 0)
            {
                MessageBox.Show("Geçersiz adet veya sayfa sayısı!");
                return;
            }

            dataGridView2.Rows.Add(
                txt_id.Text,
                txt_kitap_isim.Text,
                txt_kitap_yazar.Text,
                txt_kitap_dil.Text,
                txt_kitap_yayinevi.Text,
                txt_kitap_tür.Text,
                txt_kitap_adet.Text,
                txt_kitap_sayfa.Text
            );
        }

        private void btn_kitap_güncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null ||
           dataGridView2.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lütfen güncellenecek kitabı seçin!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_kitap_İd.Text) ||
                string.IsNullOrWhiteSpace(txt_kitap_isim.Text) ||
                string.IsNullOrWhiteSpace(txt_kitap_yazar.Text) ||
                string.IsNullOrWhiteSpace(txt_kitap_dil.Text) ||
                string.IsNullOrWhiteSpace(txt_kitap_yayinevi.Text) ||
                string.IsNullOrWhiteSpace(txt_kitap_tür.Text) ||
                string.IsNullOrWhiteSpace(txt_kitap_adet.Text) ||
                string.IsNullOrWhiteSpace(txt_kitap_sayfa.Text) ||
                string.IsNullOrWhiteSpace(txt_kitap_basim_yili.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            string kitapid = txt_kitap_İd.Text;
            string kitapisim = txt_kitap_isim.Text;
            string kitapYazar = txt_kitap_yazar.Text;
            string dil = txt_kitap_dil.Text;
            string yayinEvi = txt_kitap_yayinevi.Text;
            string tur = txt_kitap_tür.Text;
            foreach (char karakter in txt_kitap_adet.Text)
            {
                if (!char.IsDigit(karakter))
                {
                    MessageBox.Show("Kitap adedi sadece rakam olmalıdır!");
                    return;
                }
            }

            foreach (char karakter in txt_kitap_sayfa.Text)
            {
                if (!char.IsDigit(karakter))
                {
                    MessageBox.Show("Sayfa sayısı sadece rakam olmalıdır!");
                    return;
                }
            }
            int kitapAdet = int.Parse(txt_kitap_adet.Text);
            int kitapSayfa = int.Parse(txt_kitap_sayfa.Text);

            if (kitapAdet < 0 || kitapSayfa <= 0)
            {
                MessageBox.Show("Geçersiz adet veya sayfa sayısı!");
                return;
            }
            string adet = txt_kitap_adet.Text;
            string sayfa = txt_kitap_sayfa.Text;
            string basimyili = txt_kitap_basim_yili.Text;

            int secilenSatir = dataGridView2.CurrentRow.Index;

            dataGridView2.Rows.RemoveAt(secilenSatir);

            dataGridView2.Rows.Insert(secilenSatir, kitapid, kitapisim,
                kitapYazar, dil, yayinEvi, tur, adet, sayfa, basimyili);

            MessageBox.Show("Kitap başarıyla güncellendi!");

        }

        private void btn_kitap_temizle_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < groupBox2.Controls.Count;i++)
            {
                if(groupBox2.Controls[i] is TextBox)
                {
                    groupBox2.Controls[i].Text=string.Empty;
                }
            }
        }
        
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
       
        }
        
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_kitap_İd.Text = dataGridView2.CurrentRow.Cells[0].Value.ToString();
            txt_kitap_isim.Text = dataGridView2.CurrentRow.Cells[1].Value.ToString();
            txt_kitap_yazar.Text = dataGridView2.CurrentRow.Cells[2].Value.ToString();
            txt_kitap_dil.Text = dataGridView2.CurrentRow.Cells[3].Value.ToString();
            txt_kitap_yayinevi.Text = dataGridView2.CurrentRow.Cells[4].Value.ToString();
            txt_kitap_tür.Text = dataGridView2.CurrentRow.Cells[5].Value.ToString();
            txt_kitap_adet.Text = dataGridView2.CurrentRow.Cells[6].Value.ToString();
            txt_kitap_sayfa.Text = dataGridView2.CurrentRow.Cells[7].Value.ToString();
            txt_kitap_basim_yili.Text = dataGridView2.CurrentRow.Cells[8].Value.ToString();
        }


        private void btn_ara_Click(object sender, EventArgs e)
        {
            Kişi hedefkişi = null;

            int hedefkişiID = Convert.ToInt32(textBox1.Text);

            foreach (Kişi k in kişilerim)
            {
                if (k.getid() == hedefkişiID)
                {
                    hedefkişi = k;
                    break;
                }
            }

            dataGridView1.Rows.Clear();

            if (hedefkişi != null)
            {
                dataGridView1.Rows.Add(
                    hedefkişi.getid(),
                    hedefkişi.getisim(),
                    hedefkişi.getsoyisim(),
                    hedefkişi.gettarih(),
                    hedefkişi.getkullaniciadi(),
                    hedefkişi.getsifre(),
                    hedefkişi.getyetki()
                );
            }
            else
            {
                MessageBox.Show("Aradığınız ID'ye sahip kişi bulunamadı!");
            }
        }


        private void btn_yenile_Click(object sender, EventArgs e)

        {
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            foreach(Kişi hedefkişi in kişilerim)
            {
                dataGridView1.Rows.Add(hedefkişi.getid(), hedefkişi.getisim(), hedefkişi.getsoyisim(), hedefkişi.gettarih(), hedefkişi.getkullaniciadi(), hedefkişi.getsifre(), hedefkişi.getyetki());
            }
        }

        private void btn_ara_kitap_Click(object sender, EventArgs e)
        {
            Kitap hedefkitap = null;

            int hedefkitapid = Convert.ToInt32(textBox2.Text);

            foreach (Kitap kitap in kitaplarım)
            {
                if (kitap.getkitapid() == hedefkitapid)
                {
                    hedefkitap = kitap;
                    break;
                }
            }

            dataGridView2.Rows.Clear();

            if (hedefkitap != null)
            {
                dataGridView2.Rows.Add(
                    hedefkitap.getkitapid(),
                    hedefkitap.getkitapisim(),
                    hedefkitap.getyazar(),
                    hedefkitap.getkitapdili(),
                    hedefkitap.getyayinevi(),
                    hedefkitap.gettur(),
                    hedefkitap.getadet(),
                    hedefkitap.getsayfasayisi(),
                    hedefkitap.getbasimyili()
                );
            }
            else
            {
                MessageBox.Show("Aradığınız ID'ye sahip kitap bulunamadı!");
            }
        }

        private void btn_yenileKitap_Click(object sender, EventArgs e)
        {
            dataGridView2.Rows.Remove(dataGridView2.CurrentRow);
            foreach(Kitap k in kitaplarım)
            {
                dataGridView2.Rows.Add(k.getkitapid(), k.getkitapisim(), k.getyazar(), k.getkitapdili(), k.getyayinevi(), k.gettur(), k.getadet(), k.getsayfasayisi(), k.getbasimyili());
            }
        }

        private void btn_çıkış_Click(object sender, EventArgs e)
        {
            Form1 loginsayfasi = new Form1();
            loginsayfasi.Show();
            this.Hide();
            MessageBox.Show("Başarıyla çıkış yapıldı.","Bilgilendirme",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
