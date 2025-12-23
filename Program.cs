using System;

using System;
using System.Collections.Generic; // Listeleri kullanabilmek için gerekli kütüphane
using System.Linq; // Arama ve filtreleme işlemleri (FirstOrDefault vb.) için gerekli

namespace OtomatProjesi
{
    // Ürün nesnesini tanımlayan kalıp (Sınıf)
    class Urun
    {
        public string Ad { get; set; }
        public int Fiyat { get; set; }
    }

    class Program
    {
        // Program genelinde kullanılacak ürün listesi ve kasa değişkeni
        static List<Urun> urunler = new List<Urun>
        {
            new Urun { Ad = "Kola", Fiyat = 45 },
            new Urun { Ad = "Pepsi", Fiyat = 40 },
            new Urun { Ad = "Fanta", Fiyat = 40 },
            new Urun { Ad = "Sprite", Fiyat = 40 },
            new Urun { Ad = "Su", Fiyat = 15 },
            new Urun { Ad = "Cikolata", Fiyat = 25 },
            new Urun { Ad = "Cips", Fiyat = 50 },
            new Urun { Ad = "Gofret", Fiyat = 15 },
            new Urun { Ad = "Meyve Suyu", Fiyat = 30 },
            new Urun { Ad = "Soğuk Çay", Fiyat = 35 },
            new Urun { Ad = "Kek", Fiyat = 20 },
            new Urun { Ad = "Kraker", Fiyat = 10 }
        };

        static int toplamKasa = 0; // Gün sonunda kazanılan toplam para

        static void Main(string[] args)
        {
            // Programın ana döngüsü - kullanıcı çıkış yapana kadar döner
            while (true)
            {
                Console.Clear();
                
                Console.WriteLine("      AKILLI OTOMAT SİSTEMİ           ");
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine("1 - Alışveriş Yap");
                Console.WriteLine("2 - Admin Paneli (Yetkili Girişi)");
                Console.WriteLine("0 - Sistemi Kapat");
                Console.Write("\nSeçiminiz: ");

                string anaSecim = Console.ReadLine();

                if (anaSecim == "1") UrunSecimMenusu();
                else if (anaSecim == "2") AdminGirisSistemi();
                else if (anaSecim == "0") break; // Programı sonlandırır
            }
        }

        static void UrunSecimMenusu()
        {
            Console.Clear();
            Console.WriteLine("--- MEVCUT ÜRÜNLERİMİZ ---");
            // Listedeki ürünleri ekrana numaralandırarak yazdırır
            for (int i = 0; i < urunler.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {urunler[i].Ad.PadRight(12)} : {urunler[i].Fiyat} TL");
            }

            Console.Write("\nLütfen bir ürün numarası seçin (İptal için 0): ");
            if (int.TryParse(Console.ReadLine(), out int secim) && secim > 0 && secim <= urunler.Count)
            {
                OdemeIslemi(urunler[secim - 1]); // Seçilen ürünü ödeme sistemine gönderir
            }
        }

        static void OdemeIslemi(Urun urun)
        {
            int yatirilanPara = 0;
            // Para tamamlana kadar dönen döngü
            while (true)
            {
                Console.WriteLine($"\nSeçilen Ürün: {urun.Ad} | Fiyat: {urun.Fiyat} TL");
                Console.WriteLine($"Şu anki Bakiyeniz: {yatirilanPara} TL");
                Console.Write("Para yatırın: ");

                if (int.TryParse(Console.ReadLine(), out int miktar))
                {
                    yatirilanPara += miktar;

                    if (yatirilanPara == urun.Fiyat)
                    {
                        Console.WriteLine("\nAfiyet olsun! Ürününüz verildi.");
                        toplamKasa += urun.Fiyat;
                        break;
                    }
                    else if (yatirilanPara > urun.Fiyat)
                    {
                        int paraUstu = yatirilanPara - urun.Fiyat;
                        Console.WriteLine($"\nAfiyet olsun! Para üstünüz: {paraUstu} TL alınız.");
                        toplamKasa += urun.Fiyat;
                        break;
                    }
                    else
                    {
                        // Para yetersizse sunulan seçenekler
                        Console.WriteLine("\n[!] Parasız fakir yetersiz bakiyee!");
                        Console.WriteLine("1 - Para Ekleme Yap");
                        Console.WriteLine("2 - Para İade Et ve İptal Et");
                        Console.Write("Kararınız: ");
                        string karar = Console.ReadLine();

                        if (karar == "2")
                        {
                            Console.WriteLine($"{yatirilanPara} TL iade ediliyor. İşlem iptal edildi.");
                            break;
                        }
                    }
                }
            }
            Console.WriteLine("\nDevam etmek için bir tuşa basın.");
            Console.ReadKey();
        }

