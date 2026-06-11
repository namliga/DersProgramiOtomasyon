using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ODPNEU.Data;
using ODPNEU.Models;
using ClosedXML.Excel;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.Authorization;

namespace ODPNEU.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult KullaniciDetay(int id, bool duzenle = false)
        {
            var kullanici = _context.Kullanici
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Id == id);

            if (kullanici == null)
            {
                return NotFound();
            }

            var roller = _context.Rol.ToList();
            ViewBag.Roller = roller;
            ViewBag.Duzenle = duzenle;

            return View(kullanici);
        }

        public IActionResult KullaniciDuzenle(int id)
        {
            var kullanici = _context.Kullanici.FirstOrDefault(k => k.Id == id);

            if (kullanici == null)
            {
                return NotFound();
            }

            return View(kullanici);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KullaniciDuzenle(Kullanici model)
        {
            var kullanici = _context.Kullanici.FirstOrDefault(k => k.Id == model.Id);

            if (kullanici == null)
            {
                return NotFound();
            }

            kullanici.Isim = model.Isim;
            kullanici.Soyisim = model.Soyisim;
            kullanici.Email = model.Email;
            kullanici.Sifre = model.Sifre;
            kullanici.RolId = model.RolId;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult KullaniciSil(int id)
        {
            var girisYapanId = HttpContext.Session.GetInt32("KullaniciId");

            if (girisYapanId == id)
            {
                TempData["KullaniciMesaji"] = "Kendi kullanıcı hesabınızı silemezsiniz.";
                return RedirectToAction("Index");
            }

            var kullanici = _context.Kullanici.Find(id);

            if (kullanici == null)
            {
                return NotFound();
            }

            _context.Kullanici.Remove(kullanici);
            _context.SaveChanges();

            TempData["KullaniciMesaji"] = "Kullanıcı başarıyla silindi.";

            return RedirectToAction("Index");
        }

        public IActionResult ProgramListesiExcel()
        {
            var program = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .OrderBy(d => d.Gun)
                .ThenBy(d => d.Sinif.BlokAdi)
                .ThenBy(d => d.Sinif.SinifAd)
                .ThenBy(d => d.SaatSlotu)
                .ToList();

            var saatSlotlari = new Dictionary<int, string>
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

            string GunAdi(DayOfWeek gun)
            {
                return gun switch
                {
                    DayOfWeek.Monday => "Pazartesi",
                    DayOfWeek.Tuesday => "Salı",
                    DayOfWeek.Wednesday => "Çarşamba",
                    DayOfWeek.Thursday => "Perşembe",
                    DayOfWeek.Friday => "Cuma",
                    _ => gun.ToString()
                };
            }

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Program Listesi");

                worksheet.Cell(1, 1).Value = "Ders Kodu";
                worksheet.Cell(1, 2).Value = "Ders Adı";
                worksheet.Cell(1, 3).Value = "Öğretmen";
                worksheet.Cell(1, 4).Value = "Blok / Fakülte";
                worksheet.Cell(1, 5).Value = "Sınıf";
                worksheet.Cell(1, 6).Value = "Gün";
                worksheet.Cell(1, 7).Value = "Saat";

                int satir = 2;

                foreach (var item in program)
                {
                    worksheet.Cell(satir, 1).Value = item.Ders.DersKodu;
                    worksheet.Cell(satir, 2).Value = item.Ders.DersAd;
                    worksheet.Cell(satir, 3).Value = item.Egitmen.Isim + " " + item.Egitmen.Soyisim;
                    worksheet.Cell(satir, 4).Value = item.Sinif.BlokAdi;
                    worksheet.Cell(satir, 5).Value = item.Sinif.SinifAd;
                    worksheet.Cell(satir, 6).Value = GunAdi(item.Gun);
                    worksheet.Cell(satir, 7).Value = saatSlotlari.ContainsKey(item.SaatSlotu)
                        ? saatSlotlari[item.SaatSlotu]
                        : "Bilinmiyor";

                    satir++;
                }

                var headerRange = worksheet.Range(1, 1, 1, 7);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "DersProgramiListesi.xlsx"
                    );
                }
            }
        }

        public IActionResult HaftalikCizelgeExcel()
        {
            var program = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .ToList();

            var saatSlotlari = new Dictionary<int, string>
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

            var gunler = new List<DayOfWeek>
            {
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday
            };
            string GunAdi(DayOfWeek gun)
            {
                return gun switch
                {
                    DayOfWeek.Monday => "Pazartesi",
                    DayOfWeek.Tuesday => "Salı",
                    DayOfWeek.Wednesday => "Çarşamba",
                    DayOfWeek.Thursday => "Perşembe",
                    DayOfWeek.Friday => "Cuma",
                    _ => gun.ToString()
                };
            }

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Haftalık Çizelge");

                worksheet.Cell(1, 1).Value = "Saat";

                for (int i = 0; i < gunler.Count; i++)
                {
                    worksheet.Cell(1, i + 2).Value = GunAdi(gunler[i]);
                }

                int satir = 2;

                foreach (var slot in saatSlotlari)
                {
                    worksheet.Cell(satir, 1).Value = slot.Value;

                    for (int i = 0; i < gunler.Count; i++)
                    {
                        var gun = gunler[i];

                        var kayitlar = program
                            .Where(p => p.Gun == gun && p.SaatSlotu == slot.Key)
                            .ToList();

                        if (kayitlar.Any())
                        {
                            var hucreMetni = string.Join(Environment.NewLine, kayitlar.Select(k =>
                                $"{k.Ders.DersKodu} - {k.Ders.DersAd}" + Environment.NewLine +
                                $"{k.Sinif.BlokAdi} - {k.Sinif.SinifAd}" + Environment.NewLine +
                                $"{k.Egitmen.Isim} {k.Egitmen.Soyisim}"
                            ));

                            worksheet.Cell(satir, i + 2).Value = hucreMetni;
                            worksheet.Cell(satir, i + 2).Style.Alignment.WrapText = true;
                        }
                        else
                        {
                            worksheet.Cell(satir, i + 2).Value = "-";
                        }
                    }

                    satir++;
                }

                var kullanilanAlan = worksheet.RangeUsed();

                if (kullanilanAlan != null)
                {
                    // Genel tablo görünümü
                    kullanilanAlan.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    kullanilanAlan.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    kullanilanAlan.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    kullanilanAlan.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    kullanilanAlan.Style.Alignment.WrapText = true;

                    // Başlık satırı
                    var headerRange = worksheet.Range(1, 1, 1, 6);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    // Saat sütunu
                    var saatSutunu = worksheet.Range(2, 1, satir - 1, 1);
                    saatSutunu.Style.Font.Bold = true;
                    saatSutunu.Style.Fill.BackgroundColor = XLColor.FromHtml("#F2F2F2");

                    // Veri alanı
                    var veriAlani = worksheet.Range(2, 2, satir - 1, 6);
                    veriAlani.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    veriAlani.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    // Ölçüler
                    worksheet.Column(1).Width = 18;

                    for (int col = 2; col <= 6; col++)
                    {
                        worksheet.Column(col).Width = 38;
                    }

                    for (int row = 1; row <= satir - 1; row++)
                    {
                        worksheet.Row(row).Height = row == 1 ? 28 : 70;
                    }

                    // Üst başlığı sabitle
                    worksheet.SheetView.FreezeRows(1);
                }


                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "HaftalikDersCizelgesi.xlsx"
                    );
                }
            }
        }

        public IActionResult ProgramListesiPdf()
        {
            var program = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .OrderBy(d => d.Gun)
                .ThenBy(d => d.Sinif.BlokAdi)
                .ThenBy(d => d.Sinif.SinifAd)
                .ThenBy(d => d.SaatSlotu)
                .ToList();

            var saatSlotlari = new Dictionary<int, string>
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

            string GunAdi(DayOfWeek gun)
            {
                return gun switch
                {
                    DayOfWeek.Monday => "Pazartesi",
                    DayOfWeek.Tuesday => "Salı",
                    DayOfWeek.Wednesday => "Çarşamba",
                    DayOfWeek.Thursday => "Perşembe",
                    DayOfWeek.Friday => "Cuma",
                    _ => gun.ToString()
                };
            }

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(25);
                    page.Size(PageSizes.A4.Landscape());

                    page.Header()
                        .Text("Ders Programı Listesi")
                        .SemiBold()
                        .FontSize(18)
                        .AlignCenter();

                    page.Content().PaddingTop(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1.2f);
                        });

                        table.Header(header =>
                        {
                            string[] basliklar =
                            {
                                "Ders Kodu",
                                "Ders Adı",
                                "Öğretmen",
                                "Blok/Fakülte",
                                "Sınıf",
                                "Gün",
                                "Saat"
                            };

                            foreach (var baslik in basliklar)
                            {
                                header.Cell()
                                    .Background(Colors.Grey.Lighten2)
                                    .Border(1)
                                    .Padding(5)
                                    .AlignCenter()
                                    .Text(baslik)
                                    .SemiBold()
                                    .FontSize(9);
                            }
                        });

                        foreach (var item in program)
                        {
                            table.Cell().Border(1).Padding(4).AlignCenter().Text(item.Ders.DersKodu).FontSize(8);
                            table.Cell().Border(1).Padding(4).Text(item.Ders.DersAd).FontSize(8);
                            table.Cell().Border(1).Padding(4).Text(item.Egitmen.Isim + " " + item.Egitmen.Soyisim).FontSize(8);
                            table.Cell().Border(1).Padding(4).Text(item.Sinif.BlokAdi).FontSize(8);
                            table.Cell().Border(1).Padding(4).AlignCenter().Text(item.Sinif.SinifAd).FontSize(8);
                            table.Cell().Border(1).Padding(4).AlignCenter().Text(GunAdi(item.Gun)).FontSize(8);
                            table.Cell().Border(1).Padding(4).AlignCenter().Text(
                                saatSlotlari.ContainsKey(item.SaatSlotu)
                                    ? saatSlotlari[item.SaatSlotu]
                                    : "Bilinmiyor"
                            ).FontSize(8);
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("ODPNEU - Ders Programı Otomasyonu | ");
                            text.CurrentPageNumber();
                            text.Span(" / ");
                            text.TotalPages();
                        });
                });
            }).GeneratePdf();

            return File(pdf, "application/pdf", "DersProgramiListesi.pdf");
        }

        public IActionResult AdminOgrenciHaftalikCizelge(int id)
        {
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

            return View(program);
        }

        public IActionResult AdminOgretmenHaftalikCizelge(int id)
        {
            var ogretmen = _context.Kullanici
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Id == id);

            if (ogretmen == null)
            {
                return NotFound();
            }

            var rol = ogretmen.Rol.RolAdi.Trim().ToLower();

            if (rol != "öğretmen" && rol != "ögretmen" && rol != "ogretmen")
            {
                return NotFound();
            }

            var program = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .Where(d => d.EgitmenId == id)
                .ToList();

            ViewBag.OgretmenAdSoyad = ogretmen.Isim + " " + ogretmen.Soyisim;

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

        public IActionResult HaftalikCizelgePdf()
        {
            var program = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .ToList();

            var saatSlotlari = new Dictionary<int, string>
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

            var gunler = new List<DayOfWeek>
            {
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday
            };

            string GunAdi(DayOfWeek gun)
            {
                return gun switch
                {
                    DayOfWeek.Monday => "Pazartesi",
                    DayOfWeek.Tuesday => "Salı",
                    DayOfWeek.Wednesday => "Çarşamba",
                    DayOfWeek.Thursday => "Perşembe",
                    DayOfWeek.Friday => "Cuma",
                    _ => gun.ToString()
                };
            }

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(20);
                    page.Size(PageSizes.A4.Landscape());

                    page.Header()
                        .Text("Haftalık Ders Çizelgesi")
                        .SemiBold()
                        .FontSize(18)
                        .AlignCenter();

                    page.Content().PaddingTop(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(80);

                            foreach (var gun in gunler)
                            {
                                columns.RelativeColumn();
                            }
                        });

                        table.Header(header =>
                        {
                            header.Cell()
                                .Background(Colors.Grey.Lighten2)
                                .Border(1)
                                .Padding(5)
                                .AlignCenter()
                                .Text("Saat")
                                .SemiBold()
                                .FontSize(9);

                            foreach (var gun in gunler)
                            {
                                header.Cell()
                                    .Background(Colors.Grey.Lighten2)
                                    .Border(1)
                                    .Padding(5)
                                    .AlignCenter()
                                    .Text(GunAdi(gun))
                                    .SemiBold()
                                    .FontSize(9);
                            }
                        });

                        foreach (var slot in saatSlotlari)
                        {
                            table.Cell()
                                .Background(Colors.Grey.Lighten4)
                                .Border(1)
                                .Padding(5)
                                .AlignCenter()
                                .AlignMiddle()
                                .Text(slot.Value)
                                .SemiBold()
                                .FontSize(8);

                            foreach (var gun in gunler)
                            {
                                var kayitlar = program
                                    .Where(p => p.Gun == gun && p.SaatSlotu == slot.Key)
                                    .ToList();

                                var hucreMetni = kayitlar.Any()
                                    ? string.Join("\n\n", kayitlar.Select(k =>
                                        $"{k.Ders.DersKodu} - {k.Ders.DersAd}\n{k.Sinif.BlokAdi} - {k.Sinif.SinifAd}\n{k.Egitmen.Isim} {k.Egitmen.Soyisim}"
                                    ))
                                    : "-";

                                table.Cell()
                                    .Border(1)
                                    .Padding(5)
                                    .AlignCenter()
                                    .AlignMiddle()
                                    .Text(hucreMetni)
                                    .FontSize(7);
                            }
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("ODPNEU - Haftalık Ders Çizelgesi | ");
                            text.CurrentPageNumber();
                            text.Span(" / ");
                            text.TotalPages();
                        });
                });
            }).GeneratePdf();

            return File(pdf, "application/pdf", "HaftalikDersCizelgesi.pdf");
        }

        //  TÜM KULLANICILARI LİSTELE
        public IActionResult Index(string ara)
        {
            var kullanicilar = _context.Kullanici
                .Include(k => k.Rol)
                .AsQueryable();

            if (!string.IsNullOrEmpty(ara))
            {
                kullanicilar = kullanicilar.Where(k =>
                    k.Isim.Contains(ara) ||
                    k.Soyisim.Contains(ara) ||
                    k.Email.Contains(ara));
            }

            ViewBag.ToplamKullanici = _context.Kullanici.Count();

            ViewBag.ToplamOgrenci = _context.Kullanici
                .Include(k => k.Rol)
                .Count(k => k.Rol.RolAdi == "Öğrenci");

            ViewBag.ToplamOgretmen = _context.Kullanici
                .Include(k => k.Rol)
                .Count(k => k.Rol.RolAdi == "Öğretmen");

            ViewBag.DanismaniYok = _context.Kullanici
                .Include(k => k.Rol)
                .Count(k => k.Rol.RolAdi == "Öğrenci" && k.DanismanOgretmenId == null);

            ViewBag.ToplamSinif = _context.siniflar.Count();

            ViewBag.ToplamDers = _context.dersler.Count();

            return View(kullanicilar.ToList());
        }
        
        
        // OgrenciListesi
        public IActionResult OgrenciListesi()
        {
            var ogrenciler = _context.Kullanici
                .Include(k => k.Rol)
                .Include(k => k.Sinif)
                .Include(k => k.DanismanOgretmen)
                .Where(k => k.Rol.RolAdi == "Öğrenci")
                .ToList();

            var ogretmenler = _context.Kullanici
                .Include(k => k.Rol)
                .Where(k => k.Rol.RolAdi == "Öğretmen")
                .ToList();

            ViewBag.Ogretmenler = ogretmenler;

            return View(ogrenciler);
        }

        public IActionResult OgretmenListesi()
        {
            var ogretmenler = _context.Kullanici
                .Include(k => k.Rol)
                .Where(k => k.Rol.RolAdi == "Öğretmen")
                .ToList();

            return View(ogretmenler);
        }
        [HttpGet]
        public IActionResult KullaniciEkle()
        {
            ViewBag.Roller = _context.Rol.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KullaniciEkle(Kullanici kullanici)
        {
            var culture = new System.Globalization.CultureInfo("tr-TR");

            if (!string.IsNullOrWhiteSpace(kullanici.Isim))
            {
                kullanici.Isim = culture.TextInfo.ToTitleCase(
                    kullanici.Isim.Trim().ToLower(culture)
                );
            }

            if (!string.IsNullOrWhiteSpace(kullanici.Soyisim))
            {
                kullanici.Soyisim = culture.TextInfo.ToTitleCase(
                    kullanici.Soyisim.Trim().ToLower(culture)
                );
            }

            if (!string.IsNullOrWhiteSpace(kullanici.Email))
            {
                kullanici.Email = kullanici.Email.Trim().ToLower();

                if (kullanici.Email.Contains("@"))
                {
                    ModelState.AddModelError("Email", "E-posta uzantısı sistem tarafından eklenmektedir. Lütfen sadece kullanıcı adını yazınız.");
                }
                else
                {
                    kullanici.Email = kullanici.Email + "@neu.edu.tr";
                }
            }

            if (string.IsNullOrWhiteSpace(kullanici.Email))
            {
                ModelState.AddModelError("Email", "E-posta kullanıcı adı zorunludur.");
            }

            bool emailVarMi = _context.Kullanici.Any(k => k.Email == kullanici.Email);

            if (emailVarMi)
            {
                ModelState.AddModelError("Email", "Bu e-posta adresi sistemde zaten kayıtlıdır.");
            }

            if (ModelState.IsValid)
            {
                _context.Kullanici.Add(kullanici);
                _context.SaveChanges();

                TempData["KullaniciMesaji"] = "Kullanıcı başarıyla eklendi.";

                return RedirectToAction("Index");
            }

            ViewBag.Roller = _context.Rol.ToList();
            return View(kullanici);
        }

        public IActionResult SinifListesi()
        {
            var siniflar = _context.siniflar
                .OrderBy(s => s.BlokAdi)
                .ThenBy(s => s.SinifAd)
                .ToList();

            return View(siniflar);
        }

        [HttpGet]
        public IActionResult SinifSil(int id)
        {
            var sinif = _context.siniflar.Find(id);

            if (sinif == null)
                return NotFound();

            _context.siniflar.Remove(sinif);
            _context.SaveChanges();

            return RedirectToAction("SinifListesi");
        }
        [HttpGet]
        public IActionResult SinifDuzenle(int id)
        {
            var sinif = _context.siniflar.Find(id);

            if (sinif == null)
                return NotFound();

            return View(sinif);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SinifDuzenle(Siniflar sinif)
        {
            if (ModelState.IsValid)
            {
                var culture = new System.Globalization.CultureInfo("tr-TR");

                sinif.BlokAdi = culture.TextInfo.ToTitleCase(
                    sinif.BlokAdi.Trim().ToLower(culture));

                sinif.SinifAd = sinif.SinifAd.Trim().ToUpper();

                _context.siniflar.Update(sinif);
                _context.SaveChanges();

                return RedirectToAction("SinifListesi");
            }

            return View(sinif);
        }

        [HttpGet]
        public IActionResult DersDuzenle(int id)
        {
            var ders = _context.dersler
                .FirstOrDefault(d => d.Id == id);

            if (ders == null)
            {
                return NotFound();
            }

            var ogretmenler = _context.Kullanici
                .Include(k => k.Rol)
                .Where(k => k.Rol.RolAdi == "Öğretmen")
                .ToList();

            ViewBag.Ogretmenler = ogretmenler;

            return View(ders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DersDuzenle(Dersler ders)
        {
            if (ModelState.IsValid)
            {
                var culture = new System.Globalization.CultureInfo("tr-TR");

                if (!string.IsNullOrWhiteSpace(ders.DersKodu))
                {
                    ders.DersKodu = ders.DersKodu.Trim().ToUpper();
                }

                if (!string.IsNullOrWhiteSpace(ders.DersAd))
                {
                    ders.DersAd = culture.TextInfo.ToTitleCase(
                        ders.DersAd.Trim().ToLower(culture)
                    );
                }

                _context.dersler.Update(ders);
                _context.SaveChanges();

                return RedirectToAction("DersListesi");
            }

            ViewBag.Ogretmenler = _context.Kullanici
                .Include(k => k.Rol)
                .Where(k => k.Rol.RolAdi == "Öğretmen")
                .ToList();

            return View(ders);
        }

        [HttpGet]
        public IActionResult DersSil(int id)
        {
            var ders = _context.dersler.Find(id);

            if (ders == null)
            {
                return NotFound();
            }

            _context.dersler.Remove(ders);
            _context.SaveChanges();

            return RedirectToAction("DersListesi");
        }

        [HttpGet]
        public IActionResult SinifEkle()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SinifEkle(Siniflar sinif)
        {
            if (ModelState.IsValid)
            {
                var culture = new System.Globalization.CultureInfo("tr-TR");

                if (!string.IsNullOrWhiteSpace(sinif.BlokAdi))
                {
                    sinif.BlokAdi = culture.TextInfo.ToTitleCase(
                        sinif.BlokAdi.Trim().ToLower(culture)
                    );
                }

                if (!string.IsNullOrWhiteSpace(sinif.SinifAd))
                {
                    sinif.SinifAd = sinif.SinifAd.Trim().ToUpper();
                }

                _context.siniflar.Add(sinif);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(sinif);
        }

        public IActionResult DersListesi()
        {
            var dersler = _context.dersler
                .Include(d => d.Egitmen)
                .ToList();

            var ogretmenler = _context.Kullanici
                .Include(k => k.Rol)
                .Where(k => k.Rol.RolAdi == "Öğretmen")
                .ToList();

            ViewBag.Ogretmenler = ogretmenler;

            return View(dersler);
        }
        [HttpGet]
        public IActionResult DersEkle()
        {
            var ogretmenler = _context.Kullanici
                .Include(k => k.Rol)
                .Where(k => k.Rol.RolAdi == "Öğretmen")
                .ToList();

            ViewBag.Ogretmenler = ogretmenler;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DersEkle(Dersler ders)
        {
            if (ModelState.IsValid)
            {
                // Ders kodu büyük harf
                if (!string.IsNullOrWhiteSpace(ders.DersKodu))
                {
                    ders.DersKodu = ders.DersKodu.Trim().ToUpper();
                }

                // Ders adı kelime baş harfleri büyük
                if (!string.IsNullOrWhiteSpace(ders.DersAd))
                {
                    var culture = new System.Globalization.CultureInfo("tr-TR");
                    ders.DersAd = culture.TextInfo.ToTitleCase(ders.DersAd.Trim().ToLower(culture));
                }

                _context.dersler.Add(ders);
                _context.SaveChanges();

                return RedirectToAction("DersListesi");
            }

            var ogretmenler = _context.Kullanici
                .Include(k => k.Rol)
                .Where(k => k.Rol.RolAdi == "Öğretmen")
                .ToList();

            ViewBag.Ogretmenler = ogretmenler;

            return View(ders);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DanismanAta(int ogrenciId, int ogretmenId)
        {
            var ogrenci = _context.Kullanici
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Id == ogrenciId);

            if (ogrenci == null)
            {
                TempData["OgrenciMesaji"] = "Öğrenci bulunamadı.";
                return RedirectToAction("OgrenciListesi");
            }

            var ogrenciRol = ogrenci.Rol.RolAdi.Trim().ToLower();

            if (ogrenciRol != "öğrenci" && ogrenciRol != "ögrenci" && ogrenciRol != "ogrenci")
            {
                TempData["OgrenciMesaji"] = "Danışman atama işlemi sadece öğrenciler için yapılabilir.";
                return RedirectToAction("OgrenciListesi");
            }

            var ogretmen = _context.Kullanici
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Id == ogretmenId);

            if (ogretmen == null)
            {
                TempData["OgrenciMesaji"] = "Seçilen öğretmen bulunamadı.";
                return RedirectToAction("OgrenciListesi");
            }

            var ogretmenRol = ogretmen.Rol.RolAdi.Trim().ToLower();

            if (ogretmenRol != "öğretmen" && ogretmenRol != "ögretmen" && ogretmenRol != "ogretmen")
            {
                TempData["OgrenciMesaji"] = "Danışman olarak sadece öğretmen rolündeki kullanıcılar atanabilir.";
                return RedirectToAction("OgrenciListesi");
            }

            ogrenci.DanismanOgretmenId = ogretmenId;

            _context.SaveChanges();

            TempData["OgrenciMesaji"] = "Danışman öğretmen başarıyla güncellendi.";

            return RedirectToAction("OgrenciListesi");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult OgretmenAtaDerse(int dersId, int ogretmenId)
        {
            var ders = _context.dersler.FirstOrDefault(d => d.Id == dersId);

            if (ders == null)
                return NotFound();

            ders.EgitmenId = ogretmenId;

            _context.SaveChanges();

            return RedirectToAction("DersListesi");
        }

        public IActionResult ProgramOlustur()
        {
            var dersler = _context.dersler
                .Include(d => d.Egitmen)
                .Where(d => d.EgitmenId != null)
                .ToList();

            var siniflar = _context.siniflar.ToList();

            ViewBag.Dersler = dersler;
            ViewBag.Siniflar = siniflar;

            ViewBag.Gunler = new List<string>
            {
                "Pazartesi",
                "Salı",
                "Çarşamba",
                "Perşembe",
                "Cuma"
            };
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
            return View();
        }

        // Ders atama motoru dördüncü sürüm
        // Dengeli Gün kullanımı
        // Dengeli öğretmen kullanımı
        // Dengeli sınıf kullanımı
        // Dengeli saat kullanımı
        // 2 veya 3 saatlik dersler için önce aynı gün art arda 2 slot bulmaya çalışır
        // 3 saatlik dersler için önce aynı gün art arda 2 slot bulur, sonra farklı bir gün tek slot bulmaya çalışır

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult OtomatikProgramOlustur()
        {
            var ogretmensizDersler = _context.dersler
                .Where(d => d.EgitmenId == null)
                .ToList();

            if (ogretmensizDersler.Any())
            {
                TempData["ProgramMesaji"] = "Öğretmeni atanmamış dersler var. Lütfen önce tüm derslere öğretmen atayın.";
                return RedirectToAction("DersListesi");
            }

            var dersler = _context.dersler
                .Include(d => d.Egitmen)
                .Where(d => d.EgitmenId != null)
                .ToList();

            var siniflar = _context.siniflar.ToList();

            // Eski programı temizle
            _context.DersAtama.RemoveRange(_context.DersAtama);
            _context.SaveChanges();

            var gunler = new List<DayOfWeek>
            {
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday
            };

            var olusturulamayanDersler = new List<string>();

            foreach (var ders in dersler)
            {
                bool yerlestirildi = false;
                var siraliGunler = gunler
                    .OrderBy(g => _context.DersAtama.Count(d => d.Gun == g))
                    .ToList();

                // 2 veya 3 saatlik dersler için önce aynı gün art arda 2 slot bul
                foreach (var gun in siraliGunler)
                {
                    var siraliSlotlar = Enumerable.Range(1, 7)
                    .OrderBy(s => _context.DersAtama.Count(d => d.SaatSlotu == s))
                    .ToList();

                    foreach (var slot in siraliSlotlar)
                    {
                        var siraliSiniflar = siniflar
                            .OrderBy(s => _context.DersAtama.Count(d => d.SinifId == s.Id))
                            .ToList();

                        foreach (var sinif in siraliSiniflar)
                        {
                            bool ilkSlotMusait = SlotMusaitMi(ders.EgitmenId!.Value, sinif.Id, gun, slot);
                            bool ikinciSlotMusait = SlotMusaitMi(ders.EgitmenId!.Value, sinif.Id, gun, slot + 1);

                            if (!ilkSlotMusait || !ikinciSlotMusait)
                                continue;

                            // 2 saatlik ders
                            if (ders.HaftalikSaat == 2)
                            {
                                _context.DersAtama.Add(new Models.DersAtama
                                {
                                    DersId = ders.Id,
                                    EgitmenId = ders.EgitmenId.Value,
                                    SinifId = sinif.Id,
                                    Gun = gun,
                                    SaatSlotu = slot
                                });

                                _context.DersAtama.Add(new Models.DersAtama
                                {
                                    DersId = ders.Id,
                                    EgitmenId = ders.EgitmenId.Value,
                                    SinifId = sinif.Id,
                                    Gun = gun,
                                    SaatSlotu = slot + 1
                                });

                                _context.SaveChanges();
                                yerlestirildi = true;
                                break;
                            }

                            // 3 saatlik ders
                            if (ders.HaftalikSaat == 3)
                            {
                                // Önce 2 saatlik blok eklenir
                                _context.DersAtama.Add(new Models.DersAtama
                                {
                                    DersId = ders.Id,
                                    EgitmenId = ders.EgitmenId.Value,
                                    SinifId = sinif.Id,
                                    Gun = gun,
                                    SaatSlotu = slot
                                });

                                _context.DersAtama.Add(new Models.DersAtama
                                {
                                    DersId = ders.Id,
                                    EgitmenId = ders.EgitmenId.Value,
                                    SinifId = sinif.Id,
                                    Gun = gun,
                                    SaatSlotu = slot + 1
                                });

                                _context.SaveChanges();

                                bool tekSaatEklendi = false;

                                foreach (var farkliGun in gunler.Where(g => g != gun))
                                {
                                    var siraliTekSlotlar = Enumerable.Range(1, 8)
                                    .OrderBy(s => _context.DersAtama.Count(d => d.SaatSlotu == s))
                                    .ToList();

                                    foreach (var tekSlot in siraliTekSlotlar)
                                    {
                                        var siraliTekSiniflar = siniflar
                                            .OrderBy(s => _context.DersAtama.Count(d => d.SinifId == s.Id))
                                            .ToList();

                                        foreach (var tekSinif in siraliTekSiniflar)
                                        {
                                            if (SlotMusaitMi(ders.EgitmenId.Value, tekSinif.Id, farkliGun, tekSlot))
                                            {
                                                _context.DersAtama.Add(new Models.DersAtama
                                                {
                                                    DersId = ders.Id,
                                                    EgitmenId = ders.EgitmenId.Value,
                                                    SinifId = tekSinif.Id,
                                                    Gun = farkliGun,
                                                    SaatSlotu = tekSlot
                                                });

                                                _context.SaveChanges();
                                                tekSaatEklendi = true;
                                                yerlestirildi = true;
                                                break;
                                            }
                                        }

                                        if (tekSaatEklendi)
                                            break;
                                    }

                                    if (tekSaatEklendi)
                                        break;
                                }

                                // 3. saat bulunamadıysa, eklenen 2 saati geri al
                                if (!tekSaatEklendi)
                                {
                                    var dersKayitlari = _context.DersAtama.Where(d => d.DersId == ders.Id).ToList();
                                    _context.DersAtama.RemoveRange(dersKayitlari);
                                    _context.SaveChanges();
                                }

                                if (yerlestirildi)
                                    break;
                            }
                        }

                        if (yerlestirildi)
                            break;
                    }

                    if (yerlestirildi)
                        break;
                }

                if (!yerlestirildi)
                {
                    olusturulamayanDersler.Add($"{ders.DersKodu} - {ders.DersAd}");
                }
            }

            if (olusturulamayanDersler.Any())
            {
                TempData["ProgramMesaji"] = "Bazı dersler yerleştirilemedi: " + string.Join(", ", olusturulamayanDersler);
            }
            else
            {
                TempData["ProgramMesaji"] = "Otomatik ders programı başarıyla oluşturuldu.";
            }

            return RedirectToAction("ProgramListesi");
        }

        private bool SlotMusaitMi(int egitmenId, int sinifId, DayOfWeek gun, int saatSlotu)
        {
            bool ogretmenDolu = _context.DersAtama.Any(d =>
                d.EgitmenId == egitmenId &&
                d.Gun == gun &&
                d.SaatSlotu == saatSlotu);

            bool sinifDolu = _context.DersAtama.Any(d =>
                d.SinifId == sinifId &&
                d.Gun == gun &&
                d.SaatSlotu == saatSlotu);

            return !ogretmenDolu && !sinifDolu;
        }

        public IActionResult ProgramListesi()
        {
            var program = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .OrderBy(d => d.Gun)
                .ThenBy(d => d.Sinif.BlokAdi)
                .ThenBy(d => d.Sinif.SinifAd)
                .ThenBy(d => d.SaatSlotu)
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

        public IActionResult ProgramDuzenle(int id)
        {
            var kayit = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
                .FirstOrDefault(d => d.Id == id);

            if (kayit == null)
                return NotFound();

            var siniflar = _context.siniflar.ToList();
            ViewBag.Siniflar = siniflar;
            ViewBag.Bloklar = siniflar
                .Select(s => s.BlokAdi)
                .Distinct()
                .ToList();

            ViewBag.Gunler = new List<DayOfWeek>
            {
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday
            };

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

            return View(kayit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProgramDuzenle(int id, int SinifId, DayOfWeek Gun, int SaatSlotu)
        {
            var kayit = _context.DersAtama.FirstOrDefault(d => d.Id == id);

            if (kayit == null)
                return NotFound();

            // Aynı öğretmen veya aynı sınıf aynı saatte dolu mu?
            bool cakismaVar = _context.DersAtama.Any(d =>
                d.Id != id &&
                d.Gun == Gun &&
                d.SaatSlotu == SaatSlotu &&
                (
                    d.EgitmenId == kayit.EgitmenId ||
                    d.SinifId == SinifId
                ));

            if (cakismaVar)
            {
                TempData["ProgramMesaji"] = "Seçilen gün/saat için çakışma var.";
                return RedirectToAction("ProgramListesi");
            }

            kayit.SinifId = SinifId;
            kayit.Gun = Gun;
            kayit.SaatSlotu = SaatSlotu;

            _context.SaveChanges();

            TempData["ProgramMesaji"] = "Program kaydı güncellendi.";

            return RedirectToAction("ProgramListesi");
        }

        public IActionResult OgrenciDersYonet(int id)
        {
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
        public IActionResult AdminDersEkle(int ogrenciId, int dersId)
        {
            var ogrenci = _context.Kullanici
                .Include(k => k.Rol)
                .FirstOrDefault(k => k.Id == ogrenciId);

            if (ogrenci == null)
                return NotFound();

            var rol = ogrenci.Rol.RolAdi.Trim().ToLower();

            if (rol != "öğrenci" && rol != "ögrenci" && rol != "ogrenci")
                return BadRequest();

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
        public IActionResult AdminDersBirak(int kayitId)
        {
            var kayit = _context.ogrenciDersKayit
                .FirstOrDefault(k => k.Id == kayitId);

            if (kayit == null)
                return NotFound();

            int ogrenciId = kayit.OgrenciId;

            _context.ogrenciDersKayit.Remove(kayit);
            _context.SaveChanges();

            TempData["DersMesaji"] = "Ders öğrenciden çıkarıldı.";
            return RedirectToAction("OgrenciDersYonet", new { id = ogrenciId });
        }

        public IActionResult HaftalikCizelge()
        {
            var program = _context.DersAtama
                .Include(d => d.Ders)
                .Include(d => d.Sinif)
                .Include(d => d.Egitmen)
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

        public IActionResult Raporlar()
        {
            var dersRaporlari = _context.dersler
                .Select(d => new
                {
                    d.DersKodu,
                    d.DersAd,
                    OgrenciSayisi = _context.ogrenciDersKayit.Count(k => k.DersId == d.Id)
                })
                .OrderByDescending(x => x.OgrenciSayisi)
                .ToList();

            ViewBag.DersRaporlari = dersRaporlari;
            ViewBag.ToplamDersKaydi = _context.ogrenciDersKayit.Count();
            ViewBag.EnCokSecilenDers = dersRaporlari.FirstOrDefault();
            ViewBag.HicSecilmeyenDersler = dersRaporlari.Where(x => x.OgrenciSayisi == 0).ToList();

            return View();
        }

    }
}