using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websiteProject.Migrations
{
    /// <inheritdoc />
    public partial class isactive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Gender_Gender_Id",
                table: "Employees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Gender",
                table: "Gender");

            migrationBuilder.RenameTable(
                name: "Gender",
                newName: "gender");

            migrationBuilder.AlterColumn<string>(
                name: "info",
                table: "Employees",
                type: "nvarchar(25)",
                maxLength: 25,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(25)",
                oldMaxLength: 25);

            migrationBuilder.AddColumn<bool>(
                name: "IA_Active",
                table: "Departments",
                type: "bit",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_gender",
                table: "gender",
                column: "Gender_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_gender_Gender_Id",
                table: "Employees",
                column: "Gender_Id",
                principalTable: "gender",
                principalColumn: "Gender_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_gender_Gender_Id",
                table: "Employees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_gender",
                table: "gender");

            migrationBuilder.DropColumn(
                name: "IA_Active",
                table: "Departments");

            migrationBuilder.RenameTable(
                name: "gender",
                newName: "Gender");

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

            migrationBuilder.AddPrimaryKey(
                name: "PK_Gender",
                table: "Gender",
                column: "Gender_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Gender_Gender_Id",
                table: "Employees",
                column: "Gender_Id",
                principalTable: "Gender",
                principalColumn: "Gender_ID");
        }
    }
}
