

using RestoranOtomasyonSistemi;
using System;
using System.Collections.Generic;
using System.Linq;

class Order : IOrder 
{
    private List<Urun> urunler = new List<Urun>();

    public void UrunEkle(Urun urun)
    {
        urunler.Add(urun);
        Console.WriteLine($"{urun.Ad} siparişe eklendi.");
    }

    public void UrunCikar(string urunAdi)
    {
        Urun urun = urunler.FirstOrDefault(u =>
            u.Ad.ToLower() == urunAdi.ToLower());

        if (urun != null)
        {
            urunler.Remove(urun);
            Console.WriteLine($"{urun.Ad} siparişten çıkarıldı.");
        }
        else
        {
            Console.WriteLine("Ürün bulunamadı.");
        }
    }

    public decimal ToplamFiyatHesapla()
    {
        return urunler.Sum(u => u.HesaplaToplamFiyat());
    }

    public int HazirlamaSuresiHesapla()
    {
        return urunler.Sum(u => u.HesaplaHazirlamaSuresi());
    }

    public void FisYazdir()
    {
        Console.WriteLine("----RESTORAN FİŞİ----");

        if (urunler.Count == 0)
        {
            Console.WriteLine("Siparişte ürün bulunmamaktadır.");
            return;
        }

        foreach (Urun urun in urunler)
        {
            urun.BilgiGoster();
        }

        Console.WriteLine("Toplam Fiyat: " + ToplamFiyatHesapla() + " TL");
        Console.WriteLine("Tahmini Hazırlama Süresi: " + HazirlamaSuresiHesapla() + " dk");

    }
}