using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ODPNEU.Migrations
{
    /// <inheritdoc />
    public partial class AnaSayfaIcerikModelleriEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnaSayfaDuyurulari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Metin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RenkTipi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sira = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnaSayfaDuyurulari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnaSayfaIcerikleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KisaAciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SistemHakkinda = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnaSayfaIcerikleri", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnaSayfaDuyurulari");

            migrationBuilder.DropTable(
                name: "AnaSayfaIcerikleri");
        }
    }
}
