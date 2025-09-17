using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace C44_G03_EF02.Migrations
{
    /// <inheritdoc />
    public partial class OneToOneRelationShipBetweenEmployeeAndDepartmentTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BossId",
                schema: "Sales",
                table: "Deprtments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Deprtments_BossId",
                schema: "Sales",
                table: "Deprtments",
                column: "BossId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Deprtments_Employee_BossId",
                schema: "Sales",
                table: "Deprtments",
                column: "BossId",
                principalTable: "Employee",
                principalColumn: "EmpId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Deprtments_Employee_BossId",
                schema: "Sales",
                table: "Deprtments");

            migrationBuilder.DropIndex(
                name: "IX_Deprtments_BossId",
                schema: "Sales",
                table: "Deprtments");

            migrationBuilder.DropColumn(
                name: "BossId",
                schema: "Sales",
                table: "Deprtments");
        }
    }
}
