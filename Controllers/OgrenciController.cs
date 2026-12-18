using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolislikParkurTakip.Helpers;
using PolislikParkurTakip.Models;

namespace PolislikParkurTakip.Controllers
{
    public class OgrenciController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public OgrenciController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // LİSTELEME
        public async Task<IActionResult> Index(string? kurum)
        {
            var ogrenciler = await _context.Ogrenciler.ToListAsync();
            if (!string.IsNullOrEmpty(kurum))
                ogrenciler = ogrenciler.Where(o => o.Kurum.Contains(kurum)).ToList();

            ViewBag.SeciliKurum = kurum;
            return View(ogrenciler);
        }

        // DETAY (Bootstrap Card)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ogrenci = await _context.Ogrenciler.FindAsync(id);
            return ogrenci == null ? NotFound() : View(ogrenci);
        }

        // EKLEME (GET)
        public IActionResult Create() => View();

        // EKLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ogrenci ogrenci, IFormFile? resimDosyasi)
        {
            if (ogrenci.Cinsiyet == "Kadın" && ogrenci.Kurum.Contains("Uzman Erbaş"))
                ModelState.AddModelError("Cinsiyet", "Uzman Erbaş alımlarında kadın aday başvurusu bulunmamaktadır.");

            if (!ModelState.IsValid) return View(ogrenci);

            ogrenci.ResimYolu = await ResimHelper.KaydetAsync(resimDosyasi, _env);
            _context.Add(ogrenci);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GÜNCELLEME (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ogrenci = await _context.Ogrenciler.FindAsync(id);
            return ogrenci == null ? NotFound() : View(ogrenci);
        }

        // GÜNCELLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ogrenci ogrenci, IFormFile? resimDosyasi)
        {
            if (id != ogrenci.Id) return NotFound();

            if (ogrenci.Cinsiyet == "Kadın" && ogrenci.Kurum.Contains("Uzman Erbaş"))
                ModelState.AddModelError("Cinsiyet", "Uzman Erbaş alımlarında kadın aday başvurusu bulunmamaktadır.");

            if (!ModelState.IsValid) return View(ogrenci);

            var yeniResim = await ResimHelper.KaydetAsync(resimDosyasi, _env);
            if (yeniResim != null) ogrenci.ResimYolu = yeniResim;

            _context.Update(ogrenci);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // SİLME (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ogrenci = await _context.Ogrenciler.FindAsync(id);
            return ogrenci == null ? NotFound() : View(ogrenci);
        }

        // SİLME (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ogrenci = await _context.Ogrenciler.FindAsync(id);
            if (ogrenci != null)
            {
                _context.Ogrenciler.Remove(ogrenci);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
