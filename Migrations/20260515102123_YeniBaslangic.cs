using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proje123.Migrations
{
    /// <inheritdoc />
    public partial class YeniBaslangic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kitaplar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KitapAdi = table.Column<string>(type: "TEXT", nullable: true),
                    Yazar = table.Column<string>(type: "TEXT", nullable: true),
                    SayfaSayisi = table.Column<int>(type: "INTEGER", nullable: true),
                    YayinYili = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kitaplar", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kitaplar");
        }
    }
}
