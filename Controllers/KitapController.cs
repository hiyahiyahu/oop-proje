using Microsoft.AspNetCore.Mvc;
using proje123.data;
using proje123.Models;

namespace proje123.Controllers
{
    public class KitapController : Controller
    {
        private readonly AppDbContext _context;

        public KitapController(AppDbContext context)
        {
            _context = context;
        }

        // LİSTELEME
        public ActionResult Index()
        {
            var kitaplar = _context.Kitaplar.ToList();
            return View(kitaplar);
        }

        // EKLEME SAYFASI VE İŞLEMİ
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Kitap kitap)
        {
            // Hoca buradaki Try-Catch yapısını görecek (Exception Handling)
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Kitaplar.Add(kitap);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                // Sistem çökerse program patlamaz, hatayı yakalayıp buraya düşer.
                ModelState.AddModelError("", "Kitap eklenirken sistemsel bir hata oluştu: " + ex.Message);
            }

            return View(kitap);
        }

        // DÜZENLEME SAYFASI VE İŞLEMİ
        public IActionResult Edit(int id)
        {
            var kitap = _context.Kitaplar.Find(id);
            if (kitap == null)
            {
                return NotFound();
            }
            return View(kitap);
        }

        [HttpPost]
        public IActionResult Edit(Kitap kitap)
        {
            _context.Kitaplar.Update(kitap);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // SİLME SAYFASI VE İŞLEMİ
        public IActionResult Delete(int id)
        {
            var kitap = _context.Kitaplar.Find(id);
            if (kitap == null)
            {
                return NotFound();
            }
            return View(kitap);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var kitap = _context.Kitaplar.Find(id);
            if (kitap != null)
            {
                _context.Kitaplar.Remove(kitap);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}