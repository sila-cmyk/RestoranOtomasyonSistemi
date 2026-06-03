using RestoranOtomasyonSistemi;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestoranOtomasyonSistemi
{
    interface IOrder 
    {
        void UrunEkle(Urun urun);
        void UrunCikar(string urunAdi);
        decimal ToplamFiyatHesapla();
        int HazirlamaSuresiHesapla();
        void FisYazdir();
    }
}
