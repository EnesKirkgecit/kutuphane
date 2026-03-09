using Microsoft.EntityFrameworkCore;
using sifirdan.Models;

namespace sifirdan.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Kitap> Kitaplar { get; set; }  // <--- Burayı ekle
    }
}