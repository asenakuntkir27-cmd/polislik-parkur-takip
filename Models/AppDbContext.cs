using Microsoft.EntityFrameworkCore;

namespace PolislikParkurTakip.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Ogrenci> Ogrenciler { get; set; }
        public DbSet<ParkurEtap> ParkurEtaplari { get; set; }
        public DbSet<Ceza> Cezalar { get; set; }
    }
}
