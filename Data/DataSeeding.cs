using Microsoft.EntityFrameworkCore;
using ODPNEU.Models;

namespace ODPNEU.Data
{
    public static class DataSeeding
    {
        public static void Seed(IApplicationBuilder app)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetService<ApplicationDbContext>();
                if (context == null) return;

                // 1. ADIM: MIGRATION KONTROLÜ
                if (context.Database.GetPendingMigrations().Any())
                {
                    context.Database.Migrate();
                }

                // 2. ADIM: DERSLER
                if (!context.dersler.Any())
                {
                    context.dersler.AddRange(
                        new Dersler { DersKodu = "BTP202", DersAd = "Yazılım Mühendisliği", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP204", DersAd = "Veri Tabanı", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP206", DersAd = "Programlamaya Giriş", HaftalikSaat = 2 },
                        new Dersler { DersKodu = "BTP208", DersAd = "Bilgisayar Mimarisi", HaftalikSaat = 2 },
                        new Dersler { DersKodu = "BTP210", DersAd = "Bilgisayar Algoritması", HaftalikSaat = 2 },
                        new Dersler { DersKodu = "BTP212", DersAd = "Web Programlama", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP214", DersAd = "Mobil Programlama", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP216", DersAd = "Yapay Zekaya Giriş", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP218", DersAd = "Veri Bilimi Giriş", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP220", DersAd = "Siber Güvenlik", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP222", DersAd = "Bulut Bilişim", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP224", DersAd = "Veri Yapıları", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP226", DersAd = "Nesne Yönelimli Programlama", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP228", DersAd = "Veri Tabanı Yönetim Sistemleri", HaftalikSaat = 3 },
                        new Dersler { DersKodu = "BTP230", DersAd = "E-ticaret", HaftalikSaat = 2 }
                    );
                    context.SaveChanges(); // Her eklemeden sonra kaydetmek en güvenlisidir.
                }


                // 4. ADIM: ROLLER
                if (!context.Rol.Any())
                {
                    context.Rol.AddRange(
                        new Rol { RolAdi = "Admin" },
                        new Rol { RolAdi = "Öğretmen" },
                        new Rol { RolAdi = "Öğrenci" }
                    );
                    context.SaveChanges();
                }

                // 5. ADIM: SINIFLAR
                if (!context.siniflar.Any())
                {
                    context.siniflar.AddRange(
                        new Siniflar { BlokAdi = "Veterinerlik", SinifAd = "VT101" },
                        new Siniflar { BlokAdi = "Veterinerlik", SinifAd = "VT102" },
                        new Siniflar { BlokAdi = "Veterinerlik", SinifAd = "VT103" },
                        new Siniflar { BlokAdi = "İnovasyon", SinifAd = "IN101" },
                        new Siniflar { BlokAdi = "İnovasyon", SinifAd = "IN102" },
                        new Siniflar { BlokAdi = "İnovasyon", SinifAd = "IN103" }
                    );
                    context.SaveChanges();
                }

                // 6. ADIM: ÖĞRETMENLER VE ADMIN
                var adminRol = context.Rol.First(r => r.RolAdi == "Admin");
                var ogretmenRol = context.Rol.First(r => r.RolAdi == "Öğretmen");
                var ogrenciRol = context.Rol.First(r => r.RolAdi == "Öğrenci");

