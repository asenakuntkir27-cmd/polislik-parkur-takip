using System.ComponentModel.DataAnnotations;

namespace PolislikParkurTakip.Models
{
    public class Istek
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "Ad Soyad 2 ile 60 karakter arasında olmalıdır.")]
        [RegularExpression(@"^[a-zA-ZçğıöşüÇĞİÖŞÜ\s]{2,60}$", ErrorMessage = "Ad Soyad yalnızca harf ve boşluk içermelidir.")]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-Posta adresi zorunludur.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Geçerli bir e-posta adresi giriniz (Örn: ad@ornek.com).")]
        [Display(Name = "E-Posta / İletişim")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        [Display(Name = "İstek veya Öneri Türü")]
        public string Kategori { get; set; } = "Genel Öneri";

        [Required(ErrorMessage = "Mesaj alanı zorunludur.")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Mesaj en az 5, en fazla 1000 karakter olmalıdır.")]
        [Display(Name = "Mesajınız")]
        public string Mesaj { get; set; } = string.Empty;
    }
}
