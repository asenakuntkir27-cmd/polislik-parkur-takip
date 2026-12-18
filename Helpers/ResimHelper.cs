namespace PolislikParkurTakip.Helpers
{
    public static class ResimHelper
    {
        // Yüklenen resmi wwwroot/images klasörüne kaydeder ve yolunu döner
        public static async Task<string?> KaydetAsync(IFormFile? resimDosyasi, IWebHostEnvironment env)
        {
            if (resimDosyasi == null || resimDosyasi.Length == 0) return null;

            string klasor = Path.Combine(env.WebRootPath, "images");
            Directory.CreateDirectory(klasor);

            string dosyaAdi = $"{Guid.NewGuid()}_{Path.GetFileName(resimDosyasi.FileName)}";
            string tamYol = Path.Combine(klasor, dosyaAdi);

            using var stream = new FileStream(tamYol, FileMode.Create);
            await resimDosyasi.CopyToAsync(stream);

            return $"/images/{dosyaAdi}";
        }
    }
}
