using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyonSistemi
{
    abstract class Urun
    {
        public string Ad { get; set; }
        public decimal Fiyat { get; set; }
        public int HazirlamaSuresi { get; set; }

        public Urun(string ad, decimal fiyat, int hazirlamaSuresi)
        {
            Ad = ad;
            Fiyat = fiyat;
            HazirlamaSuresi = hazirlamaSuresi;
        }

        public abstract decimal HesaplaToplamFiyat();
        public abstract int HesaplaHazirlamaSuresi();
        public abstract void BilgiGoster();
    }
}
