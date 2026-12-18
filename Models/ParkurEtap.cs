using System.ComponentModel.DataAnnotations;

namespace PolislikParkurTakip.Models
{
    public class ParkurEtap
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kurum seçimi zorunludur.")]
        [Display(Name = "Kurum")]
        public string Kurum { get; set; } = "Polislik";

        [Required(ErrorMessage = "Sıra no zorunludur.")]
        [Range(1, 50, ErrorMessage = "Sıra no 1 ile 50 arasında olmalıdır.")]
        [Display(Name = "Sıra No")]
        public int SiraNo { get; set; }

        [Required(ErrorMessage = "Etap adı zorunludur.")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "Etap adı 2 ile 80 karakter arasında olmalıdır.")]
        [RegularExpression(@"^[a-zA-Z0-9çğıöşüÇĞİÖŞÜ\s\-\.\(\)\+&/]{2,80}$", ErrorMessage = "Etap adı geçersiz karakter içeriyor.")]
        [Display(Name = "Etap Adı")]
        public string EtapAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Açıklama en az 5 karakter olmalıdır.")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Ceza / Kural Bilgisi")]
        public string CezaBilgisi { get; set; } = string.Empty;

        [Required(ErrorMessage = "İdeal süre zorunludur.")]
        [RegularExpression(@"^\d+([.,]\d{1,2})?$", ErrorMessage = "İdeal süre sayısal olmalıdır (Örn: 4,5 veya 45.00).")]
        [Display(Name = "İdeal Süre (sn)")]
        public string IdealSure { get; set; } = string.Empty;

        [Display(Name = "Resim")]
        public string? ResimYolu { get; set; }
    }
}
