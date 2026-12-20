using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    /// <summary>
    /// Step 2 of the Employee → Unit change (step 1 = AddUnitsAndEmployeeUnitId,
    /// which added Employees.UnitId as NULL). Only apply this after every
    /// existing employee has been assigned a real unit — see the guard below.
    ///
    /// Hand-edited from the scaffolded version:
    ///  - the guard was added so the migration stops with a clear error
    ///    instead of depending on MySQL's sql_mode;
    ///  - "defaultValue: 0" was removed: in non-strict sql_mode MySQL would
    ///    silently turn every NULL UnitId into 0, a unit that doesn't exist.
    /// </summary>
    public partial class MakeEmployeeUnitIdRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Guard: fails with "Check constraint 'CK_EveryEmployeeHasAValidUnit'
            // is violated." if any employee has a NULL or non-existent UnitId.
            // It runs before any schema change, so a failure leaves the
            // database exactly as it was. Find the offending rows with:
            //   SELECT e.EmployeeId, e.EmployeeCode, e.UnitId
            //   FROM Employees e LEFT JOIN Units u ON u.UnitId = e.UnitId
            //   WHERE u.UnitId IS NULL;
            migrationBuilder.Sql("DROP TABLE IF EXISTS `__EmployeeUnitMigrationGuard`;");
            migrationBuilder.Sql(
                "CREATE TABLE `__EmployeeUnitMigrationGuard` (" +
                "`EmployeesWithoutValidUnit` int NOT NULL, " +
                "CONSTRAINT `CK_EveryEmployeeHasAValidUnit` CHECK (`EmployeesWithoutValidUnit` = 0));");
            migrationBuilder.Sql(
                "INSERT INTO `__EmployeeUnitMigrationGuard` (`EmployeesWithoutValidUnit`) " +
                "SELECT COUNT(*) FROM `Employees` e " +
                "LEFT JOIN `Units` u ON u.`UnitId` = e.`UnitId` " +
                "WHERE u.`UnitId` IS NULL;");
            migrationBuilder.Sql("DROP TABLE `__EmployeeUnitMigrationGuard`;");

            migrationBuilder.AlterColumn<int>(
                name: "UnitId",
                table: "Employees",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "UnitId",
                table: "Employees",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
