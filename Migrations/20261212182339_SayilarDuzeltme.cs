using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IsaretDili.Migrations;

/// <inheritdoc />
public partial class _20261212182339_SayilarDuzeltme : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 3,
            column: "Ad",
            value: "Sayılar");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "Kategoriler",
            keyColumn: "Id",
            keyValue: 3,
            column: "Ad",
            value: "Sayilar");
    }
}
