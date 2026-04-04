// See https://aka.ms/new-console-template for more information
using System;

class Kitap
{
    // Alanlar: Kitap özellikleri
    public string baslik;
    public string yazar;
    public int sayfaSayisi;
    public double fiyat;
    public bool musaitMi;

    // Constructor:Kitap oluştururken çalışır.
    public Kitap(string baslik, string yazar, int sayfaSayisi, double fiyat)
    {
        this.baslik = baslik;
        this.yazar = yazar;
        this.sayfaSayisi = sayfaSayisi;
        this.fiyat = fiyat;
        this.musaitMi = true; // Başlangıçta kitap müsait mi değil mi kontrolünü yapar.
    }

    // Kitap bilgilerini ekrana yazdıran metottur.
    public void bilgileriYazdir()
    {
        Console.WriteLine("Başlık: " + baslik);
        Console.WriteLine("Yazar: " + yazar);
        Console.WriteLine("Sayfa Sayısı: " + sayfaSayisi);
        Console.WriteLine("Fiyat: " + fiyat + " TL");
        Console.WriteLine("Müsait Mi: " + musaitMi);
        Console.WriteLine("-----------------------------");
    }

    // Kitabı ödünç verme metodudur.
    public void oduncVer()
    {
        if (musaitMi == true)
        {
            musaitMi = false;
            Console.WriteLine(baslik + " adlı kitap ödünç verildi.");
        }
        else
        {
            Console.WriteLine(baslik + " adlı kitap zaten ödünçte.");
        }
    }

    // Kitabı iade etme metodudur.
    public void iadeEt()
    {
        if (musaitMi == false)
        {
            musaitMi = true;
            Console.WriteLine(baslik + " adlı kitap iade edildi.");
        }
        else
        {
            Console.WriteLine(baslik + " adlı kitap zaten kütüphanede.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // 10 farklı kitap nesnesi oluşturmaya yarar.
        Kitap k1 = new Kitap("Suç ve Ceza", "Dostoyevski", 600, 120);
        Kitap k2 = new Kitap("1984", "George Orwell", 350, 90);
        Kitap k3 = new Kitap("Kürk Mantolu Madonna", "Sabahattin Ali", 160, 70);
        Kitap k4 = new Kitap("Sefiller", "Victor Hugo", 1200, 150);
        Kitap k5 = new Kitap("Dorian Gray'in Portresi", "Oscar Wilde", 272, 70);
        Kitap k6 = new Kitap("Hayvan Çiftliği", "George Orwell", 150, 60);
        Kitap k7 = new Kitap("Dönüşüm", "Franz Kafka", 120, 50);
        Kitap k8 = new Kitap("Tutunamayanlar", "Oğuz Atay", 700, 140);
        Kitap k9 = new Kitap("Beyaz Diş", "Jack London", 300, 85);
        Kitap k10 = new Kitap("Martin Eden", "Jack London", 528, 120);

        // Tüm kitapların bilgilerini yazdırma kodudur.
        Console.WriteLine("KİTAP LİSTESİ");
        Console.WriteLine("=============================");
        k1.bilgileriYazdir();
        k2.bilgileriYazdir();
        k3.bilgileriYazdir();
        k4.bilgileriYazdir();
        k5.bilgileriYazdir();
        k6.bilgileriYazdir();
        k7.bilgileriYazdir();
        k8.bilgileriYazdir();
        k9.bilgileriYazdir();
        k10.bilgileriYazdir();

        // Ödünç verme ve iade işlemleri kodudur.
        Console.WriteLine("ÖDÜNÇ VE İADE İŞLEMLERİ");
        Console.WriteLine("=============================");
        k1.oduncVer();
        k3.oduncVer();
        k5.oduncVer();

        Console.WriteLine();

        k3.iadeEt();
        k5.iadeEt();

        Console.WriteLine();

        // İşlemlerden sonra bazı kitapların güncel bilgilerini tekrar yazdırır.
        Console.WriteLine("GÜNCEL DURUM");
        Console.WriteLine("=============================");
        k1.bilgileriYazdir();
        k3.bilgileriYazdir();
        k5.bilgileriYazdir();

        Console.ReadLine();
    }
}