        static void AdminGirisSistemi()
        {
            Console.Write("yetkili Şifresini Giriniz: ");
            string sifre = Console.ReadLine();
            if (sifre == "1") AdminPanel(); // Şifre doğruysa paneli aç
            else Console.WriteLine("Hatalı Şifre! Yetkiniz yok.");
            Console.ReadKey();
        }

        static void AdminPanel()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("---  KONTROL PANELİ ---");
                Console.WriteLine("");
                Console.WriteLine("1. Yeni Ürün Ekle");
                Console.WriteLine("2. Ürün Fiyatı Güncelle");
                Console.WriteLine("3. Ürün Sil");
                Console.WriteLine("4. Ürün Listesini Görüntüle");
                Console.WriteLine("5. Günsonu Toplam Satış (Kasa)");
                Console.WriteLine("0. Çıkış");
                Console.Write("İşlem: ");
                string islem = Console.ReadLine();

                if (islem == "1")
                {
                    // Yeni nesne oluşturup listeye ekleme
                    Console.Write("Ürün Adı: "); string ad = Console.ReadLine();
                    Console.Write("Fiyatı: "); int fiyat = int.Parse(Console.ReadLine());
                    urunler.Add(new Urun { Ad = ad, Fiyat = fiyat });
                }
                else if (islem == "2")
                {
                    // İsme göre ürünü bulup fiyatını değiştirme
                    Console.Write("Fiyatı değişecek ürünün tam adı: "); string ad = Console.ReadLine();
                    var bulunanUrun = urunler.FirstOrDefault(u => u.Ad.ToLower() == ad.ToLower()); //Bir liste içerisinde belirli bir şarta uyan ilk elemanı getirir. Eğer listede o şarta uyan hiçbir eleman yoksa programın çökmesini engeller ve "boş" (null) değerini döndürür
                    if (bulunanUrun != null)
                    {
                        Console.Write("Yeni Fiyat: ");
                        bulunanUrun.Fiyat = int.Parse(Console.ReadLine());
                        Console.WriteLine("Güncellendi.");
                    }
                }
                else if (islem == "3")
                {
                    // Listediden ürün kaldırma
                    Console.Write("Silinecek ürün adı: "); string ad = Console.ReadLine();
                    urunler.RemoveAll(u => u.Ad.ToLower() == ad.ToLower()); //
                    Console.WriteLine("Ürün silindi.");
                }
                else if (islem == "4")
                {
                    // Tüm listeyi ekrana dökme
                    Console.WriteLine("\nSİSTEMDEKİ ÜRÜNLER:");
                    foreach (var u in urunler) Console.WriteLine($"- {u.Ad}: {u.Fiyat} TL"); //foreach döngüsü içinde gezerken, o listeden bir eleman silemezsin. Eğer ürün silmek istiyorsan admin panelinde yaptığımız gibi RemoveAll kullanmalı veya for döngüsüne dönmelisin.
                    Console.ReadKey();
                }
                //Döngü başladığında: u, listenin 1. elemanı (örneğin Kola) olur.İşlem bitip döngü başa döndüğünde: u artık listenin 2.elemanı(örneğin Fanta) olur.


                else if (islem == "5")
                {
                    // Toplam biriken parayı gösterme
                    Console.WriteLine($"\n[KASA] Günlük Toplam Kazanç: {toplamKasa} TL");
                    Console.ReadKey();
                }
                else if (islem == "0") break;
            }
        }
    }
}