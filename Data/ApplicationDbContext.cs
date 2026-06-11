using Microsoft.EntityFrameworkCore;
using ODPNEU.Models;

namespace ODPNEU.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Dersler> dersler { get; set; }
        public DbSet<Kullanici> Kullanici { get; set; }
        public DbSet<Siniflar> siniflar { get; set; }
        public DbSet<Rol> Rol { get; set; }
        public DbSet<DersAtama> DersAtama { get; set; }
        public DbSet<OgrenciDersKayit> ogrenciDersKayit { get; set; }
        public DbSet<AnaSayfaIcerik> AnaSayfaIcerikleri { get; set; }
        public DbSet<AnaSayfaDuyuru> AnaSayfaDuyurulari { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var kullanici = modelBuilder.Entity<Kullanici>();
            var rol = modelBuilder.Entity<Rol>();


            rol.Property(b => b.RolAdi).HasColumnType("varchar(8)");
        }
    }

}
