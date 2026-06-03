using RestoranOtomasyonSistemi;


using System;

class Program
{
    static void Main(string[] args)
    {
        Order siparis = new Order();

        int secim = 0;

        while (secim != 9)
        {
            Console.WriteLine("Ne yemek istersiniz?");
            Console.WriteLine("1- Pizza ekle");
            Console.WriteLine("2- Burger ekle");
            Console.WriteLine("3- Cola ekle");
            Console.WriteLine("4- Ayran ekle");
            Console.WriteLine("5- Waffle ekle");
            Console.WriteLine("6- Sutlac ekle");
            Console.WriteLine("7- Urun cikar");
            Console.WriteLine("8- Fis yazdir");
            Console.WriteLine("9- Cikis");
            Console.Write("Seciminiz: ");

            bool kontrol = int.TryParse(Console.ReadLine(), out secim);

            if (kontrol == false)
               {
                     Console.WriteLine("Lutfen sadece sayi giriniz.");
                    secim = 0;
               }
       else if (secim == 1)
               {
                    Food food1 = new Food("Pizza", 350.0m, 50);
                    siparis.UrunEkle(food1);
               }
        else if (secim == 2)
                  {
                       Food food2 = new Food("Burger", 200.0m, 15);
                       siparis.UrunEkle(food2);
                  }
        else if (secim == 3)
                  {
                       Drink drink1 = new Drink("Cola", 50.0m, 2);
                       siparis.UrunEkle(drink1);
                  }

         else if (secim == 4)
                  {
                        Drink drink2 = new Drink("Ayran", 30.0m, 2);
                        siparis.UrunEkle(drink2);
                  }

         else if (secim == 5)
                   {
                        Dessert dessert1 = new Dessert("Waffle", 165.0m, 15);
                        siparis.UrunEkle(dessert1);
                    }

         else if (secim == 6)
                  {
                        Dessert dessert2 = new Dessert("Sütlaç", 200.0m, 25);
                       siparis.UrunEkle(dessert2);
                  }  
         else if (secim == 7)
                 {
                      Console.WriteLine("Cikarilacak urun adi: ");
                      string urunAdi = Console.ReadLine();

                if (urunAdi == "")
                {
                    Console.WriteLine("Urun adi bos olamaz.");
                }
                else 
                {
                    siparis.UrunCikar(urunAdi);
                }
                 }
         else if (secim == 8)
               {
                   siparis.FisYazdir();
               }
         else if (secim == 9)
              {
                Console.WriteLine("Program kapatildi.");
              }
         else
            {
                Console.WriteLine("Hatali secim yaptiniz.");
            }
        }

        Console.ReadLine();
    }
}