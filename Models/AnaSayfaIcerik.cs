using System.ComponentModel.DataAnnotations;

namespace ODPNEU.Models
{
    public class AnaSayfaIcerik
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık alanı zorunludur.")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kısa açıklama alanı zorunludur.")]
        public string KisaAciklama { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sistem hakkında alanı zorunludur.")]
        public string SistemHakkinda { get; set; } = string.Empty;
    }
}