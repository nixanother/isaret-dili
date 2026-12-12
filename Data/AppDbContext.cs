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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Kategori>().HasData(
                new Kategori { Id = 1, Ad = "Günlük Hayat" },
                new Kategori { Id = 2, Ad = "Renkler" },
                new Kategori { Id = 3, Ad = "Sayilar" },
                new Kategori { Id = 4, Ad = "Hayvanlar" },
                new Kategori { Id = 5, Ad = "Resmi" },
                new Kategori { Id = 6, Ad = "Duygular" },
                new Kategori { Id = 7, Ad = "Yiyecek ve İçecekler" },
                new Kategori { Id = 8, Ad = "Spor ve Aktiviteler" },
                new Kategori { Id = 9, Ad = "Ulaşım" },
                new Kategori { Id = 10, Ad = "Sağlık ve Vücut" },
                new Kategori { Id = 11, Ad = "Eğitim ve Meslekler" },
                new Kategori { Id = 12, Ad = "Hobiler ve Eğlence" },
                new Kategori { Id = 13, Ad = "Doğa ve Çevre" },
                new Kategori { Id = 14, Ad = "Teknoloji ve Bilim" },
                new Kategori { Id = 15, Ad = "Sosyal ve Kültürel" },
                new Kategori { Id = 16, Ad = "Tatil ve Seyahat" },
                new Kategori { Id = 17, Ad = "Alışveriş ve Moda" },
                new Kategori { Id = 18, Ad = "Müzik ve Sanat" },
                new Kategori { Id = 19, Ad = "Aile ve Arkadaşlar" },
                new Kategori { Id = 20, Ad = "Dini ve Manevi" },
                new Kategori { Id = 21, Ad = "Hava Durumu" },
                new Kategori { Id = 22, Ad = "Zaman ve Tarih" },
                new Kategori { Id = 23, Ad = "Ev ve Yaşam" },
                new Kategori { Id = 24, Ad = "İş ve Ekonomi" }
            );
            modelBuilder.Entity<Kelime>().HasData(
            new Kelime { Id = 1, Ad = "Merhaba", Video = "merhaba.mp4", KategoriId = 1 },
            new Kelime { Id = 2, Ad = "Teşekkürler", Video = "tesekkurler.mp4", KategoriId = 1 },
            new Kelime { Id = 3, Ad = "Kırmızı", Video = "kirmizi.mp4", KategoriId = 2 },
            new Kelime { Id = 4, Ad = "Mavi", Video = "mavi.mp4", KategoriId = 2 },
            new Kelime { Id = 5, Ad = "Bir", Video = "bir.mp4", KategoriId = 3 },
            new Kelime { Id = 6, Ad = "İki", Video = "iki.mp4", KategoriId = 3 },
            new Kelime { Id = 7, Ad = "Kedi", Video = "kedi.mp4", KategoriId = 4 },
            new Kelime { Id = 8, Ad = "Köpek", Video = "kopek.mp4", KategoriId = 4 },
            new Kelime { Id = 9, Ad = "Daire", Video = "daire.mp4", KategoriId = 5 },
            new Kelime { Id = 10, Ad = "Üzgün", Video = "uzgun.mp4", KategoriId = 6 },
            new Kelime { Id = 11, Ad = "Elma", Video = "elma.mp4", KategoriId = 7 },
            new Kelime { Id = 12, Ad = "Futbol", Video = "futbol.mp4", KategoriId = 8 },
            new Kelime { Id = 13, Ad = "Araba", Video = "araba.mp4", KategoriId = 9 },
            new Kelime { Id = 14, Ad = "Baş", Video = "bas.mp4", KategoriId = 10 },
            new Kelime { Id = 15, Ad = "Öğretmen", Video = "ogretmen.mp4", KategoriId = 11 },
            new Kelime { Id = 16, Ad = "Resim", Video = "resim.mp4", KategoriId = 12 },
            new Kelime { Id = 17, Ad = "Ağaç", Video = "agac.mp4", KategoriId = 13 },
            new Kelime { Id = 18, Ad = "Bilgisayar", Video = "bilgisayar.mp4", KategoriId = 14 },
            new Kelime { Id = 19, Ad = "Arkadaş", Video = "arkadas.mp4", KategoriId = 19 },
            new Kelime { Id = 20, Ad = "Cami", Video = "cami.mp4", KategoriId = 20 },
            new Kelime { Id = 21, Ad = "Güneşli", Video = "gunesli.mp4", KategoriId = 21 }

        );

        }
    }
}




