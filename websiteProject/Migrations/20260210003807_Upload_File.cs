using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websiteProject.Migrations
{
    /// <inheritdoc />
    public partial class Upload_File : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Image_Name",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Image_Name",
                table: "Employees");
        }
    }
}
