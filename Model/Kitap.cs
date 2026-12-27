using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KütüphaneOtomasyon.Model
{
    public class Kitap
    {
        public int kitapid;
        public string KitapIsım;
        public string KitapYazar;
        public string KitapDili;
        public string yayinevi;
        public string tur;
        public int adet;
        public int sayfasayisi;
        public int basimYili;



        public Kitap(int kitapid, string kitapisim, string kitapyazar, string kitapdili, string yayinevi, string tur, int adet, int sayfasyisi, int basimyili)
        {
            this.kitapid = kitapid;
            this.KitapIsım = kitapisim;
            this.KitapYazar = kitapyazar;
            this.KitapDili = kitapdili;
            this.yayinevi = yayinevi;
            this.tur = tur;
            this.adet = adet;
            this.sayfasayisi = sayfasyisi;
            this.basimYili = basimyili;
        }


        public int getkitapid()
        {
            return this.kitapid;
        }

        public string getkitapisim()
        {
            return this.KitapIsım;
        }


        public string getyazar()
        {
            return this.KitapYazar;
        }


        public string getkitapdili()
        {
            return this.KitapDili;
        }

        public string getyayinevi()
        {
            return this.yayinevi;
        }


        public string gettur()
        {
            return this.tur;
        }

        public int getadet()
        {
            return this.adet;
        }


        public int getsayfasayisi()
        {
            return this.sayfasayisi;
        }

        public int getbasimyili()
        {
            return this.basimYili;
        }
    }
}
