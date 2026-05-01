using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websiteProject.Migrations
{
    /// <inheritdoc />
    public partial class second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Departments_Dep_Id",
                table: "Employees");

            migrationBuilder.AlterColumn<int>(
                name: "Dep_Id",
                table: "Employees",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Departments_Dep_Id",
                table: "Employees",
                column: "Dep_Id",
                principalTable: "Departments",
                principalColumn: "Dep_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Departments_Dep_Id",
                table: "Employees");

            migrationBuilder.AlterColumn<int>(
                name: "Dep_Id",
                table: "Employees",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Departments_Dep_Id",
                table: "Employees",
                column: "Dep_Id",
                principalTable: "Departments",
                principalColumn: "Dep_Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
