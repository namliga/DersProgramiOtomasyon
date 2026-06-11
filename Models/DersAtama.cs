using System.ComponentModel.DataAnnotations;

namespace ODPNEU.Models
{
    public class DersAtama
    {
        [Key]
        public int Id { get; set; }

        public int DersId { get; set; }
        public Dersler Ders { get; set; } = null!;

        public int SinifId { get; set; }
        public Siniflar Sinif { get; set; } = null!;

        public int EgitmenId { get; set; }
        public Kullanici Egitmen { get; set; } = null!;

        public DayOfWeek Gun { get; set; }

        // 1 saatlik slot mantığı
        // Örn: 1=08:30-09:30, 2=09:30-10:30 ...
        public int SaatSlotu { get; set; }
    }
}