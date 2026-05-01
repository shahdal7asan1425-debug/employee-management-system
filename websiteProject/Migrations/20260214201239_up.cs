using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websiteProject.Migrations
{
    /// <inheritdoc />
    public partial class up : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Gender_Gender_Id",
                table: "Employees");

            migrationBuilder.AlterColumn<int>(
                name: "Gender_Id",
                table: "Employees",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Gender_Gender_Id",
                table: "Employees",
                column: "Gender_Id",
                principalTable: "Gender",
                principalColumn: "Gender_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Gender_Gender_Id",
                table: "Employees");

            migrationBuilder.AlterColumn<int>(
                name: "Gender_Id",
                table: "Employees",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Gender_Gender_Id",
                table: "Employees",
                column: "Gender_Id",
                principalTable: "Gender",
                principalColumn: "Gender_ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
