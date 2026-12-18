using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolislikParkurTakip.Models
{
    public class Ogrenci
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Ad Soyad 2 ile 60 karakter arasında olmalıdır.")]
        [RegularExpression(@"^[a-zA-ZçğıöşüÇĞİÖŞÜ\s]{2,60}$", ErrorMessage = "Ad Soyad yalnızca harf ve boşluk içermelidir.")]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kurum seçimi zorunludur.")]
        [Display(Name = "Kurum / Branş")]
        public string Kurum { get; set; } = "Polislik (POMEM)";

        [Required(ErrorMessage = "Cinsiyet seçimi zorunludur.")]
        [Display(Name = "Cinsiyet")]
        public string Cinsiyet { get; set; } = "Erkek";

        [Required(ErrorMessage = "Ham süre zorunludur.")]
        [Range(1, 600, ErrorMessage = "Ham süre 1 ile 600 saniye arasında olmalıdır.")]
        [Display(Name = "Ham Süre (sn)")]
        public double GuncelSure { get; set; }

        [Range(0, 120, ErrorMessage = "Ceza süresi 0 ile 120 saniye arasında olmalıdır.")]
        [Display(Name = "Ceza Süresi (sn)")]
        public double CezaSuresi { get; set; }

        [Required(ErrorMessage = "Hedef süre zorunludur.")]
        [Range(1, 600, ErrorMessage = "Hedef süre 1 ile 600 saniye arasında olmalıdır.")]
        [Display(Name = "Hedef Süre (sn)")]
        public double HedefSure { get; set; }

        [Display(Name = "Fotoğraf")]
        public string? ResimYolu { get; set; }

        [Display(Name = "Kayıt Tarihi")]
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Ham Süre + Ceza Süresi
        [NotMapped]
        public double NetSure => Math.Round(GuncelSure + CezaSuresi, 2);

        // Kurum ve cinsiyete göre geçme barajı
        [NotMapped]
        public double BarajSuresi
        {
            get
            {
                bool kadin = Cinsiyet == "Kadın";
                if (Kurum.Contains("TSK")) return kadin ? 104.00 : 84.00;
                if (Kurum.Contains("Uzman Erbaş")) return 65.99;
                if (Kurum.Contains("Jandarma")) return kadin ? 61.99 : 56.99;
                if (Kurum.Contains("PMYO")) return kadin ? 51.99 : 48.99;
                if (Kurum.Contains("İGF")) return kadin ? 51.99 : 49.99;
                return kadin ? 50.99 : 48.99; // POMEM / PAEM
            }
        }

        // Geçti / Kaldı durumu
        [NotMapped]
        public string Durum
        {
            get
            {
                if (Cinsiyet == "Kadın" && Kurum.Contains("Uzman Erbaş"))
                    return "Kadın Alımı Yok";

                return NetSure <= BarajSuresi ? "Geçti" : "Kaldı";
            }
        }
    }
}
