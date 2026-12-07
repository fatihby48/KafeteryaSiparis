using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace KafeteryaSiparis.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class IlkSema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Eposta = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    SifreHash = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Rol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Olusturulma = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MenuUrunleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true),
                    Kategori = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Fiyat = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    Kalori = table.Column<int>(type: "integer", nullable: false),
                    Vejetaryen = table.Column<bool>(type: "boolean", nullable: false),
                    Alerjenler = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Satista = table.Column<bool>(type: "boolean", nullable: false),
                    AramaMetni = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuUrunleri", x => x.Id);
                    table.CheckConstraint("CK_MenuUrunleri_Fiyat", "\"Fiyat\" > 0");
                });

            migrationBuilder.CreateTable(
                name: "TeslimSaatleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Baslangic = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    Bitis = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    Kapasite = table.Column<int>(type: "integer", nullable: false),
                    Aktif = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeslimSaatleri", x => x.Id);
                    table.CheckConstraint("CK_TeslimSaatleri_Aralik", "\"Bitis\" > \"Baslangic\"");
                    table.CheckConstraint("CK_TeslimSaatleri_Kapasite", "\"Kapasite\" > 0");
                });

            migrationBuilder.CreateTable(
                name: "Ogrenciler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KullaniciId = table.Column<int>(type: "integer", nullable: false),
                    OgrenciNo = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    Ad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Bolum = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AramaMetni = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ogrenciler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ogrenciler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Siparisler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OgrenciId = table.Column<int>(type: "integer", nullable: false),
                    TeslimSaatiId = table.Column<int>(type: "integer", nullable: false),
                    TeslimTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    SiraNo = table.Column<int>(type: "integer", nullable: false),
                    Durum = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Not = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ToplamTutar = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    Olusturulma = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Siparisler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Siparisler_Ogrenciler_OgrenciId",
                        column: x => x.OgrenciId,
                        principalTable: "Ogrenciler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Siparisler_TeslimSaatleri_TeslimSaatiId",
                        column: x => x.TeslimSaatiId,
                        principalTable: "TeslimSaatleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SiparisKalemleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SiparisId = table.Column<int>(type: "integer", nullable: false),
                    MenuUrunuId = table.Column<int>(type: "integer", nullable: false),
                    Adet = table.Column<int>(type: "integer", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiparisKalemleri", x => x.Id);
                    table.CheckConstraint("CK_SiparisKalemleri_Adet", "\"Adet\" > 0");
                    table.ForeignKey(
                        name: "FK_SiparisKalemleri_MenuUrunleri_MenuUrunuId",
                        column: x => x.MenuUrunuId,
                        principalTable: "MenuUrunleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SiparisKalemleri_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_Eposta",
                table: "Kullanicilar",
                column: "Eposta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MenuUrunleri_Ad",
                table: "MenuUrunleri",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MenuUrunleri_Kategori",
                table: "MenuUrunleri",
                column: "Kategori");

            migrationBuilder.CreateIndex(
                name: "IX_Ogrenciler_KullaniciId",
                table: "Ogrenciler",
                column: "KullaniciId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ogrenciler_OgrenciNo",
                table: "Ogrenciler",
                column: "OgrenciNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SiparisKalemleri_MenuUrunuId",
                table: "SiparisKalemleri",
                column: "MenuUrunuId");

            migrationBuilder.CreateIndex(
                name: "IX_SiparisKalemleri_SiparisId_MenuUrunuId",
                table: "SiparisKalemleri",
                columns: new[] { "SiparisId", "MenuUrunuId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_OgrenciId",
                table: "Siparisler",
                column: "OgrenciId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_TeslimSaatiId",
                table: "Siparisler",
                column: "TeslimSaatiId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_TeslimTarihi_TeslimSaatiId_SiraNo",
                table: "Siparisler",
                columns: new[] { "TeslimTarihi", "TeslimSaatiId", "SiraNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeslimSaatleri_Baslangic",
                table: "TeslimSaatleri",
                column: "Baslangic",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiparisKalemleri");

            migrationBuilder.DropTable(
                name: "MenuUrunleri");

            migrationBuilder.DropTable(
                name: "Siparisler");

            migrationBuilder.DropTable(
                name: "Ogrenciler");

            migrationBuilder.DropTable(
                name: "TeslimSaatleri");

            migrationBuilder.DropTable(
                name: "Kullanicilar");
        }
    }
}
