using KütüphaneOtomasyon.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KütüphaneOtomasyon
{
    public partial class Üye : Form
    {
        List<Kitap> kitaplarım;
        public Üye(List<Kitap> kitaplarım)
        {
            InitializeComponent();
            this.kitaplarım = kitaplarım;
        }

        private void btn_çıkış_üye_Click(object sender, EventArgs e)
        {
            Form1 loginsayfasi=new Form1();

            loginsayfasi.Show();
            this.Hide();
            MessageBox.Show("Başarıyla çıkış yapıldı.", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Üye_Load(object sender, EventArgs e)
        {
            foreach(Kitap kitap in kitaplarım)
            {
                dataGridView1.Rows.Add(kitap.getkitapid(),kitap.getkitapisim(),kitap.getyazar(),kitap.getkitapdili(),kitap.getyayinevi(),kitap.gettur(),kitap.getadet(),kitap.getsayfasayisi(),kitap.getbasimyili());
            }
        }

        private void btn_ara_üye_Click(object sender, EventArgs e)
        {
            int kitapID = Convert.ToInt32(txt_kitap_id.Text);
            Kitap HedefKitap = null;

            foreach (Kitap kitap in kitaplarım)
            {
                if (kitap.getkitapid() == kitapID)
                {
                    HedefKitap = kitap;
                }
            }

            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add(HedefKitap.getkitapid(), HedefKitap.getkitapisim(), HedefKitap.getyazar(), HedefKitap.getkitapdili(), HedefKitap.getyayinevi(), HedefKitap.gettur(), HedefKitap.getadet(), HedefKitap.getsayfasayisi(), HedefKitap.getbasimyili());
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_yenile_üye_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);

            foreach(Kitap HedefKitap in kitaplarım)
            {
                dataGridView1.Rows.Add(HedefKitap.getkitapid(), HedefKitap.getkitapisim(), HedefKitap.getyazar(), HedefKitap.getkitapdili(), HedefKitap.getyayinevi(), HedefKitap.gettur(), HedefKitap.getadet(),HedefKitap.getsayfasayisi(), HedefKitap.getbasimyili());
            }

        }
    }
    }

