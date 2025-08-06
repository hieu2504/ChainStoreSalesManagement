using Microsoft.EntityFrameworkCore.Migrations;

namespace ChainStoreSalesManagement.Migrations
{
    public partial class FixSaleReportUserIdNullableForce : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SaleReports_AspNetUsers_UserId",
                table: "SaleReports");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "SaleReports",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleReports_AspNetUsers_UserId",
                table: "SaleReports",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SaleReports_AspNetUsers_UserId",
                table: "SaleReports");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "SaleReports",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SaleReports_AspNetUsers_UserId",
                table: "SaleReports",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
