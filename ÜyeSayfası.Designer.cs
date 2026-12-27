namespace KütüphaneOtomasyon
{
    partial class Üye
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
            this.btn_ara_üye = new System.Windows.Forms.Button();
            this.btn_yenile_üye = new System.Windows.Forms.Button();
            this.txt_kitap_id = new System.Windows.Forms.TextBox();
            this.btn_çıkış_üye = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.kitapid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapisim = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KİTAPYAZAR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kitapdili = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yayınevi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tür = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sayfa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.basımyılı = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_ara_üye
            // 
            this.btn_ara_üye.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_ara_üye.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ara_üye.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ara_üye.Location = new System.Drawing.Point(295, 103);
            this.btn_ara_üye.Name = "btn_ara_üye";
            this.btn_ara_üye.Size = new System.Drawing.Size(102, 41);
            this.btn_ara_üye.TabIndex = 0;
            this.btn_ara_üye.Text = "Ara";
            this.btn_ara_üye.UseVisualStyleBackColor = false;
            this.btn_ara_üye.Click += new System.EventHandler(this.btn_ara_üye_Click);
            // 
            // btn_yenile_üye
            // 
            this.btn_yenile_üye.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btn_yenile_üye.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_yenile_üye.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_yenile_üye.Location = new System.Drawing.Point(418, 103);
            this.btn_yenile_üye.Name = "btn_yenile_üye";
            this.btn_yenile_üye.Size = new System.Drawing.Size(108, 41);
            this.btn_yenile_üye.TabIndex = 0;
            this.btn_yenile_üye.Text = "Yenile";
            this.btn_yenile_üye.UseVisualStyleBackColor = false;
            this.btn_yenile_üye.Click += new System.EventHandler(this.btn_yenile_üye_Click);
            // 
            // txt_kitap_id
            // 
            this.txt_kitap_id.Location = new System.Drawing.Point(24, 107);
            this.txt_kitap_id.Multiline = true;
            this.txt_kitap_id.Name = "txt_kitap_id";
            this.txt_kitap_id.Size = new System.Drawing.Size(243, 30);
            this.txt_kitap_id.TabIndex = 1;
            this.txt_kitap_id.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btn_çıkış_üye
            // 
            this.btn_çıkış_üye.BackColor = System.Drawing.Color.Crimson;
            this.btn_çıkış_üye.FlatAppearance.BorderColor = System.Drawing.SystemColors.GrayText;
            this.btn_çıkış_üye.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_çıkış_üye.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_çıkış_üye.ForeColor = System.Drawing.Color.White;
            this.btn_çıkış_üye.Location = new System.Drawing.Point(852, 21);
            this.btn_çıkış_üye.Name = "btn_çıkış_üye";
            this.btn_çıkış_üye.Size = new System.Drawing.Size(132, 42);
            this.btn_çıkış_üye.TabIndex = 3;
            this.btn_çıkış_üye.Text = "Çıkış yap";
            this.btn_çıkış_üye.UseVisualStyleBackColor = false;
            this.btn_çıkış_üye.Click += new System.EventHandler(this.btn_çıkış_üye_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.kitapid,
            this.kitapisim,
            this.KİTAPYAZAR,
            this.kitapdili,
            this.yayınevi,
            this.tür,
            this.adet,
            this.sayfa,
            this.basımyılı});
            this.dataGridView1.Location = new System.Drawing.Point(12, 160);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(951, 358);
            this.dataGridView1.TabIndex = 4;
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
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SlateGray;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btn_çıkış_üye);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 75);
            this.panel1.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(40, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(162, 29);
            this.label1.TabIndex = 4;
            this.label1.Text = "ÜYE PANELİ";
            // 
            // Üye
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 571);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txt_kitap_id);
            this.Controls.Add(this.btn_yenile_üye);
            this.Controls.Add(this.btn_ara_üye);
            this.Name = "Üye";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Üye";
            this.Load += new System.EventHandler(this.Üye_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_ara_üye;
        private System.Windows.Forms.Button btn_yenile_üye;
        private System.Windows.Forms.TextBox txt_kitap_id;
        private System.Windows.Forms.Button btn_çıkış_üye;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapid;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapisim;
        private System.Windows.Forms.DataGridViewTextBoxColumn KİTAPYAZAR;
        private System.Windows.Forms.DataGridViewTextBoxColumn kitapdili;
        private System.Windows.Forms.DataGridViewTextBoxColumn yayınevi;
        private System.Windows.Forms.DataGridViewTextBoxColumn tür;
        private System.Windows.Forms.DataGridViewTextBoxColumn adet;
        private System.Windows.Forms.DataGridViewTextBoxColumn sayfa;
        private System.Windows.Forms.DataGridViewTextBoxColumn basımyılı;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
    }
}