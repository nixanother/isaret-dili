using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsaretDili.Migrations;

/// <inheritdoc />
public partial class _20261208184635_IlkKurulum : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Kategoriler",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Ad = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Kategoriler", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Kullanicilar",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AdSoyad = table.Column<string>(type: "TEXT", nullable: false),
                Eposta = table.Column<string>(type: "TEXT", nullable: false),
                SifreHash = table.Column<string>(type: "TEXT", nullable: false),
                KayitTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Kullanicilar", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Kelimeler",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Ad = table.Column<string>(type: "TEXT", nullable: false),
                Video = table.Column<string>(type: "TEXT", nullable: false),
                KategoriId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Kelimeler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Kelimeler_Kategoriler_KategoriId",
                    column: x => x.KategoriId,
                    principalTable: "Kategoriler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Ilerlemeler",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                KullaniciId = table.Column<int>(type: "INTEGER", nullable: false),
                KelimeId = table.Column<int>(type: "INTEGER", nullable: false),
                DogruSayisi = table.Column<int>(type: "INTEGER", nullable: false),
                YanlisSayisi = table.Column<int>(type: "INTEGER", nullable: false),
                SonGuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ilerlemeler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Ilerlemeler_Kelimeler_KelimeId",
                    column: x => x.KelimeId,
                    principalTable: "Kelimeler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Ilerlemeler_Kullanicilar_KullaniciId",
                    column: x => x.KullaniciId,
                    principalTable: "Kullanicilar",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Ilerlemeler_KelimeId",
            table: "Ilerlemeler",
            column: "KelimeId");

        migrationBuilder.CreateIndex(
            name: "IX_Ilerlemeler_KullaniciId",
            table: "Ilerlemeler",
            column: "KullaniciId");

        migrationBuilder.CreateIndex(
            name: "IX_Kelimeler_KategoriId",
            table: "Kelimeler",
            column: "KategoriId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Ilerlemeler");

        migrationBuilder.DropTable(
            name: "Kelimeler");

        migrationBuilder.DropTable(
            name: "Kullanicilar");

        migrationBuilder.DropTable(
            name: "Kategoriler");
    }
}
