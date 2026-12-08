using Microsoft.EntityFrameworkCore;
using IsaretDili.Models;

namespace IsaretDili.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Kelime> Kelimeler { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Ilerleme> Ilerlemeler { get; set; }
    }
}