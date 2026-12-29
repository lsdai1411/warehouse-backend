using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Warehouse.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VoucherDetails_VoucherId",
                table: "VoucherDetails");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Vouchers_Status",
                table: "Vouchers",
                sql: "[Status] IN ('Draft', 'Confirmed', 'Cancelled')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Vouchers_Type",
                table: "Vouchers",
                sql: "[Type] IN ('In', 'Out')");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherDetails_VoucherId_ProductId",
                table: "VoucherDetails",
                columns: new[] { "VoucherId", "ProductId" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_VoucherDetails_UnitPrice",
                table: "VoucherDetails",
                sql: "[UnitPrice] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_MinStock",
                table: "Products",
                sql: "[MinStock] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Vouchers_Status",
                table: "Vouchers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Vouchers_Type",
                table: "Vouchers");

            migrationBuilder.DropIndex(
                name: "IX_VoucherDetails_VoucherId_ProductId",
                table: "VoucherDetails");

            migrationBuilder.DropCheckConstraint(
                name: "CK_VoucherDetails_UnitPrice",
                table: "VoucherDetails");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_MinStock",
                table: "Products");

            migrationBuilder.CreateIndex(
                name: "IX_VoucherDetails_VoucherId",
                table: "VoucherDetails",
                column: "VoucherId");
        }
    }
}
