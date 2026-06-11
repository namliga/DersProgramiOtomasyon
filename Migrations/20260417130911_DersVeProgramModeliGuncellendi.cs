using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ODPNEU.Migrations
{
    /// <inheritdoc />
    public partial class DersVeProgramModeliGuncellendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DersKodu",
                table: "dersler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "EgitmenId",
                table: "dersler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HaftalikSaat",
                table: "dersler",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SaatSlotu",
                table: "DersAtama",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_dersler_EgitmenId",
                table: "dersler",
                column: "EgitmenId");

            migrationBuilder.AddForeignKey(
                name: "FK_dersler_Kullanici_EgitmenId",
                table: "dersler",
                column: "EgitmenId",
                principalTable: "Kullanici",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_dersler_Kullanici_EgitmenId",
                table: "dersler");

            migrationBuilder.DropIndex(
                name: "IX_dersler_EgitmenId",
                table: "dersler");

            migrationBuilder.DropColumn(
                name: "DersKodu",
                table: "dersler");

            migrationBuilder.DropColumn(
                name: "EgitmenId",
                table: "dersler");

            migrationBuilder.DropColumn(
                name: "HaftalikSaat",
                table: "dersler");

            migrationBuilder.DropColumn(
                name: "SaatSlotu",
                table: "DersAtama");
        }
    }
}
