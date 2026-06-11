using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ODPNEU.Models
{
    public class OgrenciDersKayit
    {
        [Key]
        public int Id { get; set; }

        public int OgrenciId { get; set; }

        [ForeignKey("OgrenciId")]
        public virtual Kullanici Kullanici { get; set; } = null!;

        public int DersId { get; set; }

        [ForeignKey("DersId")]
        public virtual Dersler Ders { get; set; } = null!;
    }
}