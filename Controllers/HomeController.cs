using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PolislikParkurTakip.Models;
using System.Diagnostics;

namespace PolislikParkurTakip.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index() => View();

        public async Task<IActionResult> Leaderboard(string? cinsiyet, string? kurum)
        {
            var ogrenciler = await _context.Ogrenciler.ToListAsync();

            if (!string.IsNullOrEmpty(kurum))
                ogrenciler = ogrenciler.Where(o => o.Kurum.Contains(kurum)).ToList();

            if (!string.IsNullOrEmpty(cinsiyet) && cinsiyet != "Tümü")
                ogrenciler = ogrenciler.Where(o => o.Cinsiyet == cinsiyet).ToList();

            var siraliListe = ogrenciler.OrderBy(o => o.NetSure).ThenBy(o => o.AdSoyad).ToList();

            ViewBag.SeciliKurum = kurum;
            ViewBag.SeciliCinsiyet = cinsiyet ?? "Tümü";
            return View(siraliListe);
        }

        [HttpGet]
        public IActionResult Iletisim() => View(new Istek());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Iletisim(Istek model)
        {
            if (!ModelState.IsValid) return View(model);

            TempData["BasariMesaji"] = "Mesajınız başarıyla alınmıştır. Teşekkür ederiz!";
            return RedirectToAction(nameof(Iletisim));
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
            => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
