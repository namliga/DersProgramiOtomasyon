using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ODPNEU.Migrations
{
    /// <inheritdoc />
    public partial class OgrenciDersKayitDersIdYapisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ogrenciDersKayit_dersProgrami_DersProgramiId",
                table: "ogrenciDersKayit");

            migrationBuilder.RenameColumn(
                name: "DersProgramiId",
                table: "ogrenciDersKayit",
                newName: "DersId");

            migrationBuilder.RenameIndex(
                name: "IX_ogrenciDersKayit_DersProgramiId",
                table: "ogrenciDersKayit",
                newName: "IX_ogrenciDersKayit_DersId");

            migrationBuilder.AddForeignKey(
                name: "FK_ogrenciDersKayit_dersler_DersId",
                table: "ogrenciDersKayit",
                column: "DersId",
                principalTable: "dersler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ogrenciDersKayit_dersler_DersId",
                table: "ogrenciDersKayit");

            migrationBuilder.RenameColumn(
                name: "DersId",
                table: "ogrenciDersKayit",
                newName: "DersProgramiId");

            migrationBuilder.RenameIndex(
                name: "IX_ogrenciDersKayit_DersId",
                table: "ogrenciDersKayit",
                newName: "IX_ogrenciDersKayit_DersProgramiId");

            migrationBuilder.AddForeignKey(
                name: "FK_ogrenciDersKayit_dersProgrami_DersProgramiId",
                table: "ogrenciDersKayit",
                column: "DersProgramiId",
                principalTable: "dersProgrami",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
