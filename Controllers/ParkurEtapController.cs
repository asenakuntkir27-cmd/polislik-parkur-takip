using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolislikParkurTakip.Helpers;
using PolislikParkurTakip.Models;

namespace PolislikParkurTakip.Controllers
{
    public class ParkurEtapController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ParkurEtapController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // LİSTELEME
        public async Task<IActionResult> Index(string? kurum = "Polislik")
        {
            var seciliKurum = string.IsNullOrEmpty(kurum) ? "Polislik" : kurum;
            var etaplar = await _context.ParkurEtaplari
                .Where(e => e.Kurum == seciliKurum)
                .OrderBy(e => e.SiraNo)
                .ToListAsync();

            ViewBag.SeciliKurum = seciliKurum;
            return View(etaplar);
        }

        // DETAY (Bootstrap Card)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var etap = await _context.ParkurEtaplari.FindAsync(id);
            return etap == null ? NotFound() : View(etap);
        }

        // EKLEME (GET)
        public IActionResult Create(string? kurum = "Polislik")
            => View(new ParkurEtap { Kurum = kurum ?? "Polislik" });

        // EKLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ParkurEtap parkurEtap, IFormFile? resimDosyasi)
        {
            if (!ModelState.IsValid) return View(parkurEtap);

            parkurEtap.ResimYolu = await ResimHelper.KaydetAsync(resimDosyasi, _env);
            _context.Add(parkurEtap);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { kurum = parkurEtap.Kurum });
        }

        // GÜNCELLEME (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var etap = await _context.ParkurEtaplari.FindAsync(id);
            return etap == null ? NotFound() : View(etap);
        }

        // GÜNCELLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ParkurEtap parkurEtap, IFormFile? resimDosyasi)
        {
            if (id != parkurEtap.Id) return NotFound();
            if (!ModelState.IsValid) return View(parkurEtap);

            var yeniResim = await ResimHelper.KaydetAsync(resimDosyasi, _env);
            if (yeniResim != null) parkurEtap.ResimYolu = yeniResim;

            _context.Update(parkurEtap);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { kurum = parkurEtap.Kurum });
        }

        // SİLME (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var etap = await _context.ParkurEtaplari.FindAsync(id);
            return etap == null ? NotFound() : View(etap);
        }

        // SİLME (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var etap = await _context.ParkurEtaplari.FindAsync(id);
            string? kurum = etap?.Kurum;
            if (etap != null)
            {
                _context.ParkurEtaplari.Remove(etap);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index), new { kurum });
        }
    }
}
