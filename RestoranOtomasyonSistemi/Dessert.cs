using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyonSistemi
{
    
class Dessert : Urun
    {
        public Dessert(string ad, decimal fiyat, int hazirlamaSuresi)
            : base(ad, fiyat, hazirlamaSuresi)
        { }

        public override decimal HesaplaToplamFiyat()
        {
            return Fiyat;
        }

        public override int HesaplaHazirlamaSuresi()
        {
            return HazirlamaSuresi;
        }

        public override void BilgiGoster()
        {
            Console.WriteLine($"Tatlı: {Ad}, Fiyat: {Fiyat} TL, Süre: {HazirlamaSuresi} dk");
        }
    }
}
