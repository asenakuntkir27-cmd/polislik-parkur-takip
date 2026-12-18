using System.ComponentModel.DataAnnotations;

namespace PolislikParkurTakip.Models
{
    public class Ceza
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kurum seçimi zorunludur.")]
        [Display(Name = "Kurum")]
        public string Kurum { get; set; } = "Polislik";

        [Required(ErrorMessage = "Ceza nedeni zorunludur.")]
        [StringLength(120, MinimumLength = 3, ErrorMessage = "Ceza nedeni 3 ile 120 karakter arasında olmalıdır.")]
        [RegularExpression(@"^[a-zA-Z0-9çğıöşüÇĞİÖŞÜ\s\-\./\(\),]{3,120}$", ErrorMessage = "Ceza nedeni geçersiz karakter içeriyor.")]
        [Display(Name = "Ceza Nedeni")]
        public string CezaNedeni { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ceza süresi zorunludur.")]
        [Range(0, 60, ErrorMessage = "Ceza süresi 0 ile 60 saniye arasında olmalıdır.")]
        [Display(Name = "Ceza Süresi (sn)")]
        public int CezaSuresi { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Açıklama en az 5 karakter olmalıdır.")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = string.Empty;

        [Display(Name = "Görsel")]
        public string? ResimYolu { get; set; }
    }
}
