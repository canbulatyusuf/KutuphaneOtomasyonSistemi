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
    public partial class Form1 : Form
    {
        List<Kişi> kisilerim=new List<Kişi> ();
        List<Kitap> kitaplarım =new List<Kitap> ();
        public Form1()
        {
            InitializeComponent();
        }

        private void lbl_sifre_Click(object sender, EventArgs e)
        {

        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            txt_kullanici_adi.Text = string.Empty;
            txt_sifre.Text = string.Empty;
        }

        

        private void btn_giris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_kullanici_adi.Text) ||
string.IsNullOrWhiteSpace(txt_sifre.Text))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz!");
                return;
            }
            string kullaniciadi, sifre = "";
            kullaniciadi = txt_kullanici_adi.Text;
            sifre=txt_sifre.Text;
            bool kontrol = false;


            foreach (Kişi k  in kisilerim)
            {
                if (kullaniciadi.ToLower() == k.getkullaniciadi() && sifre == k.getsifre() && k.getyetki() == "admin")
                {
                    //admin sayfasına yönlendir
                    Admin AdminSayfasi =new Admin(kisilerim,kitaplarım);
                    AdminSayfasi.Show();
                    this.Hide();
                    kontrol= true;
                    break;
                }
                else if (kullaniciadi.ToLower() == k.getkullaniciadi() && sifre.ToLower() == k.getsifre() && k.getyetki() == "üye")
                {
                    //üye sayfasına yönlendir
                    Üye UyeSayfasi =new Üye(kitaplarım);
                    UyeSayfasi.Show();
                    this.Hide();
                    kontrol = true;
                    break;

                }
                


                }
            if (!kontrol)
            {
                
                    MessageBox.Show("Hatalı giriş yapıldı!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
    
        }

        
               
        

        private void Form1_Load(object sender, EventArgs e)
        {
            kisilerim.Add(new Kişi(1, "Yusuf", "Canbulat", DateTime.Now, "yusuf", "AdminSifre", "admin"));
            kisilerim.Add(new Kişi(2, "Mehmet", "Çelebi", DateTime.Now, "mehmet", "123", "üye"));
            kisilerim.Add(new Kişi(3, "Ozan", "Cizdan", DateTime.Now, "ozan", "basak", "üye"));
            kisilerim.Add(new Kişi(4, "Ahmet", "Yılmaz", DateTime.Now, "ahmet", "482000", "üye"));
            kisilerim.Add(new Kişi(5, "Ayşe", "Demir", DateTime.Now, "ayse", "73123", "üye"));
            kisilerim.Add(new Kişi(6, "Emre", "Kaya", DateTime.Now, "emre", "gs1905", "üye"));
            kisilerim.Add(new Kişi(7, "Zeynep", "Şahin", DateTime.Now, "zeynep", "zZz743", "üye"));
            kisilerim.Add(new Kişi(8, "Burak", "Çelik", DateTime.Now, "burak", "78999999", "üye"));
            kisilerim.Add(new Kişi(9, "Elif", "Yıldız", DateTime.Now, "elif", "ElİfFfFf89", "üye"));
            kisilerim.Add(new Kişi(10, "Can", "Öztürk", DateTime.Now, "can", "44778ğ@", "üye"));
            kisilerim.Add(new Kişi(11, "Mert", "Aydın", DateTime.Now, "mert", "7536871", "üye"));
            kisilerim.Add(new Kişi(12, "Ece", "Arslan", DateTime.Now, "ece", "762", "üye"));
            kisilerim.Add(new Kişi(13, "Kerem", "Doğan", DateTime.Now, "kerem", "kereeeM456", "üye"));
            kisilerim.Add(new Kişi(14, "Deniz", "Kurt", DateTime.Now, "deniz", "AaAüÜü__", "üye"));
            kisilerim.Add(new Kişi(15, "Berk", "Koç", DateTime.Now, "berk", "_berk_", "üye"));
            kisilerim.Add(new Kişi(16, "Sude", "Aksoy", DateTime.Now, "sude", "AaAaA78239", "üye"));
            kisilerim.Add(new Kişi(17, "Onur", "Polat", DateTime.Now, "onur", "1735", "üye"));
            kisilerim.Add(new Kişi(18, "İrem", "Kılıç", DateTime.Now, "irem", "457831çÇ", "üye"));
            kisilerim.Add(new Kişi(19, "Mustafa", "Koca", DateTime.Now, "mustafa", "mstf38", "üye"));
            kisilerim.Add(new Kişi(20, "Gökçe", "Yıldırım", DateTime.Now, "gokce", "Gkc_34", "üye"));
            kisilerim.Add(new Kişi(21, "İsmail", "Çolak", DateTime.Now, "ismail", "fb1907", "üye"));
            kisilerim.Add(new Kişi(22, "Bilge", "Öztürk", DateTime.Now, "bilge", "Blg_06", "üye"));
            kisilerim.Add(new Kişi(23, "Alparslan", "Korkut", DateTime.Now, "alparslan", "alp1071", "üye"));
            kisilerim.Add(new Kişi(24, "Hatice", "Bayram", DateTime.Now, "hatice", "htc_61", "üye"));
            kisilerim.Add(new Kişi(25, "Oğuzhan", "Kılıç", DateTime.Now, "oguzhan", "ogz1905", "üye"));
            kisilerim.Add(new Kişi(26, "Zeliha", "Yalçınkaya", DateTime.Now, "zeliha", "19982004", "üye"));
            kisilerim.Add(new Kişi(27, "Kürşat", "Bozkurt", DateTime.Now, "kursat", "krst40", "üye"));
            kisilerim.Add(new Kişi(28, "Şeyma", "Kır", DateTime.Now, "seyma", "Şym992", "üye"));
            kisilerim.Add(new Kişi(29, "Yunus", "Karataş", DateTime.Now, "yunus", "yns0606", "üye"));
            kisilerim.Add(new Kişi(30, "Asena", "Kaya", DateTime.Now, "asena", "Asn_1923", "üye"));
            kisilerim.Add(new Kişi(31, "Hüseyin", "Gündoğdu", DateTime.Now, "huseyin", "hsn_35", "üye"));
            kisilerim.Add(new Kişi(32, "Büşra", "Sarıca", DateTime.Now, "busra", "Bşr456!", "üye"));
            kisilerim.Add(new Kişi(33, "Çağrı", "Koç", DateTime.Now, "cagri", "cgr6161", "üye"));
            kisilerim.Add(new Kişi(34, "Meryem", "Özdemir", DateTime.Now, "meryem", "mry1453", "üye"));
            kisilerim.Add(new Kişi(35, "Metehan", "Şahin", DateTime.Now, "metehan", "mth1907", "üye"));
            kisilerim.Add(new Kişi(36, "Dilek", "Kandemir", DateTime.Now, "dilek", "dlk_09", "üye"));
            kisilerim.Add(new Kişi(37, "Kadir", "Uysal", DateTime.Now, "kadir", "kdr8520", "üye"));
            kisilerim.Add(new Kişi(38, "Aybike", "Doğan", DateTime.Now, "aybike", "Aybk_9", "üye"));
            kisilerim.Add(new Kişi(39, "Osman", "Kılınç", DateTime.Now, "osman", "osm1616", "üye"));
            kisilerim.Add(new Kişi(40, "Ilgın", "Kara", DateTime.Now, "ilgin", "ilgn44", "üye"));
            kisilerim.Add(new Kişi(41, "Timur", "Demir", DateTime.Now, "timur", "tmr789", "üye"));
            kisilerim.Add(new Kişi(42, "Songül", "Avşar", DateTime.Now, "songul", "Sngl74", "üye"));
            kisilerim.Add(new Kişi(43, "İbrahim", "Taşkın", DateTime.Now, "ibrahim", "ibo_27", "üye"));
            kisilerim.Add(new Kişi(44, "Bengü", "Yıldız", DateTime.Now, "bengu", "Bng321*", "üye"));
            kisilerim.Add(new Kişi(45, "Recep", "Pehlivan", DateTime.Now, "recep", "rcp5353", "üye"));
            kisilerim.Add(new Kişi(46, "Öykü", "Bulut", DateTime.Now, "oyku", "Oyk654", "üye"));
            kisilerim.Add(new Kişi(47, "Kutay", "Keskin", DateTime.Now, "kutay", "kty0909", "üye"));
            kisilerim.Add(new Kişi(48, "Filiz", "Çevik", DateTime.Now, "filiz", "Flz*34", "üye"));
            kisilerim.Add(new Kişi(49, "Süleyman", "Koçak", DateTime.Now, "suleyman", "slmn44", "üye"));
            kisilerim.Add(new Kişi(50, "Umay", "Arslan", DateTime.Now, "umay", "Umy_35", "üye"));
            kisilerim.Add(new Kişi(51, "Metin", "Gürbüz", DateTime.Now, "metin", "mtn753", "üye"));
            kisilerim.Add(new Kişi(52, "Betül", "Karabacak", DateTime.Now, "betul", "Btl951?", "üye"));
            kisilerim.Add(new Kişi(53, "Tuğrul", "Aksoy", DateTime.Now, "tugrul", "tgrl55", "üye"));
            kisilerim.Add(new Kişi(54, "Sevgi", "Başaran", DateTime.Now, "sevgi", "Svg1988", "üye"));
            kisilerim.Add(new Kişi(55, "Yasin", "Türkmen", DateTime.Now, "yasin", "ysn_19", "üye"));
            kisilerim.Add(new Kişi(56, "İdil", "Kurt", DateTime.Now, "idil", "idl951", "üye"));
            kisilerim.Add(new Kişi(57, "Ramazan", "Tuncel", DateTime.Now, "ramazan", "424242", "üye"));
            kisilerim.Add(new Kişi(58, "Nurcan", "Dönmez", DateTime.Now, "nurcan", "nrcn_81", "üye"));
            kisilerim.Add(new Kişi(59, "Atilla", "Yılmaz", DateTime.Now, "atilla", "atl456", "üye"));
            kisilerim.Add(new Kişi(60, "Gülşen", "Eroğlu", DateTime.Now, "gulsen", "Glşn90", "üye"));
            kisilerim.Add(new Kişi(61, "Erdal", "Boz", DateTime.Now, "erdal", "erd6543", "üye"));
            kisilerim.Add(new Kişi(62, "Almıla", "Turan", DateTime.Now, "almila", "Alml_7", "üye"));
            kisilerim.Add(new Kişi(63, "Halil", "Ekinci", DateTime.Now, "halil", "hll6363", "üye"));
            kisilerim.Add(new Kişi(64, "Yasemin", "Özkaya", DateTime.Now, "yasemin", "ysm357", "üye"));
            kisilerim.Add(new Kişi(65, "Batu", "Yücel", DateTime.Now, "batu", "bt_1903", "üye"));
            kisilerim.Add(new Kişi(66, "Aynur", "Canpolat", DateTime.Now, "aynur", "Aynr_1", "üye"));
            kisilerim.Add(new Kişi(67, "Ömer", "Bakır", DateTime.Now, "omer", "omr2002", "üye"));
            kisilerim.Add(new Kişi(68, "Tomris", "Çelik", DateTime.Now, "tomris", "Tmrs*8", "üye"));
            kisilerim.Add(new Kişi(69, "Salih", "Göktaş", DateTime.Now, "salih", "slh4848", "üye"));
            kisilerim.Add(new Kişi(70, "Nurgül", "Demirci", DateTime.Now, "nurgul", "Nrgl_7", "üye"));
            kisilerim.Add(new Kişi(71, "Göktürk", "Aslan", DateTime.Now, "gokturk", "gktrk1", "üye"));
            kisilerim.Add(new Kişi(72, "Şerife", "Uğur", DateTime.Now, "serife", "Şrf1995", "üye"));
            kisilerim.Add(new Kişi(73, "Tuncay", "Kızılkaya", DateTime.Now, "tuncay", "tncy55", "üye"));
            kisilerim.Add(new Kişi(74, "Eylül", "Avcı", DateTime.Now, "eylul", "eyl_2026", "üye"));
            kisilerim.Add(new Kişi(75, "Bekir", "Özcan", DateTime.Now, "bekir", "bkr3333", "üye"));
            kisilerim.Add(new Kişi(76, "Hülya", "Sağlam", DateTime.Now, "hulya", "Hly654*", "üye"));
            kisilerim.Add(new Kişi(77, "Kaan", "Güneş", DateTime.Now, "kaan", "kn8520", "üye"));
            kisilerim.Add(new Kişi(78, "Melek", "Arıkan", DateTime.Now, "melek", "mlk_07", "üye"));
            kisilerim.Add(new Kişi(79, "Cengiz", "Akyüz", DateTime.Now, "cengiz", "cngz24", "üye"));
            kisilerim.Add(new Kişi(80, "Bumin", "Aydın", DateTime.Now, "bumin", "bmn_01", "üye"));
            kisilerim.Add(new Kişi(81, "Zafer", "Üstün", DateTime.Now, "zafer", "zfr1923", "üye"));
            kisilerim.Add(new Kişi(82, "Canan", "Bilir", DateTime.Now, "canan", "cnn_88", "üye"));
            kisilerim.Add(new Kişi(83, "Ferhat", "Güneşer", DateTime.Now, "ferhat", "frht21", "üye"));
            kisilerim.Add(new Kişi(84, "Özlem", "Alkan", DateTime.Now, "ozlem", "Özlm41", "üye"));
            kisilerim.Add(new Kişi(85, "Koray", "Bilgin", DateTime.Now, "koray", "kry482", "üye"));
            kisilerim.Add(new Kişi(86, "Nermin", "Önal", DateTime.Now, "nermin", "nrmn12", "üye"));
            kisilerim.Add(new Kişi(87, "Kemal", "Çetinkaya", DateTime.Now, "kemal", "kml7890", "üye"));
            kisilerim.Add(new Kişi(88, "Reyhan", "Sarıgül", DateTime.Now, "reyhan", "Ryhn_9", "üye"));
            kisilerim.Add(new Kişi(89, "Orhan", "Güven", DateTime.Now, "orhan", "orhn67", "üye"));
            kisilerim.Add(new Kişi(90, "Tülay", "Akça", DateTime.Now, "tulay", "Tly_52", "üye"));
            kisilerim.Add(new Kişi(91, "Bayram", "Yıldırım", DateTime.Now, "bayram", "byrm03", "üye"));
            kisilerim.Add(new Kişi(92, "Arzu", "Ergin", DateTime.Now, "arzu", "arz147*", "üye"));
            kisilerim.Add(new Kişi(93, "Mesut", "Yaman", DateTime.Now, "mesut", "mst_1903", "üye"));
            kisilerim.Add(new Kişi(94, "İlhan", "Topçu", DateTime.Now, "ilhan", "ilhn_60", "üye"));
            kisilerim.Add(new Kişi(95, "Harun", "Özbek", DateTime.Now, "harun", "hrn777", "üye"));




            kitaplarım.Add(new Kitap(1, "İçimizdeki Şeytan ", "Sabahattin Ali", "Türkçe", "Yapı Kredi Yayınları", "Roman", 100, 250, 2016));
            kitaplarım.Add(new Kitap(2, "Yaban", "Yakup Kadri Karaosmanoğlu", "Türkçe", "İletişim Yayıncılık", "Roman", 300, 225, 2021));
            kitaplarım.Add(new Kitap(3, "Tutunamayanlar", "Oğuz Atay", "Türkçe", "İletişim Yayıncılık", "Roman", 350, 760, 2015));
            kitaplarım.Add(new Kitap(4, "Kürk Mantolu Madonna", "Sabahattin Ali", "Türkçe", "Yapı Kredi Yayınları", "Roman", 200, 150, 2016));
            kitaplarım.Add(new Kitap(5, "Suç ve Ceza", "Fyodor Dostoyevski", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 150, 687, 2020));
            kitaplarım.Add(new Kitap(6, "Sefiller", "Victor Hugo", "Türkçe", "Can Yayınları", "Roman", 120, 1724, 2019));
            kitaplarım.Add(new Kitap(7, "1984", "George Orwell", "Türkçe", "Can Yayınları", "Distopya", 200, 352, 2022));
            kitaplarım.Add(new Kitap(8, "Hayvan Çiftliği", "George Orwell", "Türkçe", "Can Yayınları", "Roman", 180, 152, 2021));
            kitaplarım.Add(new Kitap(9, "Simyacı", "Paulo Coelho", "Türkçe", "Can Yayınları", "Roman", 250, 184, 2018));
            kitaplarım.Add(new Kitap(10, "Şeker Portakalı", "Jose Mauro de Vasconcelos", "Türkçe", "Can Yayınları", "Roman", 100, 200, 2017));
            kitaplarım.Add(new Kitap(11, "Küçük Prens", "Antoine de Saint-Exupery", "Türkçe", "Can Çocuk Yayınları", "Çocuk", 300, 112, 2020));
            kitaplarım.Add(new Kitap(12, "Beyaz Diş", "Jack London", "Türkçe", "İş Bankası Kültür Yayınları", "Macera", 150, 256, 2019));
            kitaplarım.Add(new Kitap(13, "Martin Eden", "Jack London", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 200, 520, 2021));
            kitaplarım.Add(new Kitap(14, "Dönüşüm", "Franz Kafka", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 250, 104, 2016));
            kitaplarım.Add(new Kitap(15, "Satranç", "Stefan Zweig", "Türkçe", "İş Bankası Kültür Yayınları", "Novella", 180, 96, 2018));
            kitaplarım.Add(new Kitap(16, "Olasılıksız", "Adam Fawer", "Türkçe", "April Yayıncılık", "Bilim Kurgu", 100, 475, 2022));
            kitaplarım.Add(new Kitap(17, "Kırmızı Pazartesi", "Gabriel Garcia Marquez", "Türkçe", "Can Yayınları", "Roman", 200, 112, 2019));
            kitaplarım.Add(new Kitap(18, "İnce Memed", "Yaşar Kemal", "Türkçe", "Yapı Kredi Yayınları", "Roman", 150, 436, 2017));
            kitaplarım.Add(new Kitap(19, "Çalıkuşu", "Reşat Nuri Güntekin", "Türkçe", "İnkılap Kitabevi", "Roman", 300, 544, 2020));
            kitaplarım.Add(new Kitap(20, "Aşk-ı Memnu", "Halit Ziya Uşaklıgil", "Türkçe", "Özgür Yayınları", "Roman", 100, 512, 2015));
            kitaplarım.Add(new Kitap(21, "Kuyucaklı Yusuf", "Sabahattin Ali", "Türkçe", "Yapı Kredi Yayınları", "Roman", 250, 222, 2018));
            kitaplarım.Add(new Kitap(22, "Dokuzuncu Hariciye Koğuşu", "Peyami Safa", "Türkçe", "Ötüken Neşriyat", "Roman", 200, 112, 2019));
            kitaplarım.Add(new Kitap(23, "Fahrenheit 451", "Ray Bradbury", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 150, 208, 2021));
            kitaplarım.Add(new Kitap(24, "Otomatik Portakal", "Anthony Burgess", "Türkçe", "İthaki Yayınları", "Distopya", 300, 208, 2022));
            kitaplarım.Add(new Kitap(25, "Cesur Yeni Dünya", "Aldous Huxley", "Türkçe", "İthaki Yayınları", "Distopya", 180, 272, 2020));
            kitaplarım.Add(new Kitap(26, "Dune", "Frank Herbert", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 220, 712, 2021));
            kitaplarım.Add(new Kitap(27, "Yüzüklerin Efendisi: Yüzük Kardeşliği", "J.R.R. Tolkien", "Türkçe", "Metis Yayınları", "Fantastik", 190, 496, 2019));
            kitaplarım.Add(new Kitap(28, "Hobbit", "J.R.R. Tolkien", "Türkçe", "İthaki Yayınları", "Fantastik", 250, 336, 2020));
            kitaplarım.Add(new Kitap(29, "Saatleri Ayarlama Enstitüsü", "Ahmet Hamdi Tanpınar", "Türkçe", "Dergah Yayınları", "Roman", 160, 382, 2018));
            kitaplarım.Add(new Kitap(30, "Huzur", "Ahmet Hamdi Tanpınar", "Türkçe", "Dergah Yayınları", "Roman", 140, 444, 2017));
            kitaplarım.Add(new Kitap(31, "Puslu Kıtalar Atlası", "İhsan Oktay Anar", "Türkçe", "İletişim Yayıncılık", "Roman", 210, 238, 2019));
            kitaplarım.Add(new Kitap(32, "Efrasiyab'ın Hikayeleri", "İhsan Oktay Anar", "Türkçe", "İletişim Yayıncılık", "Roman", 130, 246, 2018));
            kitaplarım.Add(new Kitap(33, "Serenad", "Zülfü Livaneli", "Türkçe", "Doğan Kitap", "Roman", 300, 484, 2021));
            kitaplarım.Add(new Kitap(34, "Kardeşimin Hikayesi", "Zülfü Livaneli", "Türkçe", "Doğan Kitap", "Roman", 220, 328, 2020));
            kitaplarım.Add(new Kitap(35, "Uçurtma Avcısı", "Khaled Hosseini", "Türkçe", "Everest Yayınları", "Roman", 280, 375, 2019));
            kitaplarım.Add(new Kitap(36, "Bin Muhteşem Güneş", "Khaled Hosseini", "Türkçe", "Everest Yayınları", "Roman", 240, 430, 2020));
            kitaplarım.Add(new Kitap(37, "Karamazov Kardeşler", "Fyodor Dostoyevski", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 110, 840, 2018));
            kitaplarım.Add(new Kitap(38, "Yeraltından Notlar", "Fyodor Dostoyevski", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 260, 160, 2021));
            kitaplarım.Add(new Kitap(39, "Budala", "Fyodor Dostoyevski", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 130, 650, 2019));
            kitaplarım.Add(new Kitap(40, "Anna Karenina", "Lev Tolstoy", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 120, 1062, 2020));
            kitaplarım.Add(new Kitap(41, "Savaş ve Barış", "Lev Tolstoy", "Türkçe", "İş Bankası Kültür Yayınları", "Tarihi Roman", 90, 1450, 2018));
            kitaplarım.Add(new Kitap(42, "İnsan Ne İle Yaşar?", "Lev Tolstoy", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 350, 112, 2022));
            kitaplarım.Add(new Kitap(43, "Bilinmeyen Bir Kadının Mektubu", "Stefan Zweig", "Türkçe", "İş Bankası Kültür Yayınları", "Novella", 320, 68, 2021));
            kitaplarım.Add(new Kitap(44, "Olağanüstü Bir Gece", "Stefan Zweig", "Türkçe", "İş Bankası Kültür Yayınları", "Novella", 290, 80, 2020));
            kitaplarım.Add(new Kitap(45, "Amok Koşucusu", "Stefan Zweig", "Türkçe", "İş Bankası Kültür Yayınları", "Novella", 270, 72, 2019));
            kitaplarım.Add(new Kitap(46, "Dava", "Franz Kafka", "Türkçe", "Can Yayınları", "Roman", 210, 256, 2018));
            kitaplarım.Add(new Kitap(47, "Şato", "Franz Kafka", "Türkçe", "Can Yayınları", "Roman", 150, 360, 2017));
            kitaplarım.Add(new Kitap(48, "Milena'ya Mektuplar", "Franz Kafka", "Türkçe", "Can Yayınları", "Mektup", 170, 392, 2020));
            kitaplarım.Add(new Kitap(49, "Yabancı", "Albert Camus", "Türkçe", "Can Yayınları", "Roman", 260, 112, 2021));
            kitaplarım.Add(new Kitap(50, "Veba", "Albert Camus", "Türkçe", "Can Yayınları", "Roman", 190, 296, 2020));
            kitaplarım.Add(new Kitap(51, "Tehlikeli Oyunlar", "Oğuz Atay", "Türkçe", "İletişim Yayıncılık", "Roman", 180, 479, 2018));
            kitaplarım.Add(new Kitap(52, "Korkuyu Beklerken", "Oğuz Atay", "Türkçe", "İletişim Yayıncılık", "Hikaye", 200, 202, 2019));
            kitaplarım.Add(new Kitap(53, "Bir Bilim Adamının Romanı", "Oğuz Atay", "Türkçe", "İletişim Yayıncılık", "Biyografi", 220, 270, 2020));
            kitaplarım.Add(new Kitap(54, "Anayurt Oteli", "Yusuf Atılgan", "Türkçe", "Can Yayınları", "Roman", 190, 128, 2019));
            kitaplarım.Add(new Kitap(55, "Aylak Adam", "Yusuf Atılgan", "Türkçe", "Can Yayınları", "Roman", 175, 160, 2018));
            kitaplarım.Add(new Kitap(56, "Benim Adım Kırmızı", "Orhan Pamuk", "Türkçe", "Yapı Kredi Yayınları", "Roman", 160, 472, 2020));
            kitaplarım.Add(new Kitap(57, "Masumiyet Müzesi", "Orhan Pamuk", "Türkçe", "Yapı Kredi Yayınları", "Roman", 185, 592, 2019));
            kitaplarım.Add(new Kitap(58, "Kara Kitap", "Orhan Pamuk", "Türkçe", "Yapı Kredi Yayınları", "Roman", 140, 464, 2017));
            kitaplarım.Add(new Kitap(59, "Kar", "Orhan Pamuk", "Türkçe", "Yapı Kredi Yayınları", "Roman", 155, 428, 2018));
            kitaplarım.Add(new Kitap(60, "Eylül", "Mehmet Rauf", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 230, 288, 2021));
            kitaplarım.Add(new Kitap(61, "Araba Sevdası", "Recaizade Mahmut Ekrem", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 210, 256, 2020));
            kitaplarım.Add(new Kitap(62, "Mai ve Siyah", "Halit Ziya Uşaklıgil", "Türkçe", "Özgür Yayınları", "Roman", 180, 352, 2018));
            kitaplarım.Add(new Kitap(63, "Fatih-Harbiye", "Peyami Safa", "Türkçe", "Ötüken Neşriyat", "Roman", 240, 144, 2019));
            kitaplarım.Add(new Kitap(64, "Yalnızız", "Peyami Safa", "Türkçe", "Ötüken Neşriyat", "Roman", 165, 412, 2017));
            kitaplarım.Add(new Kitap(65, "Matmazel Noraliya'nın Koltuğu", "Peyami Safa", "Türkçe", "Ötüken Neşriyat", "Roman", 190, 320, 2020));
            kitaplarım.Add(new Kitap(66, "Yaprak Dökümü", "Reşat Nuri Güntekin", "Türkçe", "İnkılap Kitabevi", "Roman", 270, 160, 2021));
            kitaplarım.Add(new Kitap(67, "Acımak", "Reşat Nuri Güntekin", "Türkçe", "İnkılap Kitabevi", "Roman", 250, 144, 2020));
            kitaplarım.Add(new Kitap(68, "Yeşil Gece", "Reşat Nuri Güntekin", "Türkçe", "İnkılap Kitabevi", "Roman", 190, 240, 2018));
            kitaplarım.Add(new Kitap(69, "Kiralık Konak", "Yakup Kadri Karaosmanoğlu", "Türkçe", "İletişim Yayıncılık", "Roman", 210, 224, 2019));
            kitaplarım.Add(new Kitap(70, "Sodom ve Gomore", "Yakup Kadri Karaosmanoğlu", "Türkçe", "İletişim Yayıncılık", "Roman", 175, 296, 2018));
            kitaplarım.Add(new Kitap(71, "Ankara", "Yakup Kadri Karaosmanoğlu", "Türkçe", "İletişim Yayıncılık", "Roman", 180, 248, 2020));
            kitaplarım.Add(new Kitap(72, "Sinekli Bakkal", "Halide Edip Adıvar", "Türkçe", "Can Yayınları", "Roman", 220, 448, 2021));
            kitaplarım.Add(new Kitap(73, "Ateşten Gömlek", "Halide Edip Adıvar", "Türkçe", "Can Yayınları", "Roman", 260, 224, 2020));
            kitaplarım.Add(new Kitap(74, "Vurun Kahpeye", "Halide Edip Adıvar", "Türkçe", "Can Yayınları", "Roman", 230, 192, 2019));
            kitaplarım.Add(new Kitap(75, "Devlet Ana", "Kemal Tahir", "Türkçe", "İthaki Yayınları", "Tarihi Roman", 140, 640, 2018));
            kitaplarım.Add(new Kitap(76, "Esir Şehrin İnsanları", "Kemal Tahir", "Türkçe", "İthaki Yayınları", "Roman", 150, 448, 2017));
            kitaplarım.Add(new Kitap(77, "Yorgun Savaşçı", "Kemal Tahir", "Türkçe", "İthaki Yayınları", "Roman", 160, 464, 2019));
            kitaplarım.Add(new Kitap(78, "Bereketli Topraklar Üzerinde", "Orhan Kemal", "Türkçe", "Everest Yayınları", "Roman", 190, 384, 2020));
            kitaplarım.Add(new Kitap(79, "Murtaza", "Orhan Kemal", "Türkçe", "Everest Yayınları", "Roman", 210, 320, 2021));
            kitaplarım.Add(new Kitap(80, "Hanımın Çiftliği", "Orhan Kemal", "Türkçe", "Everest Yayınları", "Roman", 175, 432, 2018));
            kitaplarım.Add(new Kitap(81, "Ağrıdağı Efsanesi", "Yaşar Kemal", "Türkçe", "Yapı Kredi Yayınları", "Roman", 240, 128, 2020));
            kitaplarım.Add(new Kitap(82, "Yer Demir Gök Bakır", "Yaşar Kemal", "Türkçe", "Yapı Kredi Yayınları", "Roman", 160, 404, 2019));
            kitaplarım.Add(new Kitap(83, "Teneke", "Yaşar Kemal", "Türkçe", "Yapı Kredi Yayınları", "Roman", 220, 112, 2021));
            kitaplarım.Add(new Kitap(84, "Semerkant", "Amin Maalouf", "Türkçe", "Yapı Kredi Yayınları", "Tarihi Roman", 250, 320, 2020));
            kitaplarım.Add(new Kitap(85, "Doğunun Limanları", "Amin Maalouf", "Türkçe", "Yapı Kredi Yayınları", "Roman", 190, 208, 2019));
            kitaplarım.Add(new Kitap(86, "Afrikalı Leo", "Amin Maalouf", "Türkçe", "Yapı Kredi Yayınları", "Tarihi Roman", 170, 344, 2018));
            kitaplarım.Add(new Kitap(87, "Yüzyıllık Yalnızlık", "Gabriel Garcia Marquez", "Türkçe", "Can Yayınları", "Roman", 210, 464, 2021));
            kitaplarım.Add(new Kitap(88, "Kolera Günlerinde Aşk", "Gabriel Garcia Marquez", "Türkçe", "Can Yayınları", "Roman", 180, 432, 2020));
            kitaplarım.Add(new Kitap(89, "Körlük", "Jose Saramago", "Türkçe", "Kırmızı Kedi Yayınevi", "Roman", 270, 336, 2021));
            kitaplarım.Add(new Kitap(90, "Görmek", "Jose Saramago", "Türkçe", "Kırmızı Kedi Yayınevi", "Roman", 190, 368, 2019));
            kitaplarım.Add(new Kitap(91, "Bülbülü Öldürmek", "Harper Lee", "Türkçe", "Epsilon Yayınevi", "Roman", 240, 360, 2020));
            kitaplarım.Add(new Kitap(92, "Fareler ve İnsanlar", "John Steinbeck", "Türkçe", "Sel Yayıncılık", "Roman", 320, 128, 2022));
            kitaplarım.Add(new Kitap(93, "Gazap Üzümleri", "John Steinbeck", "Türkçe", "Sel Yayıncılık", "Roman", 180, 556, 2019));
            kitaplarım.Add(new Kitap(94, "İnci", "John Steinbeck", "Türkçe", "Sel Yayıncılık", "Novella", 260, 112, 2021));
            kitaplarım.Add(new Kitap(95, "Cennetin Doğusu", "John Steinbeck", "Türkçe", "Sel Yayıncılık", "Roman", 140, 680, 2018));
            kitaplarım.Add(new Kitap(96, "Yaşlı Adam ve Deniz", "Ernest Hemingway", "Türkçe", "Bilgi Yayınevi", "Roman", 290, 136, 2020));
            kitaplarım.Add(new Kitap(97, "Çanlar Kimin İçin Çalıyor", "Ernest Hemingway", "Türkçe", "Bilgi Yayınevi", "Roman", 160, 544, 2018));
            kitaplarım.Add(new Kitap(98, "Silahlara Veda", "Ernest Hemingway", "Türkçe", "Bilgi Yayınevi", "Roman", 175, 368, 2019));
            kitaplarım.Add(new Kitap(99, "Muhteşem Gatsby", "F. Scott Fitzgerald", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 230, 184, 2021));
            kitaplarım.Add(new Kitap(100, "Çavdar Tarlasında Çocuklar", "J.D. Salinger", "Türkçe", "Yapı Kredi Yayınları", "Roman", 250, 200, 2020));
            kitaplarım.Add(new Kitap(101, "Gülün Adı", "Umberto Eco", "Türkçe", "Can Yayınları", "Polisiye", 150, 624, 2019));
            kitaplarım.Add(new Kitap(102, "Baudolino", "Umberto Eco", "Türkçe", "Doğan Kitap", "Tarihi Roman", 130, 560, 2017));
            kitaplarım.Add(new Kitap(103, "Doğu Ekspresinde Cinayet", "Agatha Christie", "Türkçe", "Altın Kitaplar", "Polisiye", 280, 256, 2021));
            kitaplarım.Add(new Kitap(104, "On Kişiydiler", "Agatha Christie", "Türkçe", "Altın Kitaplar", "Polisiye", 300, 224, 2022));
            kitaplarım.Add(new Kitap(105, "Roger Ackroyd Cinayeti", "Agatha Christie", "Türkçe", "Altın Kitaplar", "Polisiye", 220, 240, 2020));
            kitaplarım.Add(new Kitap(106, "Sherlock Holmes: Kızıl Dosya", "Arthur Conan Doyle", "Türkçe", "Martı Yayınları", "Polisiye", 240, 176, 2019));
            kitaplarım.Add(new Kitap(107, "Baskervillerin Köpeği", "Arthur Conan Doyle", "Türkçe", "İş Bankası Kültür Yayınları", "Polisiye", 210, 208, 2020));
            kitaplarım.Add(new Kitap(108, "Koku", "Patrick Süskind", "Türkçe", "Can Yayınları", "Roman", 195, 264, 2018));
            kitaplarım.Add(new Kitap(109, "Siddhartha", "Hermann Hesse", "Türkçe", "Can Yayınları", "Roman", 230, 148, 2020));
            kitaplarım.Add(new Kitap(110, "Bozkırkurdu", "Hermann Hesse", "Türkçe", "Yapı Kredi Yayınları", "Roman", 175, 244, 2019));
            kitaplarım.Add(new Kitap(111, "Demian", "Hermann Hesse", "Türkçe", "Can Yayınları", "Roman", 210, 176, 2021));
            kitaplarım.Add(new Kitap(112, "Sineklerin Tanrısı", "William Golding", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 260, 264, 2020));
            kitaplarım.Add(new Kitap(113, "Vadideki Zambak", "Honore de Balzac", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 185, 344, 2018));
            kitaplarım.Add(new Kitap(114, "Goriot Baba", "Honore de Balzac", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 190, 320, 2019));
            kitaplarım.Add(new Kitap(115, "Eugenie Grandet", "Honore de Balzac", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 170, 240, 2017));
            kitaplarım.Add(new Kitap(116, "Kırmızı ve Siyah", "Stendhal", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 155, 624, 2018));
            kitaplarım.Add(new Kitap(117, "Parma Manastırı", "Stendhal", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 135, 592, 2019));
            kitaplarım.Add(new Kitap(118, "Madame Bovary", "Gustave Flaubert", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 180, 416, 2020));
            kitaplarım.Add(new Kitap(119, "Monte Kristo Kontu", "Alexandre Dumas", "Türkçe", "İş Bankası Kültür Yayınları", "Macera", 140, 1520, 2021));
            kitaplarım.Add(new Kitap(120, "Üç Silahşor", "Alexandre Dumas", "Türkçe", "İş Bankası Kültür Yayınları", "Macera", 165, 768, 2019));
            kitaplarım.Add(new Kitap(121, "Denizler Altında Yirmi Bin Fersah", "Jules Verne", "Türkçe", "İş Bankası Kültür Yayınları", "Macera", 240, 496, 2020));
            kitaplarım.Add(new Kitap(122, "Seksen Günde Devri Alem", "Jules Verne", "Türkçe", "İş Bankası Kültür Yayınları", "Macera", 260, 264, 2021));
            kitaplarım.Add(new Kitap(123, "Dünyanın Merkezine Yolculuk", "Jules Verne", "Türkçe", "İş Bankası Kültür Yayınları", "Bilim Kurgu", 230, 288, 2019));
            kitaplarım.Add(new Kitap(124, "Aya Yolculuk", "Jules Verne", "Türkçe", "İş Bankası Kültür Yayınları", "Bilim Kurgu", 210, 224, 2018));
            kitaplarım.Add(new Kitap(125, "Zaman Makinesi", "H.G. Wells", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 250, 128, 2020));
            kitaplarım.Add(new Kitap(126, "Görünmez Adam", "H.G. Wells", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 220, 208, 2019));
            kitaplarım.Add(new Kitap(127, "Dünyalar Savaşı", "H.G. Wells", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 200, 240, 2021));
            kitaplarım.Add(new Kitap(128, "Ben, Robot", "Isaac Asimov", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 215, 272, 2020));
            kitaplarım.Add(new Kitap(129, "Vakıf", "Isaac Asimov", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 195, 288, 2021));
            kitaplarım.Add(new Kitap(130, "Vakıf ve İmparatorluk", "Isaac Asimov", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 180, 304, 2021));
            kitaplarım.Add(new Kitap(131, "Otostopçunun Galaksi Rehberi", "Douglas Adams", "Türkçe", "Alfa Yayınları", "Bilim Kurgu", 230, 224, 2020));
            kitaplarım.Add(new Kitap(132, "Marslı", "Andy Weir", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 240, 416, 2019));
            kitaplarım.Add(new Kitap(133, "Kurtuluş Projesi", "Andy Weir", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 210, 528, 2022));
            kitaplarım.Add(new Kitap(134, "Üç Cisim Problemi", "Cixin Liu", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 190, 416, 2020));
            kitaplarım.Add(new Kitap(135, "Karanlık Orman", "Cixin Liu", "Türkçe", "İthaki Yayınları", "Bilim Kurgu", 170, 560, 2021));
            kitaplarım.Add(new Kitap(136, "Mülksüzler", "Ursula K. Le Guin", "Türkçe", "Metis Yayınları", "Bilim Kurgu", 220, 344, 2019));
            kitaplarım.Add(new Kitap(137, "Yerdeniz Büyücüsü", "Ursula K. Le Guin", "Türkçe", "Metis Yayınları", "Fantastik", 210, 208, 2018));
            kitaplarım.Add(new Kitap(138, "Karanlığın Sol Eli", "Ursula K. Le Guin", "Türkçe", "Ayrıntı Yayınları", "Bilim Kurgu", 185, 288, 2020));
            kitaplarım.Add(new Kitap(139, "Harry Potter ve Felsefe Taşı", "J.K. Rowling", "Türkçe", "Yapı Kredi Yayınları", "Fantastik", 350, 276, 2021));
            kitaplarım.Add(new Kitap(140, "Harry Potter ve Sırlar Odası", "J.K. Rowling", "Türkçe", "Yapı Kredi Yayınları", "Fantastik", 310, 314, 2021));
            kitaplarım.Add(new Kitap(141, "Harry Potter ve Azkaban Tutsağı", "J.K. Rowling", "Türkçe", "Yapı Kredi Yayınları", "Fantastik", 300, 396, 2021));
            kitaplarım.Add(new Kitap(142, "Harry Potter ve Ateş Kadehi", "J.K. Rowling", "Türkçe", "Yapı Kredi Yayınları", "Fantastik", 280, 664, 2021));
            kitaplarım.Add(new Kitap(143, "Taht Oyunları", "George R.R. Martin", "Türkçe", "Epsilon Yayınevi", "Fantastik", 190, 848, 2019));
            kitaplarım.Add(new Kitap(144, "Kralların Çarpışması", "George R.R. Martin", "Türkçe", "Epsilon Yayınevi", "Fantastik", 175, 920, 2019));
            kitaplarım.Add(new Kitap(145, "The Witcher: Son Dilek", "Andrzej Sapkowski", "Türkçe", "Pegasus Yayınları", "Fantastik", 240, 400, 2020));
            kitaplarım.Add(new Kitap(146, "The Witcher: Kader Kılıcı", "Andrzej Sapkowski", "Türkçe", "Pegasus Yayınları", "Fantastik", 220, 464, 2020));
            kitaplarım.Add(new Kitap(147, "Rüzgarın Adı", "Patrick Rothfuss", "Türkçe", "İthaki Yayınları", "Fantastik", 180, 744, 2018));
            kitaplarım.Add(new Kitap(148, "Bilge Adamın Korkusu", "Patrick Rothfuss", "Türkçe", "İthaki Yayınları", "Fantastik", 160, 1136, 2019));
            kitaplarım.Add(new Kitap(149, "Sisborn: Son İmparatorluk", "Brandon Sanderson", "Türkçe", "Akılçelen Kitaplar", "Fantastik", 195, 672, 2020));
            kitaplarım.Add(new Kitap(150, "Kralların Yolu", "Brandon Sanderson", "Türkçe", "Akılçelen Kitaplar", "Fantastik", 170, 1168, 2021));
            kitaplarım.Add(new Kitap(151, "Sapiens", "Yuval Noah Harari", "Türkçe", "Kolektif Kitap", "Tarih", 300, 412, 2021));
            kitaplarım.Add(new Kitap(152, "Homo Deus", "Yuval Noah Harari", "Türkçe", "Kolektif Kitap", "Bilim", 250, 456, 2020));
            kitaplarım.Add(new Kitap(153, "21. Yüzyıl İçin 21 Ders", "Yuval Noah Harari", "Türkçe", "Kolektif Kitap", "Sosyoloji", 220, 352, 2021));
            kitaplarım.Add(new Kitap(154, "Tüfek, Mikrop ve Çelik", "Jared Diamond", "Türkçe", "Pegasus Yayınları", "Tarih", 190, 664, 2019));
            kitaplarım.Add(new Kitap(155, "Nutuk", "Mustafa Kemal Atatürk", "Türkçe", "İş Bankası Kültür Yayınları", "Tarih", 400, 664, 2022));
            kitaplarım.Add(new Kitap(156, "Türklerin Tarihi", "İlber Ortaylı", "Türkçe", "Timaş Yayınları", "Tarih", 280, 288, 2020));
            kitaplarım.Add(new Kitap(157, "Bir Ömür Nasıl Yaşanır?", "İlber Ortaylı", "Türkçe", "Kronik Kitap", "Söyleşi", 310, 288, 2021));
            kitaplarım.Add(new Kitap(158, "Gazi Mustafa Kemal Atatürk", "İlber Ortaylı", "Türkçe", "Kronik Kitap", "Biyografi", 290, 480, 2020));
            kitaplarım.Add(new Kitap(159, "Devlet-i Aliyye", "Halil İnalcık", "Türkçe", "İş Bankası Kültür Yayınları", "Tarih", 180, 392, 2018));
            kitaplarım.Add(new Kitap(160, "Şu Çılgın Türkler", "Turgut Özakman", "Türkçe", "Bilgi Yayınevi", "Tarihi Roman", 260, 748, 2019));
            kitaplarım.Add(new Kitap(161, "Diriliş - Çanakkale 1915", "Turgut Özakman", "Türkçe", "Bilgi Yayınevi", "Tarihi Roman", 220, 688, 2018));
            kitaplarım.Add(new Kitap(162, "Atomik Alışkanlıklar", "James Clear", "Türkçe", "Pegasus Yayınları", "Kişisel Gelişim", 320, 352, 2022));
            kitaplarım.Add(new Kitap(163, "İnsanın Anlam Arayışı", "Viktor E. Frankl", "Türkçe", "Okuyan Us Yayın", "Psikoloji", 290, 168, 2021));
            kitaplarım.Add(new Kitap(164, "Böyle Buyurdu Zerdüşt", "Friedrich Nietzsche", "Türkçe", "İş Bankası Kültür Yayınları", "Felsefe", 210, 368, 2020));
            kitaplarım.Add(new Kitap(165, "Devlet", "Platon", "Türkçe", "İş Bankası Kültür Yayınları", "Felsefe", 250, 384, 2019));
            kitaplarım.Add(new Kitap(166, "Sokrates'in Savunması", "Platon", "Türkçe", "İş Bankası Kültür Yayınları", "Felsefe", 280, 128, 2021));
            kitaplarım.Add(new Kitap(167, "Sofie'nin Dünyası", "Jostein Gaarder", "Türkçe", "Pan Yayıncılık", "Felsefe", 220, 592, 2018));
            kitaplarım.Add(new Kitap(168, "Martı Jonathan Livingston", "Richard Bach", "Türkçe", "Epsilon Yayınevi", "Roman", 270, 144, 2020));
            kitaplarım.Add(new Kitap(169, "Veronika Ölmek İstiyor", "Paulo Coelho", "Türkçe", "Can Yayınları", "Roman", 230, 216, 2019));
            kitaplarım.Add(new Kitap(170, "Empati", "Adam Fawer", "Türkçe", "April Yayıncılık", "Bilim Kurgu", 190, 608, 2021));
            kitaplarım.Add(new Kitap(171, "Oz", "Adam Fawer", "Türkçe", "April Yayıncılık", "Fantastik", 170, 464, 2020));
            kitaplarım.Add(new Kitap(172, "Da Vinci Şifresi", "Dan Brown", "Türkçe", "Altın Kitaplar", "Gerilim", 260, 528, 2019));
            kitaplarım.Add(new Kitap(173, "Melekler ve Şeytanlar", "Dan Brown", "Türkçe", "Altın Kitaplar", "Gerilim", 240, 576, 2018));
            kitaplarım.Add(new Kitap(174, "Cehennem", "Dan Brown", "Türkçe", "Altın Kitaplar", "Gerilim", 210, 544, 2020));
            kitaplarım.Add(new Kitap(175, "Başlangıç", "Dan Brown", "Türkçe", "Altın Kitaplar", "Gerilim", 225, 536, 2021));
            kitaplarım.Add(new Kitap(176, "Kayıp Sembol", "Dan Brown", "Türkçe", "Altın Kitaplar", "Gerilim", 195, 528, 2018));
            kitaplarım.Add(new Kitap(177, "Beyoğlu Rapsodisi", "Ahmet Ümit", "Türkçe", "Yapı Kredi Yayınları", "Polisiye", 210, 416, 2020));
            kitaplarım.Add(new Kitap(178, "Sis ve Gece", "Ahmet Ümit", "Türkçe", "Yapı Kredi Yayınları", "Polisiye", 230, 320, 2019));
            kitaplarım.Add(new Kitap(179, "İstanbul Hatırası", "Ahmet Ümit", "Türkçe", "Yapı Kredi Yayınları", "Polisiye", 250, 568, 2021));
            kitaplarım.Add(new Kitap(180, "Kavim", "Ahmet Ümit", "Türkçe", "Yapı Kredi Yayınları", "Polisiye", 190, 408, 2018));
            kitaplarım.Add(new Kitap(181, "Patasana", "Ahmet Ümit", "Türkçe", "Yapı Kredi Yayınları", "Polisiye", 200, 448, 2019));
            kitaplarım.Add(new Kitap(182, "Kırlangıç Çığlığı", "Ahmet Ümit", "Türkçe", "Yapı Kredi Yayınları", "Polisiye", 215, 392, 2020));
            kitaplarım.Add(new Kitap(183, "Aşk", "Elif Şafak", "Türkçe", "Doğan Kitap", "Roman", 270, 424, 2019));
            kitaplarım.Add(new Kitap(184, "Baba ve Piç", "Elif Şafak", "Türkçe", "Doğan Kitap", "Roman", 180, 384, 2018));
            kitaplarım.Add(new Kitap(185, "Nar Ağacı", "Nazan Bekiroğlu", "Türkçe", "Timaş Yayınları", "Roman", 195, 392, 2020));
            kitaplarım.Add(new Kitap(186, "Yusuf ile Züleyha", "Nazan Bekiroğlu", "Türkçe", "Timaş Yayınları", "Roman", 175, 296, 2019));
            kitaplarım.Add(new Kitap(187, "Kürkçü Dükkanı", "Sait Faik Abasıyanık", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 210, 128, 2021));
            kitaplarım.Add(new Kitap(188, "Semaver", "Sait Faik Abasıyanık", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 240, 144, 2020));
            kitaplarım.Add(new Kitap(189, "Alemdağ'da Var Bir Yılan", "Sait Faik Abasıyanık", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 220, 120, 2019));
            kitaplarım.Add(new Kitap(190, "Son Kuşlar", "Sait Faik Abasıyanık", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 230, 136, 2021));
            kitaplarım.Add(new Kitap(191, "Memleket Hikayeleri", "Refik Halit Karay", "Türkçe", "İnkılap Kitabevi", "Hikaye", 200, 192, 2018));
            kitaplarım.Add(new Kitap(192, "Gurbet Hikayeleri", "Refik Halit Karay", "Türkçe", "İnkılap Kitabevi", "Hikaye", 190, 168, 2019));
            kitaplarım.Add(new Kitap(193, "Bugünün Saraylısı", "Refik Halit Karay", "Türkçe", "İnkılap Kitabevi", "Roman", 175, 344, 2020));
            kitaplarım.Add(new Kitap(194, "Hababam Sınıfı", "Rıfat Ilgaz", "Türkçe", "İş Bankası Kültür Yayınları", "Mizah", 310, 448, 2021));
            kitaplarım.Add(new Kitap(195, "Karartma Geceleri", "Rıfat Ilgaz", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 190, 288, 2019));
            kitaplarım.Add(new Kitap(196, "Zübük", "Aziz Nesin", "Türkçe", "Nesin Yayınevi", "Mizah", 240, 272, 2020));
            kitaplarım.Add(new Kitap(197, "Yaşar Ne Yaşar Ne Yaşamaz", "Aziz Nesin", "Türkçe", "Nesin Yayınevi", "Mizah", 250, 352, 2021));
            kitaplarım.Add(new Kitap(198, "Şimdiki Çocuklar Harika", "Aziz Nesin", "Türkçe", "Nesin Yayınevi", "Çocuk", 280, 192, 2022));
            kitaplarım.Add(new Kitap(199, "Sol Ayağım", "Christy Brown", "Türkçe", "Nemesis Kitap", "Biyografi", 260, 192, 2020));
            kitaplarım.Add(new Kitap(200, "Sırça Fanus", "Sylvia Plath", "Türkçe", "Kırmızı Kedi Yayınevi", "Roman", 210, 280, 2021));
            kitaplarım.Add(new Kitap(201, "Sırça Köşk", "Sabahattin Ali", "Türkçe", "Yapı Kredi Yayınları", "Hikaye", 260, 144, 2020));
            kitaplarım.Add(new Kitap(202, "Mahur Beste", "Ahmet Hamdi Tanpınar", "Türkçe", "Dergah Yayınları", "Roman", 170, 208, 2019));
            kitaplarım.Add(new Kitap(203, "Amat", "İhsan Oktay Anar", "Türkçe", "İletişim Yayıncılık", "Roman", 180, 232, 2020));
            kitaplarım.Add(new Kitap(204, "Huzursuzluk", "Zülfü Livaneli", "Türkçe", "Doğan Kitap", "Roman", 320, 160, 2020));
            kitaplarım.Add(new Kitap(205, "Kumarbaz", "Fyodor Dostoyevski", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 280, 184, 2021));
            kitaplarım.Add(new Kitap(206, "İvan İlyiç'in Ölümü", "Lev Tolstoy", "Türkçe", "İş Bankası Kültür Yayınları", "Novella", 290, 88, 2021));
            kitaplarım.Add(new Kitap(207, "Korku", "Stefan Zweig", "Türkçe", "İş Bankası Kültür Yayınları", "Novella", 270, 80, 2021));
            kitaplarım.Add(new Kitap(208, "Nur Baba", "Yakup Kadri Karaosmanoğlu", "Türkçe", "İletişim Yayıncılık", "Roman", 180, 176, 2019));
            kitaplarım.Add(new Kitap(209, "Amerika", "Franz Kafka", "Türkçe", "Can Yayınları", "Roman", 180, 312, 2019));
            kitaplarım.Add(new Kitap(210, "Düşüş", "Albert Camus", "Türkçe", "Can Yayınları", "Roman", 220, 112, 2020));
            kitaplarım.Add(new Kitap(211, "Eylembilim", "Oğuz Atay", "Türkçe", "İletişim Yayıncılık", "Roman", 170, 152, 2018));
            kitaplarım.Add(new Kitap(212, "Canistan", "Yusuf Atılgan", "Türkçe", "Can Yayınları", "Roman", 165, 160, 2019));
            kitaplarım.Add(new Kitap(213, "Cevdet Bey ve Oğulları", "Orhan Pamuk", "Türkçe", "Yapı Kredi Yayınları", "Roman", 150, 616, 2018));
            kitaplarım.Add(new Kitap(214, "Kırık Hayatlar", "Halit Ziya Uşaklıgil", "Türkçe", "Özgür Yayınları", "Roman", 160, 384, 2018));
            kitaplarım.Add(new Kitap(215, "Sözde Kızlar", "Peyami Safa", "Türkçe", "Ötüken Neşriyat", "Roman", 210, 240, 2019));
            kitaplarım.Add(new Kitap(216, "Dudaktan Kalbe", "Reşat Nuri Güntekin", "Türkçe", "İnkılap Kitabevi", "Roman", 230, 320, 2020));
            kitaplarım.Add(new Kitap(217, "Handan", "Halide Edip Adıvar", "Türkçe", "Can Yayınları", "Roman", 210, 256, 2020));
            kitaplarım.Add(new Kitap(218, "Rahmet Yolları Kesti", "Kemal Tahir", "Türkçe", "İthaki Yayınları", "Roman", 150, 368, 2018));
            kitaplarım.Add(new Kitap(219, "Baba Evi", "Orhan Kemal", "Türkçe", "Everest Yayınları", "Roman", 220, 160, 2020));
            kitaplarım.Add(new Kitap(220, "Ortadirek", "Yaşar Kemal", "Türkçe", "Yapı Kredi Yayınları", "Roman", 175, 368, 2019));
            kitaplarım.Add(new Kitap(221, "Tanios Kayası", "Amin Maalouf", "Türkçe", "Yapı Kredi Yayınları", "Roman", 180, 288, 2018));
            kitaplarım.Add(new Kitap(222, "Albaya Mektup Yok", "Gabriel Garcia Marquez", "Türkçe", "Can Yayınları", "Novella", 250, 96, 2020));
            kitaplarım.Add(new Kitap(223, "Ve Dağlar Yankılandı", "Khaled Hosseini", "Türkçe", "Everest Yayınları", "Roman", 240, 448, 2019));
            kitaplarım.Add(new Kitap(224, "Değirmen", "Sabahattin Ali", "Türkçe", "Yapı Kredi Yayınları", "Hikaye", 240, 140, 2019));
            kitaplarım.Add(new Kitap(225, "Sahnenin Dışındakiler", "Ahmet Hamdi Tanpınar", "Türkçe", "Dergah Yayınları", "Roman", 160, 320, 2018));
            kitaplarım.Add(new Kitap(226, "Suskunlar", "İhsan Oktay Anar", "Türkçe", "İletişim Yayıncılık", "Roman", 210, 272, 2021));
            kitaplarım.Add(new Kitap(227, "Mutluluk", "Zülfü Livaneli", "Türkçe", "Doğan Kitap", "Roman", 270, 320, 2019));
            kitaplarım.Add(new Kitap(228, "Beyaz Geceler", "Fyodor Dostoyevski", "Türkçe", "İş Bankası Kültür Yayınları", "Novella", 310, 96, 2022));
            kitaplarım.Add(new Kitap(229, "Diriliş", "Lev Tolstoy", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 160, 544, 2019));
            kitaplarım.Add(new Kitap(230, "Ay Işığı Sokağı", "Stefan Zweig", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 260, 88, 2020));
            kitaplarım.Add(new Kitap(231, "Babaya Mektup", "Franz Kafka", "Türkçe", "Can Yayınları", "Mektup", 270, 88, 2021));
            kitaplarım.Add(new Kitap(232, "Sisifos Söyleni", "Albert Camus", "Türkçe", "Can Yayınları", "Deneme", 190, 176, 2018));
            kitaplarım.Add(new Kitap(233, "Oyunlarla Yaşayanlar", "Oğuz Atay", "Türkçe", "İletişim Yayıncılık", "Tiyatro", 210, 136, 2020));
            kitaplarım.Add(new Kitap(234, "Sessiz Ev", "Orhan Pamuk", "Türkçe", "Yapı Kredi Yayınları", "Roman", 170, 336, 2019));
            kitaplarım.Add(new Kitap(235, "Bir Tereddüdün Romanı", "Peyami Safa", "Türkçe", "Ötüken Neşriyat", "Roman", 180, 192, 2020));
            kitaplarım.Add(new Kitap(236, "Anadolu Notları", "Reşat Nuri Güntekin", "Türkçe", "İnkılap Kitabevi", "Gezi", 200, 256, 2019));
            kitaplarım.Add(new Kitap(237, "Mor Salkımlı Ev", "Halide Edip Adıvar", "Türkçe", "Can Yayınları", "Anı", 190, 288, 2019));
            kitaplarım.Add(new Kitap(238, "Kurt Kanunu", "Kemal Tahir", "Türkçe", "İthaki Yayınları", "Roman", 170, 336, 2020));
            kitaplarım.Add(new Kitap(239, "72. Koğuş", "Orhan Kemal", "Türkçe", "Everest Yayınları", "Novella", 260, 112, 2021));
            kitaplarım.Add(new Kitap(240, "Çakırcalı Efe", "Yaşar Kemal", "Türkçe", "Yapı Kredi Yayınları", "Roman", 230, 192, 2021));
            kitaplarım.Add(new Kitap(241, "Yüzüncü Ad", "Amin Maalouf", "Türkçe", "Yapı Kredi Yayınları", "Roman", 190, 408, 2020));
            kitaplarım.Add(new Kitap(242, "Kağnı", "Sabahattin Ali", "Türkçe", "Yapı Kredi Yayınları", "Hikaye", 230, 112, 2018));
            kitaplarım.Add(new Kitap(243, "Beş Şehir", "Ahmet Hamdi Tanpınar", "Türkçe", "Dergah Yayınları", "Deneme", 280, 224, 2021));
            kitaplarım.Add(new Kitap(244, "Kitab-ül Hiyel", "İhsan Oktay Anar", "Türkçe", "İletişim Yayıncılık", "Roman", 175, 144, 2018));
            kitaplarım.Add(new Kitap(245, "Leyla'nın Evi", "Zülfü Livaneli", "Türkçe", "Doğan Kitap", "Roman", 250, 344, 2018));
            kitaplarım.Add(new Kitap(246, "Hüküm Gecesi", "Yakup Kadri Karaosmanoğlu", "Türkçe", "İletişim Yayıncılık", "Roman", 160, 296, 2020));
            kitaplarım.Add(new Kitap(247, "İnsancıklar", "Fyodor Dostoyevski", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 250, 176, 2020));
            kitaplarım.Add(new Kitap(248, "Hacı Murat", "Lev Tolstoy", "Türkçe", "İş Bankası Kültür Yayınları", "Novella", 230, 168, 2020));
            kitaplarım.Add(new Kitap(249, "Mecburiyet", "Stefan Zweig", "Türkçe", "İş Bankası Kültür Yayınları", "Novella", 240, 64, 2019));
            kitaplarım.Add(new Kitap(250, "Beyaz Kale", "Orhan Pamuk", "Türkçe", "Yapı Kredi Yayınları", "Roman", 200, 168, 2020));
            kitaplarım.Add(new Kitap(251, "Damga", "Reşat Nuri Güntekin", "Türkçe", "İnkılap Kitabevi", "Roman", 190, 160, 2021));
            kitaplarım.Add(new Kitap(252, "Cemile", "Orhan Kemal", "Türkçe", "Everest Yayınları", "Roman", 195, 192, 2019));
            kitaplarım.Add(new Kitap(253, "Kuşlar da Gitti", "Yaşar Kemal", "Türkçe", "Yapı Kredi Yayınları", "Novella", 240, 112, 2020));
            kitaplarım.Add(new Kitap(254, "Uğultulu Tepeler", "Emily Bronte", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 220, 408, 2020));
            kitaplarım.Add(new Kitap(255, "Jane Eyre", "Charlotte Bronte", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 210, 560, 2019));
            kitaplarım.Add(new Kitap(256, "Gurur ve Önyargı", "Jane Austen", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 260, 424, 2021));
            kitaplarım.Add(new Kitap(257, "Akıl ve Tutku", "Jane Austen", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 200, 384, 2020));
            kitaplarım.Add(new Kitap(258, "Büyük Umutlar", "Charles Dickens", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 190, 656, 2018));
            kitaplarım.Add(new Kitap(259, "İki Şehrin Hikayesi", "Charles Dickens", "Türkçe", "İş Bankası Kültür Yayınları", "Tarihi Roman", 230, 464, 2020));
            kitaplarım.Add(new Kitap(260, "Oliver Twist", "Charles Dickens", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 240, 520, 2019));
            kitaplarım.Add(new Kitap(261, "Dorian Gray'in Portresi", "Oscar Wilde", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 280, 272, 2021));
            kitaplarım.Add(new Kitap(262, "Mutlu Prens", "Oscar Wilde", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 250, 96, 2020));
            kitaplarım.Add(new Kitap(263, "Dracula", "Bram Stoker", "Türkçe", "İthaki Yayınları", "Korku", 210, 496, 2019));
            kitaplarım.Add(new Kitap(264, "Frankenstein", "Mary Shelley", "Türkçe", "İş Bankası Kültür Yayınları", "Bilim Kurgu", 240, 256, 2020));
            kitaplarım.Add(new Kitap(265, "Dr. Jekyll ile Bay Hyde", "Robert Louis Stevenson", "Türkçe", "İş Bankası Kültür Yayınları", "Gerilim", 260, 112, 2021));
            kitaplarım.Add(new Kitap(266, "Define Adası", "Robert Louis Stevenson", "Türkçe", "İş Bankası Kültür Yayınları", "Macera", 250, 272, 2019));
            kitaplarım.Add(new Kitap(267, "Moby Dick", "Herman Melville", "Türkçe", "İş Bankası Kültür Yayınları", "Macera", 170, 720, 2018));
            kitaplarım.Add(new Kitap(268, "Tom Sawyer'ın Maceraları", "Mark Twain", "Türkçe", "İş Bankası Kültür Yayınları", "Macera", 230, 288, 2020));
            kitaplarım.Add(new Kitap(269, "Huckleberry Finn'in Maceraları", "Mark Twain", "Türkçe", "İş Bankası Kültür Yayınları", "Macera", 210, 368, 2019));
            kitaplarım.Add(new Kitap(270, "Don Kişot", "Miguel de Cervantes", "Türkçe", "Yapı Kredi Yayınları", "Roman", 180, 928, 2020));
            kitaplarım.Add(new Kitap(271, "İlahi Komedya", "Dante Alighieri", "Türkçe", "Oğlak Yayıncılık", "Şiir", 160, 744, 2018));
            kitaplarım.Add(new Kitap(272, "Faust", "Johann Wolfgang von Goethe", "Türkçe", "İş Bankası Kültür Yayınları", "Tiyatro", 190, 544, 2019));
            kitaplarım.Add(new Kitap(273, "Genç Werther'in Acıları", "Johann Wolfgang von Goethe", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 290, 160, 2021));
            kitaplarım.Add(new Kitap(274, "Babalar ve Oğullar", "İvan Turgenyev", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 240, 240, 2020));
            kitaplarım.Add(new Kitap(275, "Ölü Canlar", "Nikolay Gogol", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 200, 448, 2019));
            kitaplarım.Add(new Kitap(276, "Palto", "Nikolay Gogol", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 310, 80, 2021));
            kitaplarım.Add(new Kitap(277, "Bir Delinin Hatıra Defteri", "Nikolay Gogol", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 320, 96, 2022));
            kitaplarım.Add(new Kitap(278, "Vişne Bahçesi", "Anton Çehov", "Türkçe", "İş Bankası Kültür Yayınları", "Tiyatro", 220, 96, 2020));
            kitaplarım.Add(new Kitap(279, "Altıncı Koğuş", "Anton Çehov", "Türkçe", "İş Bankası Kültür Yayınları", "Novella", 290, 88, 2021));
            kitaplarım.Add(new Kitap(280, "Usta ile Margarita", "Mihail Bulgakov", "Türkçe", "İş Bankası Kültür Yayınları", "Fantastik", 210, 480, 2020));
            kitaplarım.Add(new Kitap(281, "Köpek Kalbi", "Mihail Bulgakov", "Türkçe", "İş Bankası Kültür Yayınları", "Bilim Kurgu", 240, 144, 2021));
            kitaplarım.Add(new Kitap(282, "Biz", "Yevgeni Zamyatin", "Türkçe", "İthaki Yayınları", "Distopya", 230, 224, 2020));
            kitaplarım.Add(new Kitap(283, "Bir Sürgün", "Yakup Kadri Karaosmanoğlu", "Türkçe", "İletişim Yayıncılık", "Roman", 150, 248, 2018));
            kitaplarım.Add(new Kitap(284, "Swann'ların Tarafı", "Marcel Proust", "Türkçe", "Yapı Kredi Yayınları", "Roman", 140, 464, 2019));
            kitaplarım.Add(new Kitap(285, "Çanlar", "Virginia Woolf", "Türkçe", "İş Bankası Kültür Yayınları", "Roman", 210, 208, 2020));
            kitaplarım.Add(new Kitap(286, "Kendine Ait Bir Oda", "Virginia Woolf", "Türkçe", "Kırmızı Kedi Yayınevi", "Deneme", 270, 136, 2021));
            kitaplarım.Add(new Kitap(287, "Deniz Feneri", "Virginia Woolf", "Türkçe", "İletişim Yayıncılık", "Roman", 190, 240, 2019));
            kitaplarım.Add(new Kitap(288, "Ulysses", "James Joyce", "Türkçe", "Yapı Kredi Yayınları", "Roman", 120, 848, 2018));
            kitaplarım.Add(new Kitap(289, "Dublinliler", "James Joyce", "Türkçe", "İş Bankası Kültür Yayınları", "Hikaye", 210, 224, 2020));
            kitaplarım.Add(new Kitap(290, "Ses ve Öfke", "William Faulkner", "Türkçe", "Yapı Kredi Yayınları", "Roman", 160, 320, 2019));
            kitaplarım.Add(new Kitap(291, "Döşeğimde Ölürken", "William Faulkner", "Türkçe", "Yapı Kredi Yayınları", "Roman", 180, 224, 2020));
            kitaplarım.Add(new Kitap(292, "Kokuşmuşlar", "Necip Fazıl Kısakürek", "Türkçe", "Büyük Doğu Yayınları", "Tiyatro", 200, 144, 2021));
            kitaplarım.Add(new Kitap(293, "Pedro Paramo", "Juan Rulfo", "Türkçe", "Everest Yayınları", "Roman", 200, 144, 2020));
            kitaplarım.Add(new Kitap(294, "Ficciones: Hayaller ve Hikayeler", "Jorge Luis Borges", "Türkçe", "İletişim Yayıncılık", "Hikaye", 190, 184, 2019));
            kitaplarım.Add(new Kitap(295, "Kum Kitabı", "Jorge Luis Borges", "Türkçe", "İletişim Yayıncılık", "Hikaye", 185, 112, 2020));
            kitaplarım.Add(new Kitap(296, "Ruhlar Evi", "Isabel Allende", "Türkçe", "Can Yayınları", "Roman", 210, 496, 2019));
            kitaplarım.Add(new Kitap(297, "Norwegian Wood: İmkansızın Şarkısı", "Haruki Murakami", "Türkçe", "Doğan Kitap", "Roman", 260, 352, 2021));
            kitaplarım.Add(new Kitap(298, "Sahilde Kafka", "Haruki Murakami", "Türkçe", "Doğan Kitap", "Roman", 230, 544, 2020));
            kitaplarım.Add(new Kitap(299, "1Q84", "Haruki Murakami", "Türkçe", "Doğan Kitap", "Roman", 170, 1256, 2019));
            kitaplarım.Add(new Kitap(300, "Zemberekkuşu'nun Güncesi", "Haruki Murakami", "Türkçe", "Doğan Kitap", "Roman", 180, 728, 2020));
        }
    }
}
