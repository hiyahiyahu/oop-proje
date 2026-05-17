using Microsoft.EntityFrameworkCore;
using proje123.Models;

namespace proje123.data // veya küçük harfle data yazıyorsa o kalsın
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Veritabanı Tablolarımız
        public DbSet<Kitap> Kitaplar { get; set; }
        public DbSet<Uye> Uyeler { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<OduncIslemi> OduncIslemleri { get; set; }
    }
}