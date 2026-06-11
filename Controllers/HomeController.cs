using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using ODPNEU.Data;
using ODPNEU.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace ODPNEU.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string email, string sifre)
        {
            var kullanici = _context.Kullanici
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Email == email && k.Sifre == sifre);

            if (kullanici == null)
            {
                ViewBag.Hata = "E-posta veya Şifre hatalı";
                return View();
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
                new Claim(ClaimTypes.Name, kullanici.Isim + " " + kullanici.Isim),
                new Claim(ClaimTypes.Role, kullanici.Rol.RolAdi)
            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = true };

            //2.COOKİE OLUŞTURMA (GİRİŞ)
            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
               new ClaimsPrincipal(claimsIdentity), authProperties);
            HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
            HttpContext.Session.SetString("KullaniciRol", kullanici.Rol.RolAdi);
            HttpContext.Session.SetString("KullaniciAdSoyad", kullanici.Isim + " " + kullanici.Soyisim);

            var rol = kullanici.Rol.RolAdi.Trim().ToLower();

            if (rol == "admin" ||
                rol == "öğretmen" || rol == "ögretmen" || rol == "ogretmen" ||
                rol == "öğrenci" || rol == "ögrenci" || rol == "ogrenci")
            {
                return RedirectToAction("AnaSayfa", "Home");
            }

            ViewBag.Hata = "Kullanıcı rolü tanımlı değil.";
            return View();

        }
        public IActionResult AnaSayfa()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");

            if (kullaniciId == null)
            {
                return RedirectToAction("Index");
            }

            var icerik = _context.AnaSayfaIcerikleri.FirstOrDefault();

            if (icerik == null)
            {
                icerik = new AnaSayfaIcerik
                {
                    Baslik = "ODPNEU Öğrenci Ders Programı Otomasyonu",
                    KisaAciklama = "Ders programlarının oluşturulması, danışman öğretmenlerin öğrenci ders kayıtlarını yönetmesi ve haftalık çizelgelerin görüntülenmesi için geliştirilmiş akademik yönetim sistemidir.",
                    SistemHakkinda = "ODPNEU sistemi; admin, öğretmen ve öğrenci rollerine göre farklı yetkiler sunan bir ders programı otomasyonudur. Sistem üzerinden dersler, sınıflar, kullanıcılar, danışmanlık işlemleri ve haftalık ders çizelgeleri yönetilebilir.\n\nAdmin otomatik ders programı oluşturabilir, program üzerinde düzenleme yapabilir, raporları görüntüleyebilir ve programları Excel veya PDF formatında dışa aktarabilir. Öğretmenler danışmanlık yaptığı öğrencilerin ders kayıtlarını yönetebilir. Öğrenciler ise kendilerine atanmış dersleri ve haftalık çizelgelerini görüntüleyebilir."
                };

                _context.AnaSayfaIcerikleri.Add(icerik);
                _context.SaveChanges();
            }
            
            var duyurular = _context.AnaSayfaDuyurulari
                .OrderByDescending(d => d.Sira)
                .ThenByDescending(d => d.Id)
                .ToList();

            if (!duyurular.Any())
            {
                duyurular = new List<AnaSayfaDuyuru>
        {
            new AnaSayfaDuyuru
            {
                Metin = "Ders programı oluşturma işlemleri admin paneli üzerinden yapılmaktadır.",
                RenkTipi = "primary",
                Sira = 1
            },
            new AnaSayfaDuyuru
            {
                Metin = "Öğrenci ders kayıtları danışman öğretmen veya yönetim tarafından düzenlenir.",
                RenkTipi = "warning",
                Sira = 2
            },
            new AnaSayfaDuyuru
            {
                Metin = "Haftalık çizelgeler PDF ve Excel formatında dışa aktarılabilir.",
                RenkTipi = "success",
                Sira = 3
            }
        };

                _context.AnaSayfaDuyurulari.AddRange(duyurular);
                _context.SaveChanges();
            }

            ViewBag.Icerik = icerik;
            ViewBag.Duyurular = duyurular;

            return View();
        }
        [Authorize(Roles = "Öğretmen,Ögretmen,Ogretmen")]
        public IActionResult OgrenciDersYonet(int id)
        {
            var ogretmenId = HttpContext.Session.GetInt32("KullaniciId");

            if (ogretmenId == null)
            {
                return RedirectToAction("Index");
            }

            var ogrenci = _context.Kullanici
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Id == id && k.Rol.RolAdi == "Öğrenci");

            if (ogrenci == null)
            {
                return NotFound();
            }

            if (ogrenci.DanismanOgretmenId != ogretmenId)
            {
                return Forbid();
            }

            var kayitliDersler = _context.ogrenciDersKayit
                .Include(k => k.Ders)
                .Where(k => k.OgrenciId == id)
                .ToList();

            var kayitliDersIdleri = kayitliDersler
                .Select(k => k.DersId)
                .ToList();

            var eklenebilirDersler = _context.dersler
                .Include(d => d.Egitmen)
                .Where(d => !kayitliDersIdleri.Contains(d.Id))
                .ToList();

            ViewBag.Ogrenci = ogrenci;
            ViewBag.EklenebilirDersler = eklenebilirDersler;

            return View(kayitliDersler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Öğretmen,Ögretmen,Ogretmen")]
        public IActionResult OgretmenDersEkle(int ogrenciId, int dersId)
        {
            var ogretmenId = HttpContext.Session.GetInt32("KullaniciId");

            if (ogretmenId == null)
            {
                return RedirectToAction("Index");
            }

            var ogrenci = _context.Kullanici
                .FirstOrDefault(k => k.Id == ogrenciId && k.DanismanOgretmenId == ogretmenId);

            if (ogrenci == null)
            {
                return Forbid();
            }

            bool zatenVar = _context.ogrenciDersKayit
                .Any(k => k.OgrenciId == ogrenciId && k.DersId == dersId);

            if (!zatenVar)
            {
                _context.ogrenciDersKayit.Add(new OgrenciDersKayit
                {
                    OgrenciId = ogrenciId,
                    DersId = dersId
                });

                _context.SaveChanges();
            }

            TempData["DersMesaji"] = "Ders öğrenciye eklendi.";
            return RedirectToAction("OgrenciDersYonet", new { id = ogrenciId });
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Öğretmen,Ögretmen,Ogretmen")]
        public IActionResult OgretmenDersBirak(int kayitId)
        {
            var ogretmenId = HttpContext.Session.GetInt32("KullaniciId");

            if (ogretmenId == null)
            {
                return RedirectToAction("Index");
            }

            var kayit = _context.ogrenciDersKayit
                .Include(k => k.Kullanici)
                .FirstOrDefault(k => k.Id == kayitId);

            if (kayit == null)
            {
                return NotFound();
            }

            if (kayit.Kullanici.DanismanOgretmenId != ogretmenId)
            {
                return Forbid();
            }

            int ogrenciId = kayit.OgrenciId;

            _context.ogrenciDersKayit.Remove(kayit);
            _context.SaveChanges();

            TempData["DersMesaji"] = "Ders öğrenciden çıkarıldı.";
            return RedirectToAction("OgrenciDersYonet", new { id = ogrenciId });
        }

        [HttpGet]
        public IActionResult AnaSayfaDuzenle()
        {
            var rol = HttpContext.Session.GetString("KullaniciRol");

            if (rol != "Admin")
            {
                return Forbid();
            }

            var icerik = _context.AnaSayfaIcerikleri.FirstOrDefault();

            if (icerik == null)
            {
                return RedirectToAction("AnaSayfa");
            }
            
            ViewBag.Duyurular = _context.AnaSayfaDuyurulari
                .OrderByDescending(d => d.Sira)
                .ThenByDescending(d => d.Id)
                .ToList();

            return View(icerik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AnaSayfaDuzenle(AnaSayfaIcerik icerik, List<string> duyuruMetinleri, List<string> duyuruRenkleri)
        {
            var rol = HttpContext.Session.GetString("KullaniciRol");

            if (rol != "Admin")
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Duyurular = _context.AnaSayfaDuyurulari
                    .OrderBy(d => d.Sira)
                    .ThenBy(d => d.Id)
                    .ToList();

                return View(icerik);
            }

            var mevcutIcerik = _context.AnaSayfaIcerikleri.FirstOrDefault();

            if (mevcutIcerik == null)
            {
                return RedirectToAction("AnaSayfa");
            }

            mevcutIcerik.Baslik = icerik.Baslik;
            mevcutIcerik.KisaAciklama = icerik.KisaAciklama;
            mevcutIcerik.SistemHakkinda = icerik.SistemHakkinda;

            var eskiDuyurular = _context.AnaSayfaDuyurulari.ToList();
            _context.AnaSayfaDuyurulari.RemoveRange(eskiDuyurular);

            for (int i = 0; i < duyuruMetinleri.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(duyuruMetinleri[i]))
                {
                    var renk = "primary";

                    if (duyuruRenkleri != null && i < duyuruRenkleri.Count && !string.IsNullOrWhiteSpace(duyuruRenkleri[i]))
                    {
                        renk = duyuruRenkleri[i];
                    }

                    _context.AnaSayfaDuyurulari.Add(new AnaSayfaDuyuru
                    {
                        Metin = duyuruMetinleri[i].Trim(),
                        RenkTipi = renk,
                        Sira = i + 1
                    });
                }
            }

            _context.SaveChanges();

            return RedirectToAction("AnaSayfa");
        }
        [Authorize(Roles = "Öğrenci,Ögrenci,Ogrenci")]
        public async Task<IActionResult> OgrenciPanel()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");

            if (kullaniciId == null) return RedirectToAction("Index");

            var ogrenci = await _context.Kullanici
                .Include(x => x.Rol)
                .Include(x => x.DanismanOgretmen)
                .Include(x => x.Sinif)
                .FirstOrDefaultAsync(x => x.Id == kullaniciId);

            if (ogrenci == null) return Content("Öğrenci bilgisi bulunamadı.");

            var atananDersler = await _context.ogrenciDersKayit
                .Include(ok => ok.Ders)
                .Where(ok => ok.OgrenciId == kullaniciId)
                .Select(ok => ok.Ders)
                .ToListAsync();

            ViewBag.DersProgrami = atananDersler;


            return View(ogrenci);
        }
        [Authorize(Roles = "Öğretmen,Ögretmen,Ogretmen")]
        public IActionResult DanismanOgrenciHaftalikCizelge(int id)
        {
            var ogretmenId = HttpContext.Session.GetInt32("KullaniciId");

            if (ogretmenId == null)
            {
                return RedirectToAction("Index");
            }

            var ogrenci = _context.Kullanici
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Id == id);

            if (ogrenci == null)
            {
                return NotFound();
            }

            var rol = ogrenci.Rol.RolAdi.Trim().ToLower();

            if (rol != "öğrenci" && rol != "ögrenci" && rol != "ogrenci")
            {
                return NotFound();
            }

            if (ogrenci.DanismanOgretmenId != ogretmenId)
            {
                return Forbid();
            }

            var dersIdleri = _context.ogrenciDersKayit
                .Where(k => k.OgrenciId == id)
                .Select(k => k.DersId)
                .ToList();

            var program = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .Where(d => dersIdleri.Contains(d.DersId))
                .ToList();

            ViewBag.OgrenciAdSoyad = ogrenci.Isim + " " + ogrenci.Soyisim;

            ViewBag.SaatSlotlari = new Dictionary<int, string>
            {
                { 1, "08:30 - 09:30" },
                { 2, "09:30 - 10:30" },
                { 3, "10:30 - 11:30" },
                { 4, "11:30 - 12:30" },
                { 5, "12:30 - 13:30" },
                { 6, "13:30 - 14:30" },
                { 7, "14:30 - 15:30" },
                { 8, "15:30 - 16:30" }
            };

            return View("DanismanOgrenciHaftalikCizelge", program);
        }
        [Authorize(Roles = "Öğretmen,Ögretmen,Ogretmen")]
        public IActionResult OgretmenPanel()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");

            if (kullaniciId == null)
            {
                return RedirectToAction("Index");
            }

            var ogretmen = _context.Kullanici
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Id == kullaniciId);

            if (ogretmen == null)
            {
                return NotFound();
            }

            var ogrenciler = _context.Kullanici
                .Include(k => k.Rol)
                .Include(k => k.Sinif)
                .Where(k => k.Rol.RolAdi == "Öğrenci" && k.DanismanOgretmenId == kullaniciId)
                .ToList();

            var dersler = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .Where(d => d.EgitmenId == kullaniciId)
                .GroupBy(d => d.DersId)
                .Select(g => g.First())
                .ToList();

            var viewModel = new ODPNEU.Models.OgretmenPanelViewModel
            {
                Ogretmen = ogretmen,
                Ogrenciler = ogrenciler,
                Dersler = dersler
            };

            return View(viewModel);
        }
        

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult YetkisizErisim()
        {
            return View();
        }

        [Authorize(Roles = "Öğretmen,Ögretmen,Ogretmen")]
        public IActionResult OgrenciDetay(int id, bool duzenle = false)
        {
            var ogretmenId = HttpContext.Session.GetInt32("KullaniciId");

            if (ogretmenId == null)
            {
                return RedirectToAction("Index");
            }

            var ogrenci = _context.Kullanici
                .Include(k => k.Rol)
                .Include(k => k.DanismanOgretmen)
                .Include(k => k.Sinif)
                .FirstOrDefault(k => k.Id == id);

            if (ogrenci == null)
            {
                return NotFound();
            }

            var rol = ogrenci.Rol.RolAdi.Trim().ToLower();

            if (rol != "öğrenci" && rol != "ögrenci" && rol != "ogrenci")
            {
                return NotFound();
            }

            if (ogrenci.DanismanOgretmenId != ogretmenId)
            {
                return Forbid();
            }

            ViewBag.Duzenle = duzenle;

            return View(ogrenci);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Öğretmen,Ögretmen,Ogretmen")]
        public IActionResult OgrenciDuzenle(int KullaniciId, string Isim, string Soyisim, string Email, string Sifre)
        {
            var girisYapanOgretmenId = HttpContext.Session.GetInt32("KullaniciId");

            if (girisYapanOgretmenId == null)
            {
                return RedirectToAction("Index");
            }

            var ogrenci = _context.Kullanici
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Id == KullaniciId && (k.Rol.RolAdi == "Öğrenci" || k.Rol.RolAdi == "Ogrenci"));

            if (ogrenci == null)
            {
                return NotFound();
            }

            // sadece danışmanı olduğu öğrenciyi düzenleyebilsin
            if (ogrenci.DanismanOgretmenId != girisYapanOgretmenId)
            {
                return Forbid();
            }

            ogrenci.Isim = Isim;
            ogrenci.Soyisim = Soyisim;
            ogrenci.Email = Email;
            ogrenci.Sifre = Sifre;

            _context.SaveChanges();

            return RedirectToAction("OgrenciDetay", new { id = ogrenci.Id });
        }

        public IActionResult SifreDegistir()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");

            if (kullaniciId == null)
            {
                return RedirectToAction("Index");
            }

            var kullanici = _context.Kullanici.FirstOrDefault(k => k.Id == kullaniciId);

            if (kullanici == null)
            {
                return NotFound();
            }

            return View(kullanici);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SifreDegistir(string MevcutSifre, string YeniSifre, string YeniSifreTekrar)
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");

            if (kullaniciId == null)
            {
                return RedirectToAction("Index");
            }

            var kullanici = _context.Kullanici.FirstOrDefault(k => k.Id == kullaniciId);

            if (kullanici == null)
            {
                return NotFound();
            }

            if (kullanici.Sifre != MevcutSifre)
            {
                ViewBag.Hata = "Mevcut şifre yanlış.";
                return View(kullanici);
            }

            if (YeniSifre != YeniSifreTekrar)
            {
                ViewBag.Hata = "Yeni şifreler eşleşmiyor.";
                return View(kullanici);
            }

            if (string.IsNullOrWhiteSpace(YeniSifre))
            {
                ViewBag.Hata = "Yeni şifre boş olamaz.";
                return View(kullanici);
            }

            kullanici.Sifre = YeniSifre;
            _context.SaveChanges();

            ViewBag.Basarili = "Şifreniz başarıyla güncellendi.";
            return View(kullanici);
        }
        [Authorize(Roles = "Öğretmen,Ögretmen,Ogretmen")]
        public IActionResult Ogrencilerim()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");

            if (kullaniciId == null)
            {
                return RedirectToAction("Index");
            }

            var ogrenciler = _context.Kullanici
                .Include(k => k.Rol)
                .Include(k => k.Sinif)
                .Where(k => k.Rol.RolAdi == "Öğrenci" && k.DanismanOgretmenId == kullaniciId)
                .ToList();

            return View(ogrenciler);
        }
        [Authorize(Roles = "Öğretmen,Ögretmen,Ogretmen")]
        public IActionResult OgretmenHaftalikCizelge()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");

            if (kullaniciId == null)
            {
                return RedirectToAction("Index");
            }

            var program = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .Where(d => d.EgitmenId == kullaniciId)
                .ToList();

            ViewBag.SaatSlotlari = new Dictionary<int, string>
            {
                { 1, "08:30 - 09:30" },
                { 2, "09:30 - 10:30" },
                { 3, "10:30 - 11:30" },
                { 4, "11:30 - 12:30" },
                { 5, "12:30 - 13:30" },
                { 6, "13:30 - 14:30" },
                { 7, "14:30 - 15:30" },
                { 8, "15:30 - 16:30" }
            };

            return View(program);
        }
        [Authorize(Roles = "Öğrenci,Ögrenci,Ogrenci")]
        public IActionResult OgrenciHaftalikCizelge()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");

            if (kullaniciId == null)
            {
                return RedirectToAction("Index");
            }

            var dersIdleri = _context.ogrenciDersKayit
                .Where(k => k.OgrenciId == kullaniciId)
                .Select(k => k.DersId)
                .ToList();

            var program = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .Where(d => dersIdleri.Contains(d.DersId))
                .ToList();

            ViewBag.SaatSlotlari = new Dictionary<int, string>
            {
                { 1, "08:30 - 09:30" },
                { 2, "09:30 - 10:30" },
                { 3, "10:30 - 11:30" },
                { 4, "11:30 - 12:30" },
                { 5, "12:30 - 13:30" },
                { 6, "13:30 - 14:30" },
                { 7, "14:30 - 15:30" },
                { 8, "15:30 - 16:30" }
            };

            return View(program);
        }
    }
}