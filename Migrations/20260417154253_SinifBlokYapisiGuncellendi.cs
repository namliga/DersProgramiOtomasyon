using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ODPNEU.Migrations
{
    /// <inheritdoc />
    public partial class SinifBlokYapisiGuncellendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OdaNo",
                table: "siniflar",
                newName: "BlokAdi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BlokAdi",
                table: "siniflar",
                newName: "OdaNo");
        }
    }
}
