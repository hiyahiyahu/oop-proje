using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using proje123.data;

namespace proje123.Data
{
    // Design-time factory for EF tools (migrations)
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            // Use the same SQLite file as in appsettings.json
            optionsBuilder.UseSqlite("Data Source=KutuphaneDb.db");
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
