using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ODPNEU.Models
{
    public class Kullanici
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        public string Isim { get; set; } = null!;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        public string Soyisim { get; set; } = null!;

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Şifre alanı zorunludur.")]
        public string Sifre { get; set; } = null!;

        [Required(ErrorMessage = "Lütfen rol seçiniz.")]
        public int? RolId { get; set; }

        [ValidateNever]
        public Rol Rol { get; set; } = null!;

        public int? DanismanOgretmenId { get; set; }

        [ForeignKey("DanismanOgretmenId")]
        public Kullanici? DanismanOgretmen { get; set; }

        public int? SinifId { get; set; }

        public Siniflar? Sinif { get; set; }
    }
}