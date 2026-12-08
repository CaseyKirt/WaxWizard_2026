using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaxWizard.Migrations
{
    /// <inheritdoc />
    public partial class Migration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SkiAreaTypesId",
                table: "SkiEvents",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SkiEvents_SkiAreaTypesId",
                table: "SkiEvents",
                column: "SkiAreaTypesId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkiEvents_SkiAreasTypes_SkiAreaTypesId",
                table: "SkiEvents",
                column: "SkiAreaTypesId",
                principalTable: "SkiAreasTypes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkiEvents_SkiAreasTypes_SkiAreaTypesId",
                table: "SkiEvents");

            migrationBuilder.DropIndex(
                name: "IX_SkiEvents_SkiAreaTypesId",
                table: "SkiEvents");

            migrationBuilder.DropColumn(
                name: "SkiAreaTypesId",
                table: "SkiEvents");
        }
    }
}
