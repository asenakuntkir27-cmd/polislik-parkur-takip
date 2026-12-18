using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolislikParkurTakip.Helpers;
using PolislikParkurTakip.Models;

namespace PolislikParkurTakip.Controllers
{
    public class CezaController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CezaController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // LİSTELEME
        public async Task<IActionResult> Index(string? kurum = "Polislik")
        {
            var seciliKurum = string.IsNullOrEmpty(kurum) ? "Polislik" : kurum;
            var cezalar = await _context.Cezalar
                .Where(c => c.Kurum == seciliKurum)
                .OrderBy(c => c.Id)
                .ToListAsync();

            ViewBag.SeciliKurum = seciliKurum;
            return View(cezalar);
        }

        // DETAY (Bootstrap Card)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ceza = await _context.Cezalar.FindAsync(id);
            return ceza == null ? NotFound() : View(ceza);
        }

        // EKLEME (GET)
        public IActionResult Ekle(string? kurum = "Polislik")
            => View(new Ceza { Kurum = kurum ?? "Polislik", CezaSuresi = 2 });

        // EKLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(Ceza yeniCeza, IFormFile? resimDosyasi)
        {
            if (!ModelState.IsValid) return View(yeniCeza);

            yeniCeza.ResimYolu = await ResimHelper.KaydetAsync(resimDosyasi, _env);
            _context.Cezalar.Add(yeniCeza);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { kurum = yeniCeza.Kurum });
        }

        // GÜNCELLEME (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ceza = await _context.Cezalar.FindAsync(id);
            return ceza == null ? NotFound() : View(ceza);
        }

        // GÜNCELLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ceza ceza, IFormFile? resimDosyasi)
        {
            if (id != ceza.Id) return NotFound();
            if (!ModelState.IsValid) return View(ceza);

            var yeniResim = await ResimHelper.KaydetAsync(resimDosyasi, _env);
            if (yeniResim != null) ceza.ResimYolu = yeniResim;

            _context.Update(ceza);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { kurum = ceza.Kurum });
        }

        // SİLME
        public async Task<IActionResult> Sil(int id)
        {
            var silinecek = await _context.Cezalar.FindAsync(id);
            string? kurum = silinecek?.Kurum;
            if (silinecek != null)
            {
                _context.Cezalar.Remove(silinecek);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index), new { kurum });
        }
    }
}
