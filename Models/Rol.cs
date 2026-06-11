using System.ComponentModel.DataAnnotations;

namespace ODPNEU.Models
{
    public class Rol
    {
        [Key]
        public int Id { get; set; }
        public string RolAdi { get; set; } = null!;
    }
}
