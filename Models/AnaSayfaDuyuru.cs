using System.ComponentModel.DataAnnotations;

namespace ODPNEU.Models
{
    public class AnaSayfaDuyuru
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Duyuru metni zorunludur.")]
        public string Metin { get; set; } = string.Empty;

        public string RenkTipi { get; set; } = "primary";

        public int Sira { get; set; }
    }
}