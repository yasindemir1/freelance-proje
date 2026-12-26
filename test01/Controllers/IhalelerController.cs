using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using test01.Models;

namespace test01.Controllers
{
    public class IhalelerController : Controller
    {
        private readonly IhaleDbContext _Db;

        public IhalelerController(IhaleDbContext Db)
        {
            _Db = Db;
        }
        
        public IActionResult Index()
        {

            var liste = _Db.Ihaleler
                .Where(x=> x.SİLİNDİMİ == false)
                .ToList();



            return View(liste);
        }

        public IActionResult ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ekle(Ihale ihale)
        {
            _Db.Ihaleler.Add(ihale);
            _Db.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult guncelle(int id)
        {
            var ihale = _Db.Ihaleler.Find(id);
            if (ihale == null) return NotFound();

            return View(ihale);
        }

        [HttpPost]
        public IActionResult guncelle(Ihale ihale)
        {
            var kayit = _Db.Ihaleler.Find(ihale.ID);
            if (kayit == null) return NotFound();

            kayit.BASLİK = ihale.BASLİK;
            kayit.ACİKLAMA = ihale.ACİKLAMA;
            kayit.BUTCE = ihale.BUTCE;
            kayit.SONTEKLİFTARİHİ = ihale.SONTEKLİFTARİHİ;
            kayit.DURUM = ihale.DURUM;
            kayit.GUNCELLEMETARİHİ = DateTime.Now;

            _Db.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult sil(int id)
        {
            var kayit = _Db.Ihaleler.Find(id);
            if (kayit != null)
            {
                kayit.SİLİNDİMİ = true;
                kayit.GUNCELLEMETARİHİ = DateTime.Now;
                _Db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        public IActionResult teklifver( int id)
        { 
          var liste = _Db.Ihaleler
          .Where(x => x.SİLİNDİMİ == false)
          .ToList();

            return View(liste);
        }

        public IActionResult teklifekle()
        {

            ViewBag.Ihaleler = new SelectList(
             _Db.Ihaleler.ToList(),
               "ID",
               "BASLİK"
                 );
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ihaleteklifekle(int ihaleId, decimal teklifTutari)
        {
            var kullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");
            if (string.IsNullOrEmpty(kullaniciAdi))
                return RedirectToAction("giris", "kullaniciGiris");

            if (ihaleId <= 0 || teklifTutari <= 0)
            {
                TempData["mesaj"] = "Geçerli bir ihale ve tutar girin.";
                return RedirectToAction("teklifekle");
            }

            var teklif = new Teklif
            {
                IhaleId = ihaleId,
                KullaniciAd = kullaniciAdi,
                TeklifTutari = teklifTutari,
                Durum = "Bekliyor",
                Tarih = DateTime.Now
            };

            _Db.Teklifler.Add(teklif);
            _Db.SaveChanges();

            TempData["mesaj"] = "Teklif kaydedildi ve admin onayına gönderildi.";
            return RedirectToAction("tekliflerim");
        }

        public IActionResult tekliflerim()
        {
            var kullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");
            if (string.IsNullOrEmpty(kullaniciAdi))
                return RedirectToAction("giris", "kullaniciGiris");

            var liste = _Db.Teklifler
                .Where(t => t.KullaniciAd == kullaniciAdi)
                .OrderByDescending(t => t.Tarih)
                .ToList();

            return View(liste);
        }

        public IActionResult teklifyonetimi()
        {
            var liste = _Db.Teklifler
                .OrderByDescending(t => t.Tarih)
                .ToList();

            return View(liste);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TeklifDurumGuncelle(int id, string durum)
        {
            var teklif = _Db.Teklifler.FirstOrDefault(t => t.Id == id);
            if (teklif == null)
                return NotFound();

            teklif.Durum = durum;

            if (durum == "Onaylandı")
            {
                var ihale = _Db.Ihaleler.FirstOrDefault(i => i.ID == teklif.IhaleId);
                if (ihale != null)
                {
                    ihale.BUTCE = teklif.TeklifTutari;
                    ihale.GUNCELLEMETARİHİ = DateTime.Now;
                }

                var digerBekleyenler = _Db.Teklifler
                    .Where(t => t.IhaleId == teklif.IhaleId && t.Id != teklif.Id && t.Durum == "Bekliyor")
                    .ToList();

                foreach (var d in digerBekleyenler)
                    d.Durum = "Reddedildi";
            }

            _Db.SaveChanges();
            return RedirectToAction("teklifyonetimi");
        }
        [HttpPost]
        public IActionResult TeklifOnayla(int id)
        {
            var teklif = _Db.Teklifler.FirstOrDefault(t => t.Id == id);
            if (teklif == null) return NotFound();

            var ihale = _Db.Ihaleler.FirstOrDefault(i => i.ID == teklif.IhaleId);
            if (ihale == null) return NotFound();

            // Teklifi onayla ve ihalenin yeni bütçesini bu tutar yap
            teklif.Durum = "Onaylandı";
            ihale.BUTCE = teklif.TeklifTutari; // Kendi modelindeki bütçe ve tutar alan adlarıyla değiştir

            // (Opsiyonel) Aynı ihaleye gelen diğer bekleyen teklifleri reddet
            var digerTeklifler = _Db.Teklifler
                .Where(t => t.IhaleId == ihale.ID && t.Id != teklif.Id && t.Durum == "Beklemede")
                .ToList();

            foreach (var t in digerTeklifler)
            {
                t.Durum = "Reddedildi";
            }

            _Db.SaveChanges();
            return RedirectToAction("TeklifYonetimi"); // Kendi liste action adın
        }

    }

}