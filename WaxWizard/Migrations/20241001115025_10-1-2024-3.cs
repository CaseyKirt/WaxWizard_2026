using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaxWizard.Migrations
{
    /// <inheritdoc />
    public partial class _10120243 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // No earlier migration adds GeoCode.WXStation (it was added by hand to the original database),
            // so a brand-new database would fail on the AlterColumn below. Add it first when it is missing.
            migrationBuilder.Sql(
                "IF COL_LENGTH(N'GeoCode', N'WXStation') IS NULL ALTER TABLE [GeoCode] ADD [WXStation] nvarchar(max) NOT NULL DEFAULT N'';");

            migrationBuilder.AlterColumn<string>(
                name: "WXStation",
                table: "GeoCode",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "WXOffice",
                table: "GeoCode",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "TimeZone",
                table: "GeoCode",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitude",
                table: "GeoCode",
                type: "decimal(9,5)",
                precision: 9,
                scale: 5,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,5)",
                oldPrecision: 9,
                oldScale: 5);

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitude",
                table: "GeoCode",
                type: "decimal(9,5)",
                precision: 9,
                scale: 5,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,5)",
                oldPrecision: 9,
                oldScale: 5);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WXStation",
                table: "GeoCode",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "WXOffice",
                table: "GeoCode",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TimeZone",
                table: "GeoCode",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Longitude",
                table: "GeoCode",
                type: "decimal(9,5)",
                precision: 9,
                scale: 5,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,5)",
                oldPrecision: 9,
                oldScale: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Latitude",
                table: "GeoCode",
                type: "decimal(9,5)",
                precision: 9,
                scale: 5,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(9,5)",
                oldPrecision: 9,
                oldScale: 5,
                oldNullable: true);
        }
    }
}
