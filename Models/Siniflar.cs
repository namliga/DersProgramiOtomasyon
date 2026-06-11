using System.ComponentModel.DataAnnotations;

namespace ODPNEU.Models
{
    public class Siniflar
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Blok/Fakülte adı zorunludur.")]
        public string BlokAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sınıf kodu zorunludur.")]
        public string SinifAd { get; set; } = string.Empty;
    }
}