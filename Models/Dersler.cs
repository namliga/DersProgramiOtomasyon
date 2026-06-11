using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ODPNEU.Models
{
    public class Dersler
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ders kodu alanı zorunludur.")]
        public string DersKodu { get; set; } = null!;

        [Required(ErrorMessage = "Ders adı alanı zorunludur.")]
        public string DersAd { get; set; } = null!;

        [Required(ErrorMessage = "Lütfen haftalık ders saatini seçiniz.")]
        public int? HaftalikSaat { get; set; }

        public int? EgitmenId { get; set; }

        [ValidateNever]
        public Kullanici? Egitmen { get; set; }
    }
}