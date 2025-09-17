using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace C44_G03_EF02.Migrations
{
    /// <inheritdoc />
    public partial class AddsomeData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Deduction",
                table: "Employee");

            migrationBuilder.RenameColumn(
                name: "Salary",
                table: "Employee",
                newName: "EmployeeSalary");

            migrationBuilder.AlterColumn<decimal>(
                name: "EmployeeSalary",
                table: "Employee",
                type: "decimal(10,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EmployeeSalary",
                table: "Employee",
                newName: "Salary");

            migrationBuilder.AlterColumn<decimal>(
                name: "Salary",
                table: "Employee",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)");

            migrationBuilder.AddColumn<int>(
                name: "Deduction",
                table: "Employee",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
