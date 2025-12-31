using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using KurumsalMimari;

namespace KurumsalMimari
{
    public class KurumsalContext : DbContext
    {
        public DbSet<Musteri> Musteriler { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=KurumsalDB_Final;Trusted_Connection=True;");
        }
    }
    public class Musteri
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(11)] 
        public string TCKN { get; set; }

        [Required]
        [MaxLength(50)]
        public string Ad { get; set; }

        [Required]
        [MaxLength(50)]
        public string Soyad { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string? Telefon { get; set; }
    }
}
namespace KurumsalBaslangic
{
    public interface IKaydedici
    {
        void Kaydet(string bilgi);
    }

    public class VeriTabaninaKaydedici : IKaydedici
    {
        public void Kaydet(string bilgi)
        {
            Console.WriteLine("Veritabanına insert edildi." + bilgi);
        }
    }
    public class BulutKaydedici : IKaydedici
    {
        public void Kaydet(string bilgi)
        {
            Console.WriteLine("Amazon Cloud'a yüklendi." + bilgi);
        }
    }
    public class SiparisYonetimi
    {
        private IKaydedici _kaydedici;
        public SiparisYonetimi(IKaydedici kaydedici)
        {
            _kaydedici = kaydedici;
        }
        public void SiparisVer()
        {
            _kaydedici.Kaydet("1 adet Laptop siparişi verildi");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new KurumsalContext())
            {
                var gelenMusterilerListesi = new List<Musteri>
    {
        new Musteri { TCKN="11111111111", Ad = "Elif", Soyad = "Çelik", Email = "elif@mail.com", Telefon = "555-111" },
        new Musteri { TCKN="22222222222", Ad = "Can", Soyad = "Aydın", Email = "can@mail.com", Telefon = "555-222" },
        new Musteri { TCKN="33333333333", Ad = "Zeynep", Soyad = "Şahin", Email = "zeynep@mail.com", Telefon = "555-333" }
    };

                Console.WriteLine($"Gelen Kayıt: {gelenMusterilerListesi.Count}");

                // 2. Veritabanındaki TC'leri Çek
                var gelenTCKNler = gelenMusterilerListesi.Select(m => m.TCKN).ToList();

                var veritabanindakiTCKNler = context.Musteriler
                    .Where(m => gelenTCKNler.Contains(m.TCKN))
                    .Select(m => m.TCKN)
                    .ToList();

                Console.WriteLine($"İçeride Zaten Olanlar: {string.Join(", ", veritabanindakiTCKNler)}");

                // 3. Filtreleme (Sadece veritabanında OLMAYANLARI al)
                var eklenecekMusteriler = gelenMusterilerListesi
                    .Where(m => !veritabanindakiTCKNler.Contains(m.TCKN))
                    .ToList();

                // 4. Kaydetme İşlemi
                if (eklenecekMusteriler.Count > 0)
                {
                    Console.WriteLine($"\n{eklenecekMusteriler.Count} adet yeni kayıt ekleniyor...");
                    context.Musteriler.AddRange(eklenecekMusteriler);

                    // HATA YAKALAMA BLOĞU (Enterprise Standartı)
                    try
                    {
                        context.SaveChanges();
                        Console.WriteLine("BAŞARILI! Kayıtlar eklendi.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("HATA OLUŞTU!");
                        Console.WriteLine("Hata Mesajı: " + ex.Message);

                        // Asıl detay genelde InnerException'dadır
                        if (ex.InnerException != null)
                        {
                            Console.WriteLine("Detaylı Hata (SQL): " + ex.InnerException.Message);
                        }
                        Console.WriteLine("--------------------------------------------------");
                    }
                }




                IKaydedici bulutAraci = new BulutKaydedici();
                SiparisYonetimi yonetici = new SiparisYonetimi(bulutAraci);
                yonetici.SiparisVer();
                IKaydedici dbAraci = new VeriTabaninaKaydedici();
                SiparisYonetimi yeniYonetici = new SiparisYonetimi(dbAraci);
                yeniYonetici.SiparisVer();
                Console.WriteLine("\n -------------------------------\n");
                List<Urun> sepet = new List<Urun>()
            {
                new Urun { Ad = "Mouse", Fiyat = 500 },
                new Urun { Ad = "Laptop", Fiyat = 20000 },
                new Urun { Ad = "Klavye", Fiyat = 1500 },
                new Urun { Ad = "Monitör", Fiyat = 30000 },
                new Urun { Ad = "Kulaklık", Fiyat = 2000 }
            };

                foreach (var urun in sepet) Console.WriteLine(urun.Ad + " - " + urun.Fiyat);
                Console.WriteLine("\n-------------------------------------");

                var pahaliUrunler = sepet.Where(x => x.Fiyat > 5000).ToList();
                Console.WriteLine("\n---------PAHALI ÜRÜNLER---------------");
                foreach (var u in pahaliUrunler)
                {
                    Console.WriteLine(u.Ad + "(" + u.Fiyat + " TL)");
                }

                var urunK = sepet.Where(x => x.Ad.StartsWith("K")).ToList();
                Console.Write("\n-----------K İLE BAŞLAYAN ÜRÜNLER--------\n");
                foreach (var u in urunK)
                {
                    Console.WriteLine(u.Ad);
                }

                var siraliUrunler = sepet.OrderBy(x => x.Fiyat).ToList();
                Console.WriteLine("\n----------SIRALI ÜRÜNLER----------------");
                foreach (var u in siraliUrunler)
                {
                    Console.WriteLine(u.Ad + " -> " + u.Fiyat);
                }

                double toplam = sepet.Sum(x => x.Fiyat);
                Console.WriteLine("\nTOPLAM TUTAR: " + toplam + " TL");

                Console.ReadKey();
            }
        }

        public class Urun()
        {
            public string Ad { get; set; }
            private double _fiyat;
            public double Fiyat
            {
                get
                {
                    return _fiyat;
                }
                set
                {
                    if (value < 0)
                    {
                        _fiyat = 0;
                    }
                    else
                    {
                        _fiyat = value;
                    }
                }
            }
        }
    }
}
