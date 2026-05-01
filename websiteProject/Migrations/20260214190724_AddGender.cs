using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websiteProject.Migrations
{
    /// <inheritdoc />
    public partial class AddGender : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Gender_Gender_Id",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_Gender_Id",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "Gender_Id",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "gender",
                table: "Employees");

            migrationBuilder.AlterColumn<string>(
                name: "info",
                table: "Employees",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldMaxLength: 25);

            migrationBuilder.AddColumn<int>(
                name: "GenderId",
                table: "Employees",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_GenderId",
                table: "Employees",
                column: "GenderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Gender_GenderId",
                table: "Employees",
                column: "GenderId",
                principalTable: "Gender",
                principalColumn: "Gender_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Gender_GenderId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_GenderId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "Employees");

            migrationBuilder.AlterColumn<string>(
                name: "info",
                table: "Employees",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldMaxLength: 25,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Gender_Id",
                table: "Employees",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "gender",
                table: "Employees",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Gender_Id",
                table: "Employees",
                column: "Gender_Id");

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
