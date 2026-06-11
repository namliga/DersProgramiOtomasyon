using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ODPNEU.Migrations
{
    /// <inheritdoc />
    public partial class mig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "dersler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersAd = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dersler", x => x.Id);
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
                name: "Rol",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RolAdi = table.Column<string>(type: "varchar(8)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rol", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "siniflar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SinifAd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OdaNo = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_siniflar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanici",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Isim = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Soyisim = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    DanismanOgretmenId = table.Column<int>(type: "int", nullable: true),
                    SinifId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanici", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kullanici_Kullanici_DanismanOgretmenId",
                        column: x => x.DanismanOgretmenId,
                        principalTable: "Kullanici",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Kullanici_Rol_RolId",
                        column: x => x.RolId,
                        principalTable: "Rol",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Kullanici_siniflar_SinifId",
                        column: x => x.SinifId,
                        principalTable: "siniflar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DersAtama",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    SinifId = table.Column<int>(type: "int", nullable: false),
                    EgitmenId = table.Column<int>(type: "int", nullable: false),
                    Gun = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DersAtama", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DersAtama_Kullanici_EgitmenId",
                        column: x => x.EgitmenId,
                        principalTable: "Kullanici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DersAtama_dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "dersler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DersAtama_siniflar_SinifId",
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
                    DerslerId = table.Column<int>(type: "int", nullable: false),
                    SinifId = table.Column<int>(type: "int", nullable: false),
                    SaatId = table.Column<int>(type: "int", nullable: false),
                    DanismanOgretmenId = table.Column<int>(type: "int", nullable: false),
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

            migrationBuilder.CreateTable(
                name: "ogrenci",
                columns: table => new
                {
                    OgrId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrAdi = table.Column<string>(type: "varchar(20)", nullable: false),
                    Soyad = table.Column<string>(type: "varchar(20)", nullable: false),
                    OgrNo = table.Column<int>(type: "int", nullable: false),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    SinifId = table.Column<int>(type: "int", nullable: false),
                    DanismanOgretmenId = table.Column<int>(type: "int", nullable: true)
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
                name: "ogrenciDersKayit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    DersProgramiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ogrenciDersKayit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ogrenciDersKayit_Kullanici_OgrenciId",
                        column: x => x.OgrenciId,
                        principalTable: "Kullanici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ogrenciDersKayit_dersProgrami_DersProgramiId",
                        column: x => x.DersProgramiId,
                        principalTable: "dersProgrami",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DersAtama_DersId",
                table: "DersAtama",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_DersAtama_EgitmenId",
                table: "DersAtama",
                column: "EgitmenId");

            migrationBuilder.CreateIndex(
                name: "IX_DersAtama_SinifId",
                table: "DersAtama",
                column: "SinifId");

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
                name: "IX_Kullanici_DanismanOgretmenId",
                table: "Kullanici",
                column: "DanismanOgretmenId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanici_RolId",
                table: "Kullanici",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanici_SinifId",
                table: "Kullanici",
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

            migrationBuilder.CreateIndex(
                name: "IX_ogrenciDersKayit_DersProgramiId",
                table: "ogrenciDersKayit",
                column: "DersProgramiId");

            migrationBuilder.CreateIndex(
                name: "IX_ogrenciDersKayit_OgrenciId",
                table: "ogrenciDersKayit",
                column: "OgrenciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "DersAtama");

            migrationBuilder.DropTable(
                name: "ogrenci");

            migrationBuilder.DropTable(
                name: "ogrenciDersKayit");

            migrationBuilder.DropTable(
                name: "dersProgrami");

            migrationBuilder.DropTable(
                name: "Kullanici");

            migrationBuilder.DropTable(
                name: "dersSaati");

            migrationBuilder.DropTable(
                name: "dersler");

            migrationBuilder.DropTable(
                name: "Rol");

            migrationBuilder.DropTable(
                name: "siniflar");
        }
    }
}
