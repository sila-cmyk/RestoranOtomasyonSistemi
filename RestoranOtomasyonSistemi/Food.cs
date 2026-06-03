using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyonSistemi;
using System;

internal class Food : Urun
{
    public Food(string ad, decimal fiyat, int hazirlamaSuresi)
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
        Console.WriteLine("Yemek: " + Ad + ", Fiyat: " + Fiyat + " TL, Süre: " + HazirlamaSuresi + " dk");
    }
}