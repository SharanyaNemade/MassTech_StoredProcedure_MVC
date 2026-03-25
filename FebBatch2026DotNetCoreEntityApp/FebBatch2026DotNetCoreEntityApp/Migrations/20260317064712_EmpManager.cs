using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FebBatch2026DotNetCoreEntityApp.Migrations
{
    /// <inheritdoc />
    public partial class EmpManager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "mid",
                table: "emps",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "managers",
                columns: table => new
                {
                    mid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    mname = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_managers", x => x.mid);
                });

            migrationBuilder.CreateIndex(
                name: "IX_emps_mid",
                table: "emps",
                column: "mid");

            migrationBuilder.AddForeignKey(
                name: "FK_emps_managers_mid",
                table: "emps",
                column: "mid",
                principalTable: "managers",
                principalColumn: "mid",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_emps_managers_mid",
                table: "emps");

            migrationBuilder.DropTable(
                name: "managers");

            migrationBuilder.DropIndex(
                name: "IX_emps_mid",
                table: "emps");

            migrationBuilder.DropColumn(
                name: "mid",
                table: "emps");
        }
    }
}
