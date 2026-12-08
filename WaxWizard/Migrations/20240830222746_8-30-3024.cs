using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaxWizard.Migrations
{
    /// <inheritdoc />
    public partial class _8303024 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "SkiAreaTypeName",
            //    table: "SkiAreas");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SkiAreaTypeName",
                table: "SkiAreas",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
