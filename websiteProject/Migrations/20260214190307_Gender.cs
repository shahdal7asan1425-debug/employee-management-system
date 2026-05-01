using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websiteProject.Migrations
{
    /// <inheritdoc />
    public partial class Gender : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateTable(
                name: "Gender",
                columns: table => new
                {
                    Gender_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Gender_Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gender", x => x.Gender_ID);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Gender_Gender_Id",
                table: "Employees");

            migrationBuilder.DropTable(
                name: "Gender");

            migrationBuilder.DropIndex(
                name: "IX_Employees_Gender_Id",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "Gender_Id",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "gender",
                table: "Employees");
        }
    }
}
