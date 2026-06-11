using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ODPNEU.Migrations
{
    /// <inheritdoc />
    public partial class EskiTablolarTemizlendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "dersProgrami");

            migrationBuilder.DropTable(
                name: "ogrenci");

            migrationBuilder.DropTable(
                name: "dersSaati");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    AdminId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminName = table.Column<string>(type: "varchar(10)", nullable: false),
                    AdminPass = table.Column<string>(type: "varchar(20)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.AdminId);
                });

            migrationBuilder.CreateTable(
                name: "dersSaati",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslangic = table.Column<TimeSpan>(type: "time", nullable: false),
                    Bitis = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dersSaati", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ogrenci",
                columns: table => new
                {
                    OgrId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanismanOgretmenId = table.Column<int>(type: "int", nullable: true),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    SinifId = table.Column<int>(type: "int", nullable: false),
                    OgrAdi = table.Column<string>(type: "varchar(20)", nullable: false),
                    OgrNo = table.Column<int>(type: "int", nullable: false),
                    Soyad = table.Column<string>(type: "varchar(20)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ogrenci", x => x.OgrId);
                    table.ForeignKey(
                        name: "FK_ogrenci_Kullanici_DanismanOgretmenId",
                        column: x => x.DanismanOgretmenId,
                        principalTable: "Kullanici",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ogrenci_Kullanici_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ogrenci_siniflar_SinifId",
                        column: x => x.SinifId,
                        principalTable: "siniflar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dersProgrami",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanismanOgretmenId = table.Column<int>(type: "int", nullable: false),
                    DerslerId = table.Column<int>(type: "int", nullable: false),
                    SaatId = table.Column<int>(type: "int", nullable: false),
                    SinifId = table.Column<int>(type: "int", nullable: false),
                    Gun = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dersProgrami", x => x.Id);
                    table.ForeignKey(
                        name: "FK_dersProgrami_Kullanici_DanismanOgretmenId",
                        column: x => x.DanismanOgretmenId,
                        principalTable: "Kullanici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_dersProgrami_dersSaati_SaatId",
                        column: x => x.SaatId,
                        principalTable: "dersSaati",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_dersProgrami_dersler_DerslerId",
                        column: x => x.DerslerId,
                        principalTable: "dersler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_dersProgrami_siniflar_SinifId",
                        column: x => x.SinifId,
                        principalTable: "siniflar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_dersProgrami_DanismanOgretmenId",
                table: "dersProgrami",
                column: "DanismanOgretmenId");

            migrationBuilder.CreateIndex(
                name: "IX_dersProgrami_DerslerId",
                table: "dersProgrami",
                column: "DerslerId");

            migrationBuilder.CreateIndex(
                name: "IX_dersProgrami_SaatId",
                table: "dersProgrami",
                column: "SaatId");

            migrationBuilder.CreateIndex(
                name: "IX_dersProgrami_SinifId",
                table: "dersProgrami",
                column: "SinifId");

            migrationBuilder.CreateIndex(
                name: "IX_ogrenci_DanismanOgretmenId",
                table: "ogrenci",
                column: "DanismanOgretmenId");

            migrationBuilder.CreateIndex(
                name: "IX_ogrenci_KullaniciId",
                table: "ogrenci",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_ogrenci_SinifId",
                table: "ogrenci",
                column: "SinifId");
        }
    }
}
