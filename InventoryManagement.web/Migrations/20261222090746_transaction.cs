using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryManagement.web.Migrations
{
    /// <inheritdoc />
    public partial class transaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Categories_CategoryId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_CategoryId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "DurationFrom",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "PricePerItem",
                table: "Transactions");

            migrationBuilder.RenameColumn(
                name: "totalSales",
                table: "Transactions",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "totalPurchase",
                table: "Transactions",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "TotalSaleAmountInGivenDuration",
                table: "Transactions",
                newName: "UnitPrice");

            migrationBuilder.RenameColumn(
                name: "TotalPurchaseAmountInGivenDuration",
                table: "Transactions",
                newName: "TotalAmount");

            migrationBuilder.RenameColumn(
                name: "DurationTo",
                table: "Transactions",
                newName: "TransactionDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UnitPrice",
                table: "Transactions",
                newName: "TotalSaleAmountInGivenDuration");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Transactions",
                newName: "totalSales");

            migrationBuilder.RenameColumn(
                name: "TransactionDate",
                table: "Transactions",
                newName: "DurationTo");

            migrationBuilder.RenameColumn(
                name: "TotalAmount",
                table: "Transactions",
                newName: "TotalPurchaseAmountInGivenDuration");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "Transactions",
                newName: "totalPurchase");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Transactions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DurationFrom",
                table: "Transactions",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "PricePerItem",
                table: "Transactions",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CategoryId",
                table: "Transactions",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Categories_CategoryId",
                table: "Transactions",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
