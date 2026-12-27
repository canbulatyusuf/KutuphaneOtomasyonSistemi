namespace KütüphaneOtomasyon
{
    partial class Admin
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
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.isim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.soyisim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.olusturmatarihi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kullaniciadi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sifre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yetki = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label9 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.kitapid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapisim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KİTAPYAZAR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapdili = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yayınevi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tür = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sayfa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basımyılı = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_kitap_sil = new System.Windows.Forms.Button();
            this.btn_kitap_temizle = new System.Windows.Forms.Button();
            this.btn_kitap_güncelle = new System.Windows.Forms.Button();
            this.btn_kitap_ekle = new System.Windows.Forms.Button();
            this.txt_kitap_dil = new System.Windows.Forms.TextBox();
            this.txt_kitap_yazar = new System.Windows.Forms.TextBox();
            this.txt_kitap_adet = new System.Windows.Forms.TextBox();
            this.txt_kitap_tür = new System.Windows.Forms.TextBox();
            this.txt_kitap_yayinevi = new System.Windows.Forms.TextBox();
            this.txt_kitap_basim_yili = new System.Windows.Forms.TextBox();
            this.txt_kitap_sayfa = new System.Windows.Forms.TextBox();
            this.txt_kitap_İd = new System.Windows.Forms.TextBox();
            this.txt_kitap_isim = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_isim = new System.Windows.Forms.TextBox();
            this.txt_id = new System.Windows.Forms.TextBox();
            this.txt_kullanici_adi = new System.Windows.Forms.TextBox();
            this.txt_sifre = new System.Windows.Forms.TextBox();
            this.txt_yetki = new System.Windows.Forms.TextBox();
            this.txt_soyisim = new System.Windows.Forms.TextBox();
            this.txt_olusturma_tarihi = new System.Windows.Forms.MaskedTextBox();
            this.grp_bx_üye_isimleri = new System.Windows.Forms.GroupBox();
            this.btn_sil = new System.Windows.Forms.Button();
            this.btn_temizle = new System.Windows.Forms.Button();
            this.btn_güncelle = new System.Windows.Forms.Button();
            this.btn_ekle = new System.Windows.Forms.Button();
            this.btn_ara = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btn_yenile = new System.Windows.Forms.Button();
            this.btn_ara_kitap = new System.Windows.Forms.Button();
            this.btn_yenileKitap = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.btn_çıkış = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.grp_bx_üye_isimleri.SuspendLayout();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(880, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(110, 27);
            this.label8.TabIndex = 1;
            this.label8.Text = "KİTAPLAR";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.isim,
            this.soyisim,
            this.olusturmatarihi,
            this.kullaniciadi,
            this.sifre,
            this.yetki});
            this.dataGridView1.Location = new System.Drawing.Point(12, 99);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(512, 191);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // id
            // 
            this.id.HeaderText = "ID";
            this.id.MinimumWidth = 6;
            this.id.Name = "id";
            // 
            // isim
            // 
            this.isim.HeaderText = "İSİM";
            this.isim.MinimumWidth = 6;
            this.isim.Name = "isim";
            // 
            // soyisim
            // 
            this.soyisim.HeaderText = "SOYİSİM";
            this.soyisim.MinimumWidth = 6;
            this.soyisim.Name = "soyisim";
            // 
            // olusturmatarihi
            // 
            this.olusturmatarihi.HeaderText = "OLUŞTURMA TARİHİ";
            this.olusturmatarihi.MinimumWidth = 6;
            this.olusturmatarihi.Name = "olusturmatarihi";
            // 
            // kullaniciadi
            // 
            this.kullaniciadi.HeaderText = "KULLANICI ADI";
            this.kullaniciadi.MinimumWidth = 6;
            this.kullaniciadi.Name = "kullaniciadi";
            // 
            // sifre
            // 
            this.sifre.HeaderText = "ŞİFRE";
            this.sifre.MinimumWidth = 6;
            this.sifre.Name = "sifre";
            // 
            // yetki
            // 
            this.yetki.HeaderText = "YETKİ";
            this.yetki.MinimumWidth = 6;
            this.yetki.Name = "yetki";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Arial Narrow", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(241, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(88, 27);
            this.label9.TabIndex = 1;
            this.label9.Text = "KİŞİLER";
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView2.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.kitapid,
            this.kitapisim,
            this.KİTAPYAZAR,
            this.kitapdili,
            this.yayınevi,
            this.tür,
            this.adet,
            this.sayfa,
            this.basımyılı});
            this.dataGridView2.Location = new System.Drawing.Point(553, 99);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersVisible = false;
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.Size = new System.Drawing.Size(779, 191);
            this.dataGridView2.TabIndex = 3;
            this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // kitapid
            // 
            this.kitapid.HeaderText = "KİTAP ID";
            this.kitapid.MinimumWidth = 6;
            this.kitapid.Name = "kitapid";
            // 
            // kitapisim
            // 
            this.kitapisim.HeaderText = "KİTAP İSİM";
            this.kitapisim.MinimumWidth = 6;
            this.kitapisim.Name = "kitapisim";
            // 
            // KİTAPYAZAR
            // 
            this.KİTAPYAZAR.HeaderText = "KİTAP YAZAR";
            this.KİTAPYAZAR.MinimumWidth = 6;
            this.KİTAPYAZAR.Name = "KİTAPYAZAR";
            // 
            // kitapdili
            // 
            this.kitapdili.HeaderText = "KİTAP DİLİ";
            this.kitapdili.MinimumWidth = 6;
            this.kitapdili.Name = "kitapdili";
            // 
            // yayınevi
            // 
            this.yayınevi.HeaderText = "YAYIN EVİ";
            this.yayınevi.MinimumWidth = 6;
            this.yayınevi.Name = "yayınevi";
            // 
            // tür
            // 
            this.tür.HeaderText = "TÜR";
            this.tür.MinimumWidth = 6;
            this.tür.Name = "tür";
            // 
            // adet
            // 
            this.adet.HeaderText = "ADET";
            this.adet.MinimumWidth = 6;
            this.adet.Name = "adet";
            // 
            // sayfa
            // 
            this.sayfa.HeaderText = "SAYFA";
            this.sayfa.MinimumWidth = 6;
            this.sayfa.Name = "sayfa";
            // 
            // basımyılı
            // 
            this.basımyılı.HeaderText = "BASIM YILI";
            this.basımyılı.MinimumWidth = 6;
            this.basımyılı.Name = "basımyılı";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(this.btn_kitap_sil);
            this.groupBox2.Controls.Add(this.btn_kitap_temizle);
            this.groupBox2.Controls.Add(this.btn_kitap_güncelle);
            this.groupBox2.Controls.Add(this.btn_kitap_ekle);
            this.groupBox2.Controls.Add(this.txt_kitap_dil);
            this.groupBox2.Controls.Add(this.txt_kitap_yazar);
            this.groupBox2.Controls.Add(this.txt_kitap_adet);
            this.groupBox2.Controls.Add(this.txt_kitap_tür);
            this.groupBox2.Controls.Add(this.txt_kitap_yayinevi);
            this.groupBox2.Controls.Add(this.txt_kitap_basim_yili);
            this.groupBox2.Controls.Add(this.txt_kitap_sayfa);
            this.groupBox2.Controls.Add(this.txt_kitap_İd);
            this.groupBox2.Controls.Add(this.txt_kitap_isim);
            this.groupBox2.Controls.Add(this.label26);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.label25);
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Controls.Add(this.label24);
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Controls.Add(this.label21);
            this.groupBox2.Controls.Add(this.label22);
            this.groupBox2.Controls.Add(this.label23);
            this.groupBox2.Location = new System.Drawing.Point(553, 306);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(779, 551);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Kitap İşlemleri";
            // 
            // btn_kitap_sil
            // 
            this.btn_kitap_sil.BackColor = System.Drawing.Color.SlateGray;
            this.btn_kitap_sil.FlatAppearance.BorderSize = 0;
            this.btn_kitap_sil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_kitap_sil.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_kitap_sil.ForeColor = System.Drawing.Color.White;
            this.btn_kitap_sil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_kitap_sil.ImageKey = "remove.png";
            this.btn_kitap_sil.Location = new System.Drawing.Point(155, 356);
            this.btn_kitap_sil.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_kitap_sil.Name = "btn_kitap_sil";
            this.btn_kitap_sil.Size = new System.Drawing.Size(499, 52);
            this.btn_kitap_sil.TabIndex = 2;
            this.btn_kitap_sil.Text = "Sil";
            this.btn_kitap_sil.UseVisualStyleBackColor = false;
            this.btn_kitap_sil.Click += new System.EventHandler(this.btn_kitap_sil_Click);
            // 
            // btn_kitap_temizle
            // 
            this.btn_kitap_temizle.BackColor = System.Drawing.Color.SlateGray;
            this.btn_kitap_temizle.FlatAppearance.BorderSize = 0;
            this.btn_kitap_temizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_kitap_temizle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_kitap_temizle.ForeColor = System.Drawing.Color.White;
            this.btn_kitap_temizle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_kitap_temizle.ImageIndex = 0;
            this.btn_kitap_temizle.Location = new System.Drawing.Point(155, 473);
            this.btn_kitap_temizle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_kitap_temizle.Name = "btn_kitap_temizle";
            this.btn_kitap_temizle.Size = new System.Drawing.Size(499, 52);
            this.btn_kitap_temizle.TabIndex = 2;
            this.btn_kitap_temizle.Text = "Temizle";
            this.btn_kitap_temizle.UseVisualStyleBackColor = false;
            this.btn_kitap_temizle.Click += new System.EventHandler(this.btn_kitap_temizle_Click);
            // 
            // btn_kitap_güncelle
            // 
            this.btn_kitap_güncelle.BackColor = System.Drawing.Color.SlateGray;
            this.btn_kitap_güncelle.FlatAppearance.BorderSize = 0;
            this.btn_kitap_güncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_kitap_güncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_kitap_güncelle.ForeColor = System.Drawing.Color.White;
            this.btn_kitap_güncelle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_kitap_güncelle.ImageIndex = 1;
            this.btn_kitap_güncelle.Location = new System.Drawing.Point(155, 414);
            this.btn_kitap_güncelle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_kitap_güncelle.Name = "btn_kitap_güncelle";
            this.btn_kitap_güncelle.Size = new System.Drawing.Size(499, 52);
            this.btn_kitap_güncelle.TabIndex = 2;
            this.btn_kitap_güncelle.Text = "Güncelle";
            this.btn_kitap_güncelle.UseVisualStyleBackColor = false;
            this.btn_kitap_güncelle.Click += new System.EventHandler(this.btn_kitap_güncelle_Click);
            // 
            // btn_kitap_ekle
            // 
            this.btn_kitap_ekle.BackColor = System.Drawing.Color.SlateGray;
            this.btn_kitap_ekle.FlatAppearance.BorderSize = 0;
            this.btn_kitap_ekle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_kitap_ekle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_kitap_ekle.ForeColor = System.Drawing.Color.White;
            this.btn_kitap_ekle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_kitap_ekle.ImageIndex = 3;
            this.btn_kitap_ekle.Location = new System.Drawing.Point(155, 298);
            this.btn_kitap_ekle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_kitap_ekle.Name = "btn_kitap_ekle";
            this.btn_kitap_ekle.Size = new System.Drawing.Size(499, 52);
            this.btn_kitap_ekle.TabIndex = 2;
            this.btn_kitap_ekle.Text = "Ekle";
            this.btn_kitap_ekle.UseVisualStyleBackColor = false;
            this.btn_kitap_ekle.Click += new System.EventHandler(this.btn_kitap_ekle_Click);
            // 
            // txt_kitap_dil
            // 
            this.txt_kitap_dil.Location = new System.Drawing.Point(175, 146);
            this.txt_kitap_dil.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_kitap_dil.Name = "txt_kitap_dil";
            this.txt_kitap_dil.Size = new System.Drawing.Size(208, 22);
            this.txt_kitap_dil.TabIndex = 2;
            // 
            // txt_kitap_yazar
            // 
            this.txt_kitap_yazar.Location = new System.Drawing.Point(175, 111);
            this.txt_kitap_yazar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_kitap_yazar.Name = "txt_kitap_yazar";
            this.txt_kitap_yazar.Size = new System.Drawing.Size(208, 22);
            this.txt_kitap_yazar.TabIndex = 2;
            // 
            // txt_kitap_adet
            // 
            this.txt_kitap_adet.Location = new System.Drawing.Point(553, 80);
            this.txt_kitap_adet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_kitap_adet.Name = "txt_kitap_adet";
            this.txt_kitap_adet.Size = new System.Drawing.Size(208, 22);
            this.txt_kitap_adet.TabIndex = 6;
            // 
            // txt_kitap_tür
            // 
            this.txt_kitap_tür.Location = new System.Drawing.Point(553, 44);
            this.txt_kitap_tür.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_kitap_tür.Name = "txt_kitap_tür";
            this.txt_kitap_tür.Size = new System.Drawing.Size(208, 22);
            this.txt_kitap_tür.TabIndex = 5;
            // 
            // txt_kitap_yayinevi
            // 
            this.txt_kitap_yayinevi.Location = new System.Drawing.Point(175, 183);
            this.txt_kitap_yayinevi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_kitap_yayinevi.Name = "txt_kitap_yayinevi";
            this.txt_kitap_yayinevi.Size = new System.Drawing.Size(208, 22);
            this.txt_kitap_yayinevi.TabIndex = 4;
            // 
            // txt_kitap_basim_yili
            // 
            this.txt_kitap_basim_yili.Location = new System.Drawing.Point(553, 146);
            this.txt_kitap_basim_yili.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_kitap_basim_yili.Name = "txt_kitap_basim_yili";
            this.txt_kitap_basim_yili.Size = new System.Drawing.Size(208, 22);
            this.txt_kitap_basim_yili.TabIndex = 5;
            // 
            // txt_kitap_sayfa
            // 
            this.txt_kitap_sayfa.Location = new System.Drawing.Point(553, 113);
            this.txt_kitap_sayfa.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_kitap_sayfa.Name = "txt_kitap_sayfa";
            this.txt_kitap_sayfa.Size = new System.Drawing.Size(208, 22);
            this.txt_kitap_sayfa.TabIndex = 4;
            // 
            // txt_kitap_İd
            // 
            this.txt_kitap_İd.Location = new System.Drawing.Point(175, 49);
            this.txt_kitap_İd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_kitap_İd.Name = "txt_kitap_İd";
            this.txt_kitap_İd.Size = new System.Drawing.Size(208, 22);
            this.txt_kitap_İd.TabIndex = 0;
            // 
            // txt_kitap_isim
            // 
            this.txt_kitap_isim.Location = new System.Drawing.Point(175, 80);
            this.txt_kitap_isim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_kitap_isim.Name = "txt_kitap_isim";
            this.txt_kitap_isim.Size = new System.Drawing.Size(208, 22);
            this.txt_kitap_isim.TabIndex = 1;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label26.Location = new System.Drawing.Point(21, 183);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(80, 20);
            this.label26.TabIndex = 0;
            this.label26.Text = "Yayınevi: ";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label17.Location = new System.Drawing.Point(21, 149);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(40, 20);
            this.label17.TabIndex = 0;
            this.label17.Text = "Dil: ";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label25.Location = new System.Drawing.Point(411, 80);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(53, 20);
            this.label25.TabIndex = 0;
            this.label25.Text = "Adet: ";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label18.Location = new System.Drawing.Point(412, 114);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(61, 20);
            this.label18.TabIndex = 0;
            this.label18.Text = "Sayfa: ";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label24.Location = new System.Drawing.Point(412, 46);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(44, 20);
            this.label24.TabIndex = 0;
            this.label24.Text = "Tür: ";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label20.Location = new System.Drawing.Point(412, 149);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(92, 20);
            this.label20.TabIndex = 0;
            this.label20.Text = "Basım yılı: ";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label21.Location = new System.Drawing.Point(23, 82);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(93, 20);
            this.label21.TabIndex = 0;
            this.label21.Text = "Kitap isim: ";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label22.Location = new System.Drawing.Point(21, 113);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(98, 20);
            this.label22.TabIndex = 0;
            this.label22.Text = "Kitap yazar:";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label23.Location = new System.Drawing.Point(23, 50);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(36, 20);
            this.label23.TabIndex = 0;
            this.label23.Text = "ID: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(65, 50);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(36, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "ID: ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(63, 113);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Soyisim: ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(65, 82);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "İsim: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(65, 219);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Şifre: ";
            this.label4.Click += new System.EventHandler(this.label3_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(63, 254);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Yetki: ";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(63, 181);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Kullanıcı adı:";
            this.label2.Click += new System.EventHandler(this.label3_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(63, 146);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Oluşturma Tarihi: ";
            // 
            // txt_isim
            // 
            this.txt_isim.Location = new System.Drawing.Point(217, 80);
            this.txt_isim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_isim.Name = "txt_isim";
            this.txt_isim.Size = new System.Drawing.Size(208, 22);
            this.txt_isim.TabIndex = 1;
            // 
            // txt_id
            // 
            this.txt_id.Location = new System.Drawing.Point(217, 49);
            this.txt_id.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_id.Name = "txt_id";
            this.txt_id.Size = new System.Drawing.Size(208, 22);
            this.txt_id.TabIndex = 0;
            this.txt_id.TextChanged += new System.EventHandler(this.txt_id_TextChanged);
            // 
            // txt_kullanici_adi
            // 
            this.txt_kullanici_adi.Location = new System.Drawing.Point(217, 181);
            this.txt_kullanici_adi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_kullanici_adi.Name = "txt_kullanici_adi";
            this.txt_kullanici_adi.Size = new System.Drawing.Size(208, 22);
            this.txt_kullanici_adi.TabIndex = 4;
            // 
            // txt_sifre
            // 
            this.txt_sifre.Location = new System.Drawing.Point(217, 217);
            this.txt_sifre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_sifre.Name = "txt_sifre";
            this.txt_sifre.Size = new System.Drawing.Size(208, 22);
            this.txt_sifre.TabIndex = 5;
            // 
            // txt_yetki
            // 
            this.txt_yetki.Location = new System.Drawing.Point(217, 254);
            this.txt_yetki.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_yetki.Name = "txt_yetki";
            this.txt_yetki.Size = new System.Drawing.Size(208, 22);
            this.txt_yetki.TabIndex = 6;
            // 
            // txt_soyisim
            // 
            this.txt_soyisim.Location = new System.Drawing.Point(217, 111);
            this.txt_soyisim.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_soyisim.Name = "txt_soyisim";
            this.txt_soyisim.Size = new System.Drawing.Size(208, 22);
            this.txt_soyisim.TabIndex = 2;
            // 
            // txt_olusturma_tarihi
            // 
            this.txt_olusturma_tarihi.Location = new System.Drawing.Point(217, 146);
            this.txt_olusturma_tarihi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_olusturma_tarihi.Mask = "00/00/0000";
            this.txt_olusturma_tarihi.Name = "txt_olusturma_tarihi";
            this.txt_olusturma_tarihi.Size = new System.Drawing.Size(208, 22);
            this.txt_olusturma_tarihi.TabIndex = 3;
            this.txt_olusturma_tarihi.ValidatingType = typeof(System.DateTime);
            // 
            // grp_bx_üye_isimleri
            // 
            this.grp_bx_üye_isimleri.BackColor = System.Drawing.Color.White;
            this.grp_bx_üye_isimleri.Controls.Add(this.txt_olusturma_tarihi);
            this.grp_bx_üye_isimleri.Controls.Add(this.btn_sil);
            this.grp_bx_üye_isimleri.Controls.Add(this.btn_temizle);
            this.grp_bx_üye_isimleri.Controls.Add(this.btn_güncelle);
            this.grp_bx_üye_isimleri.Controls.Add(this.btn_ekle);
            this.grp_bx_üye_isimleri.Controls.Add(this.txt_soyisim);
            this.grp_bx_üye_isimleri.Controls.Add(this.txt_yetki);
            this.grp_bx_üye_isimleri.Controls.Add(this.txt_sifre);
            this.grp_bx_üye_isimleri.Controls.Add(this.txt_kullanici_adi);
            this.grp_bx_üye_isimleri.Controls.Add(this.txt_id);
            this.grp_bx_üye_isimleri.Controls.Add(this.txt_isim);
            this.grp_bx_üye_isimleri.Controls.Add(this.label1);
            this.grp_bx_üye_isimleri.Controls.Add(this.label2);
            this.grp_bx_üye_isimleri.Controls.Add(this.label3);
            this.grp_bx_üye_isimleri.Controls.Add(this.label4);
            this.grp_bx_üye_isimleri.Controls.Add(this.label5);
            this.grp_bx_üye_isimleri.Controls.Add(this.label6);
            this.grp_bx_üye_isimleri.Controls.Add(this.label7);
            this.grp_bx_üye_isimleri.Location = new System.Drawing.Point(12, 306);
            this.grp_bx_üye_isimleri.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grp_bx_üye_isimleri.Name = "grp_bx_üye_isimleri";
            this.grp_bx_üye_isimleri.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grp_bx_üye_isimleri.Size = new System.Drawing.Size(512, 551);
            this.grp_bx_üye_isimleri.TabIndex = 0;
            this.grp_bx_üye_isimleri.TabStop = false;
            this.grp_bx_üye_isimleri.Text = "Üye İşlemleri";
            this.grp_bx_üye_isimleri.Enter += new System.EventHandler(this.grp_bx_üye_isimleri_Enter);
            // 
            // btn_sil
            // 
            this.btn_sil.BackColor = System.Drawing.Color.SlateGray;
            this.btn_sil.FlatAppearance.BorderSize = 0;
            this.btn_sil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_sil.ForeColor = System.Drawing.Color.White;
            this.btn_sil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_sil.ImageIndex = 2;
            this.btn_sil.Location = new System.Drawing.Point(103, 358);
            this.btn_sil.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_sil.Name = "btn_sil";
            this.btn_sil.Size = new System.Drawing.Size(307, 52);
            this.btn_sil.TabIndex = 2;
            this.btn_sil.Text = "Sil";
            this.btn_sil.UseVisualStyleBackColor = false;
            this.btn_sil.Click += new System.EventHandler(this.btn_sil_Click);
            // 
            // btn_temizle
            // 
            this.btn_temizle.BackColor = System.Drawing.Color.SlateGray;
            this.btn_temizle.FlatAppearance.BorderSize = 0;
            this.btn_temizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_temizle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_temizle.ForeColor = System.Drawing.Color.White;
            this.btn_temizle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_temizle.ImageIndex = 0;
            this.btn_temizle.Location = new System.Drawing.Point(103, 475);
            this.btn_temizle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_temizle.Name = "btn_temizle";
            this.btn_temizle.Size = new System.Drawing.Size(307, 52);
            this.btn_temizle.TabIndex = 2;
            this.btn_temizle.Text = "Temizle";
            this.btn_temizle.UseVisualStyleBackColor = false;
            this.btn_temizle.Click += new System.EventHandler(this.btn_temizle_Click);
            // 
            // btn_güncelle
            // 
            this.btn_güncelle.BackColor = System.Drawing.Color.SlateGray;
            this.btn_güncelle.FlatAppearance.BorderSize = 0;
            this.btn_güncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_güncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_güncelle.ForeColor = System.Drawing.Color.White;
            this.btn_güncelle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_güncelle.ImageIndex = 1;
            this.btn_güncelle.Location = new System.Drawing.Point(103, 416);
            this.btn_güncelle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_güncelle.Name = "btn_güncelle";
            this.btn_güncelle.Size = new System.Drawing.Size(307, 52);
            this.btn_güncelle.TabIndex = 2;
            this.btn_güncelle.Text = "Güncelle";
            this.btn_güncelle.UseVisualStyleBackColor = false;
            this.btn_güncelle.Click += new System.EventHandler(this.btn_güncelle_Click);
            // 
            // btn_ekle
            // 
            this.btn_ekle.BackColor = System.Drawing.Color.SlateGray;
            this.btn_ekle.FlatAppearance.BorderSize = 0;
            this.btn_ekle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ekle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ekle.ForeColor = System.Drawing.Color.White;
            this.btn_ekle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_ekle.ImageIndex = 3;
            this.btn_ekle.Location = new System.Drawing.Point(103, 300);
            this.btn_ekle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_ekle.Name = "btn_ekle";
            this.btn_ekle.Size = new System.Drawing.Size(307, 52);
            this.btn_ekle.TabIndex = 2;
            this.btn_ekle.Text = "Ekle";
            this.btn_ekle.UseVisualStyleBackColor = false;
            this.btn_ekle.Click += new System.EventHandler(this.btn_ekle_Click);
            // 
            // btn_ara
            // 
            this.btn_ara.BackColor = System.Drawing.SystemColors.MenuBar;
            this.btn_ara.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ara.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ara.Location = new System.Drawing.Point(346, 43);
            this.btn_ara.Name = "btn_ara";
            this.btn_ara.Size = new System.Drawing.Size(76, 38);
            this.btn_ara.TabIndex = 5;
            this.btn_ara.Text = "Ara";
            this.btn_ara.UseVisualStyleBackColor = false;
            this.btn_ara.Click += new System.EventHandler(this.btn_ara_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 53);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(303, 27);
            this.textBox1.TabIndex = 6;
            // 
            // btn_yenile
            // 
            this.btn_yenile.BackColor = System.Drawing.SystemColors.MenuBar;
            this.btn_yenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_yenile.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_yenile.Location = new System.Drawing.Point(441, 43);
            this.btn_yenile.Name = "btn_yenile";
            this.btn_yenile.Size = new System.Drawing.Size(83, 38);
            this.btn_yenile.TabIndex = 5;
            this.btn_yenile.Text = "Yenile";
            this.btn_yenile.UseVisualStyleBackColor = false;
            this.btn_yenile.Click += new System.EventHandler(this.btn_yenile_Click);
            // 
            // btn_ara_kitap
            // 
            this.btn_ara_kitap.BackColor = System.Drawing.SystemColors.MenuBar;
            this.btn_ara_kitap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ara_kitap.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ara_kitap.Location = new System.Drawing.Point(904, 44);
            this.btn_ara_kitap.Name = "btn_ara_kitap";
            this.btn_ara_kitap.Size = new System.Drawing.Size(74, 38);
            this.btn_ara_kitap.TabIndex = 5;
            this.btn_ara_kitap.Text = "Ara";
            this.btn_ara_kitap.UseVisualStyleBackColor = false;
            this.btn_ara_kitap.Click += new System.EventHandler(this.btn_ara_kitap_Click);
            // 
            // btn_yenileKitap
            // 
            this.btn_yenileKitap.BackColor = System.Drawing.SystemColors.MenuBar;
            this.btn_yenileKitap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_yenileKitap.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_yenileKitap.Location = new System.Drawing.Point(1003, 44);
            this.btn_yenileKitap.Name = "btn_yenileKitap";
            this.btn_yenileKitap.Size = new System.Drawing.Size(79, 38);
            this.btn_yenileKitap.TabIndex = 5;
            this.btn_yenileKitap.Text = "Yenile";
            this.btn_yenileKitap.UseVisualStyleBackColor = false;
            this.btn_yenileKitap.Click += new System.EventHandler(this.btn_yenileKitap_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(553, 51);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(320, 27);
            this.textBox2.TabIndex = 6;
            // 
            // btn_çıkış
            // 
            this.btn_çıkış.BackColor = System.Drawing.Color.Crimson;
            this.btn_çıkış.FlatAppearance.BorderSize = 0;
            this.btn_çıkış.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_çıkış.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_çıkış.ForeColor = System.Drawing.Color.White;
            this.btn_çıkış.Location = new System.Drawing.Point(1181, 32);
            this.btn_çıkış.Name = "btn_çıkış";
            this.btn_çıkış.Size = new System.Drawing.Size(151, 49);
            this.btn_çıkış.TabIndex = 7;
            this.btn_çıkış.Text = "Çıkış yap";
            this.btn_çıkış.UseVisualStyleBackColor = false;
            this.btn_çıkış.Click += new System.EventHandler(this.btn_çıkış_Click);
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1357, 930);
            this.Controls.Add(this.btn_çıkış);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btn_yenileKitap);
            this.Controls.Add(this.btn_ara_kitap);
            this.Controls.Add(this.btn_yenile);
            this.Controls.Add(this.btn_ara);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.grp_bx_üye_isimleri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin";
            this.Load += new System.EventHandler(this.Admin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.grp_bx_üye_isimleri.ResumeLayout(false);
            this.grp_bx_üye_isimleri.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn isim;
        private System.Windows.Forms.DataGridViewTextBoxColumn soyisim;
        private System.Windows.Forms.DataGridViewTextBoxColumn olusturmatarihi;
        private System.Windows.Forms.DataGridViewTextBoxColumn kullaniciadi;
        private System.Windows.Forms.DataGridViewTextBoxColumn sifre;
        private System.Windows.Forms.DataGridViewTextBoxColumn yetki;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_kitap_sil;
        private System.Windows.Forms.Button btn_kitap_temizle;
        private System.Windows.Forms.Button btn_kitap_güncelle;
        private System.Windows.Forms.Button btn_kitap_ekle;
        private System.Windows.Forms.TextBox txt_kitap_yazar;
        private System.Windows.Forms.TextBox txt_kitap_basim_yili;
        private System.Windows.Forms.TextBox txt_kitap_sayfa;
        private System.Windows.Forms.TextBox txt_kitap_İd;
        private System.Windows.Forms.TextBox txt_kitap_isim;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txt_kitap_dil;
        private System.Windows.Forms.TextBox txt_kitap_adet;
        private System.Windows.Forms.TextBox txt_kitap_tür;
        private System.Windows.Forms.TextBox txt_kitap_yayinevi;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_isim;
        private System.Windows.Forms.TextBox txt_id;
        private System.Windows.Forms.TextBox txt_kullanici_adi;
        private System.Windows.Forms.TextBox txt_sifre;
        private System.Windows.Forms.TextBox txt_yetki;
        private System.Windows.Forms.TextBox txt_soyisim;
        private System.Windows.Forms.Button btn_ekle;
        private System.Windows.Forms.Button btn_güncelle;
        private System.Windows.Forms.Button btn_temizle;
        private System.Windows.Forms.Button btn_sil;
        private System.Windows.Forms.MaskedTextBox txt_olusturma_tarihi;
        private System.Windows.Forms.GroupBox grp_bx_üye_isimleri;
        private System.Windows.Forms.Button btn_ara;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btn_yenile;
        private System.Windows.Forms.Button btn_ara_kitap;
        private System.Windows.Forms.Button btn_yenileKitap;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button btn_çıkış;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapid;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapisim;
        private System.Windows.Forms.DataGridViewTextBoxColumn KİTAPYAZAR;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapdili;
        private System.Windows.Forms.DataGridViewTextBoxColumn yayınevi;
        private System.Windows.Forms.DataGridViewTextBoxColumn tür;
        private System.Windows.Forms.DataGridViewTextBoxColumn adet;
        private System.Windows.Forms.DataGridViewTextBoxColumn sayfa;
        private System.Windows.Forms.DataGridViewTextBoxColumn basımyılı;
    }
}