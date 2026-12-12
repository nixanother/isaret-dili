using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IsaretDili.Migrations;

/// <inheritdoc />
public partial class _20261212174831_BaslangicVerileri : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Kategoriler",
            columns: new[] { "Id", "Ad" },
            values: new object[,]
            {
                { 1, "Günlük Hayat" },
                { 2, "Renkler" },
                { 3, "Sayilar" },
                { 4, "Hayvanlar" },
                { 5, "Resmi" },
                { 6, "Duygular" },
                { 7, "Yiyecek ve İçecekler" },
                { 8, "Spor ve Aktiviteler" },
                { 9, "Ulaşım" },
                { 10, "Sağlık ve Vücut" },
                { 11, "Eğitim ve Meslekler" },
                { 12, "Hobiler ve Eğlence" },
                { 13, "Doğa ve Çevre" },
                { 14, "Teknoloji ve Bilim" },
                { 15, "Sosyal ve Kültürel" },
                { 16, "Tatil ve Seyahat" },
                { 17, "Alışveriş ve Moda" },
                { 18, "Müzik ve Sanat" },
                { 19, "Aile ve Arkadaşlar" },
                { 20, "Dini ve Manevi" },
                { 21, "Hava Durumu" },
                { 22, "Zaman ve Tarih" },
                { 23, "Ev ve Yaşam" },
                { 24, "İş ve Ekonomi" }
            });

        migrationBuilder.InsertData(
            table: "Kelimeler",
            columns: new[] { "Id", "Ad", "KategoriId", "Video" },
            values: new object[,]
            {
                { 1, "Merhaba", 1, "merhaba.mp4" },
                { 2, "Teşekkürler", 1, "tesekkurler.mp4" },
                { 3, "Kırmızı", 2, "kirmizi.mp4" },
                { 4, "Mavi", 2, "mavi.mp4" },
                { 5, "Bir", 3, "bir.mp4" },
                { 6, "İki", 3, "iki.mp4" },
                { 7, "Kedi", 4, "kedi.mp4" },
                { 8, "Köpek", 4, "kopek.mp4" },
                { 9, "Daire", 5, "daire.mp4" },
                { 10, "Üzgün", 6, "uzgun.mp4" },
                { 11, "Elma", 7, "elma.mp4" },
                { 12, "Futbol", 8, "futbol.mp4" },
                { 13, "Araba", 9, "araba.mp4" },
                { 14, "Baş", 10, "bas.mp4" },
                { 15, "Öğretmen", 11, "ogretmen.mp4" },
                { 16, "Resim", 12, "resim.mp4" },
                { 17, "Ağaç", 13, "agac.mp4" },
                { 18, "Bilgisayar", 14, "bilgisayar.mp4" },
                { 19, "Arkadaş", 19, "arkadas.mp4" },
                { 20, "Cami", 20, "cami.mp4" },
                { 21, "Güneşli", 21, "gunesli.mp4" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 15);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 16);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 17);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 18);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 22);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 23);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 24);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 12);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 13);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 14);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 15);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 16);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 17);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 18);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 19);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 20);

        migrationBuilder.DeleteData(
            table: "Kelimeler",
            keyColumn: "Id",
            keyValue: 21);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 12);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 13);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 14);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 19);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 20);

        migrationBuilder.DeleteData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 21);
    }
}
