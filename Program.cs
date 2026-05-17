using System;
using Microsoft.EntityFrameworkCore;
using proje123.data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// SQLite veritabanı bağlantı ayarlarının eklendiği bölüm
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
// Uygulama başlarken veritabanı ve tablo/sütun kontrolü (geliştirme için güvenli)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var conn = db.Database.GetDbConnection();
    try
    {
        conn.Open();

        // Tablo var mı kontrol et
        using (var checkTableCmd = conn.CreateCommand())
        {
            checkTableCmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='Kitaplar';";
            var exists = checkTableCmd.ExecuteScalar() != null;
            if (!exists)
            {
                // Tablo yoksa modelden oluştur
                db.Database.EnsureCreated();
            }
        }

        // Sütun kontrolü
        using (var colCmd = conn.CreateCommand())
        {
            colCmd.CommandText = "PRAGMA table_info('Kitaplar');";
            using var reader = colCmd.ExecuteReader();
            bool hasKitapAdi = false;
            while (reader.Read())
            {
                var name = reader.GetString(1);
                if (string.Equals(name, "KitapAdi", StringComparison.OrdinalIgnoreCase))
                {
                    hasKitapAdi = true;
                    break;
                }
            }

            if (!hasKitapAdi)
            {
                using var addCmd = conn.CreateCommand();
                addCmd.CommandText = "ALTER TABLE Kitaplar ADD COLUMN KitapAdi TEXT;";
                try
                {
                    addCmd.ExecuteNonQuery();
                }
                catch
                {
                    // Eğer sütun eklenemezse, hata günlüklenip uygulama devam etsin.
                }
            }
        }
    }
    finally
    {
        conn.Close();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Kitap}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();