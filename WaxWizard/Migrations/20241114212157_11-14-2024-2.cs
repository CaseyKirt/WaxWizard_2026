using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WaxWizard.Migrations
{
    /// <inheritdoc />
    public partial class _111420242 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Logoimage",
                table: "SkiShop",
                newName: "LogoImage");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LogoImage",
                table: "SkiShop",
                newName: "Logoimage");
        }
    }
}
