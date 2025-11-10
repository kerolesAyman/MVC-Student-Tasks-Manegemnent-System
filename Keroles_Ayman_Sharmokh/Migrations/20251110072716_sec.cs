using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Keroles_Ayman_Sharmokh.Migrations
{
    /// <inheritdoc />
    public partial class sec : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Employee_Id",
                table: "Tasks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_Employee_Id",
                table: "Tasks",
                column: "Employee_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Employees_Employee_Id",
                table: "Tasks",
                column: "Employee_Id",
                principalTable: "Employees",
                principalColumn: "Emp_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Employees_Employee_Id",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_Employee_Id",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "Employee_Id",
                table: "Tasks");
        }
    }
}