                // Tek bir kontrol yerine her kullanıcı için mail bazlı kontrol yapmak en sağlıklısıdır
                // Ancak hızlı çözüm için ana admin üzerinden kontrolü tutuyoruz.
                if (!context.Kullanici.Any(k => k.Email == "baran@odpneu.com"))
                {
                    context.Kullanici.AddRange(
                        new Kullanici { Isim = "Baran", Soyisim = "Admin", Email = "baran@odpneu.com", Sifre = "1234", RolId = adminRol.Id },
                        new Kullanici { Isim = "Zöhre", Soyisim = "Serttaş", Email = "zohre.serttas@neu.edu.tr", Sifre = "12345678", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Savaş", Soyisim = "İlgi", Email = "savas.ilgi@neu.edu.tr", Sifre = "123456", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Şahin", Soyisim = "Akdağ", Email = "sahin.akdag@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Cağrı", Soyisim = "Özkan", Email = "cagri.ozkan@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Ahmet", Soyisim = "İlhan", Email = "Ahmet.ilhan@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Kezban", Soyisim = "Kalpan", Email = "kezban.kalpan@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Cemal", Soyisim = "Kavalcıoğlu", Email = "cemal.kavalcioglu@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Hamit", Soyisim = "Altıparmak", Email = "hamit.altiparmak@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Kaan", Soyisim = "Uyar", Email = "kaan.uyar@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Ahmet", Soyisim = "Demir", Email = "ahmmet.demir@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Mustafa", Soyisim = "Türkoğlu", Email = "mustafa.turkoglu@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Pınar", Soyisim = "Şentürk", Email = "pınar.senturk@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Görkem", Soyisim = "Arslan", Email = "gorkem.arslan@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Ömer", Soyisim = "Kankaya", Email = "omer.kankaya@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id },
                        new Kullanici { Isim = "Hasan", Soyisim = "Dinler", Email = "hasan.dinler@neu.edu.tr", Sifre = "12345", RolId = ogretmenRol.Id }
                    );
                    context.SaveChanges();
                }
                // Kullanici.SinifId alanı ileride kaldırılabilir veya ayrı öğrenci akademik sınıf/grup sistemi kurulursa yeniden değerlendirilebilir.
                // 7. ADIM: ÖĞRENCİLER
                if (!context.Kullanici.Any(k => k.RolId == ogrenciRol.Id))
                {
                    // Danışmanları Mail üzerinden çekmek ID çakışmalarını önler
                    var zohre = context.Kullanici.First(k => k.Email == "zohre.serttas@neu.edu.tr");
                    var savas = context.Kullanici.First(k => k.Email == "savas.ilgi@neu.edu.tr");
                    var sahin = context.Kullanici.First(k => k.Email == "sahin.akdag@neu.edu.tr");
                    var cagri = context.Kullanici.First(k => k.Email == "cagri.ozkan@neu.edu.tr");
                    var ahmetI = context.Kullanici.First(k => k.Email == "Ahmet.ilhan@neu.edu.tr");
                    var kezban = context.Kullanici.First(k => k.Email == "kezban.kalpan@neu.edu.tr");
                    var cemal = context.Kullanici.First(k => k.Email == "cemal.kavalcioglu@neu.edu.tr");
                    var hamit = context.Kullanici.First(k => k.Email == "hamit.altiparmak@neu.edu.tr");

                    var inov101 = context.siniflar.First(s => s.SinifAd == "IN101");
                    var inov102 = context.siniflar.First(s => s.SinifAd == "IN102");
                    var inov103 = context.siniflar.First(s => s.SinifAd == "IN103");
                    var vet101 = context.siniflar.First(s => s.SinifAd == "VT101");
                    var vet102 = context.siniflar.First(s => s.SinifAd == "VT102");
                    var vet103 = context.siniflar.First(s => s.SinifAd == "VT103");

                    context.Kullanici.AddRange(
                        new Kullanici { Isim = "Ahmet", Soyisim = "Yılmaz", Email = "ahmet.yilmaz@std.neu.edu.tr", Sifre = "1111", RolId = ogrenciRol.Id, DanismanOgretmenId = zohre.Id, SinifId = inov101.Id },
                        new Kullanici { Isim = "Mehmet", Soyisim = "Demir", Email = "mehmet.demir@std.neu.edu.tr", Sifre = "2222", RolId = ogrenciRol.Id, DanismanOgretmenId = savas.Id, SinifId = inov102.Id },
                        new Kullanici { Isim = "Ayşe", Soyisim = "Kara", Email = "ayşe.kara@std.neu.edu.tr", Sifre = "3333", RolId = ogrenciRol.Id, DanismanOgretmenId = sahin.Id, SinifId = inov103.Id },
                        new Kullanici { Isim = "Fatma", Soyisim = "Çelik", Email = "fatma.celik@std.neu.edu.tr", Sifre = "1111", RolId = ogrenciRol.Id, DanismanOgretmenId = cagri.Id, SinifId = inov103.Id },
                        new Kullanici { Isim = "Ali", Soyisim = "Veli", Email = "ali.veli@std.neu.edu.tr", Sifre = "2222", RolId = ogrenciRol.Id, DanismanOgretmenId = ahmetI.Id, SinifId = vet101.Id },
                        new Kullanici { Isim = "Zeynep", Soyisim = "Yıldız", Email = "zeynep.yildiz@std.neu.edu.tr", Sifre = "3333", RolId = ogrenciRol.Id, DanismanOgretmenId = kezban.Id, SinifId = vet102.Id },
                        new Kullanici { Isim = "Emre", Soyisim = "Kaya", Email = "emre.kaya@std.neu.edu.tr", Sifre = "1111", RolId = ogrenciRol.Id, DanismanOgretmenId = cemal.Id, SinifId = vet103.Id },
                        new Kullanici { Isim = "Elif", Soyisim = "Öztürk", Email = "elif.ozturk@std.neu.edu.tr", Sifre = "2222", RolId = ogrenciRol.Id, DanismanOgretmenId = hamit.Id, SinifId = vet101.Id },
                        new Kullanici { Isim = "Murat", Soyisim = "Aslan", Email = "murat.aslan@std.neu.edu.tr", Sifre = "3333", RolId = ogrenciRol.Id, DanismanOgretmenId = zohre.Id, SinifId = inov101.Id },
                        new Kullanici { Isim = "Seda", Soyisim = "Çetin", Email = "seda.cetin@std.neu.edu.tr", Sifre = "1111", RolId = ogrenciRol.Id, DanismanOgretmenId = savas.Id, SinifId = inov102.Id },
                        new Kullanici { Isim = "Deniz", Soyisim = "Arslan", Email = "deniz.arslan@std.neu.edu.tr", Sifre = "2222", RolId = ogrenciRol.Id, DanismanOgretmenId = sahin.Id, SinifId = inov103.Id },
                        new Kullanici { Isim = "Ece", Soyisim = "Yılmaz", Email = "ece.yılmaz@std.neu.edu.tr", Sifre = "3333", RolId = ogrenciRol.Id, DanismanOgretmenId = cagri.Id, SinifId = vet101.Id },
                        new Kullanici { Isim = "Can", Soyisim = "Kurt", Email = "can.kurt@std.neu.edu.tr", Sifre = "1111", RolId = ogrenciRol.Id, DanismanOgretmenId = ahmetI.Id, SinifId = vet102.Id },
                        new Kullanici { Isim = "Sibel", Soyisim = "Demir", Email = "sibel.demir@std.neu.edu.tr", Sifre = "2222", RolId = ogrenciRol.Id, DanismanOgretmenId = kezban.Id, SinifId = vet103.Id },
                        new Kullanici { Isim = "Kerem", Soyisim = "Yıldırım", Email = "kerem.yildirim@std.neu.edu.tr", Sifre = "3333", RolId = ogrenciRol.Id, DanismanOgretmenId = cemal.Id, SinifId = vet101.Id },
                        new Kullanici { Isim = "Deniz", Soyisim = "Kara", Email = "deniz.kara@std.neu.edu.tr", Sifre = "1111", RolId = ogrenciRol.Id, DanismanOgretmenId = hamit.Id, SinifId = vet102.Id }
                    );
                    context.SaveChanges();
                }

                // 9. ADIM: ÖĞRENCİ DERS KAYIT
                if (!context.ogrenciDersKayit.Any())
                {
                    var ogrenci = context.Kullanici.FirstOrDefault(k => k.Email == "ahmet.yilmaz@std.neu.edu.tr");
                    var ders = context.dersler.FirstOrDefault(d => d.DersKodu == "BTP202");

                    if (ogrenci != null && ders != null)
                    {
                        context.ogrenciDersKayit.Add(new OgrenciDersKayit
                        {
                            OgrenciId = ogrenci.Id,
                            DersId = ders.Id
                        });
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}