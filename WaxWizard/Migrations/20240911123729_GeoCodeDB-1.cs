using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaxWizard.Migrations
{
    /// <inheritdoc />
    public partial class GeoCodeDB1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GeoCode",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZipCode = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(9,5)", precision: 9, scale: 5, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(9,5)", precision: 9, scale: 5, nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StateNameShort = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    StateNameFull = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)

                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoCode", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GeoCode");
        }
    }
}
