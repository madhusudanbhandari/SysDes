using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryManagement.web.Migrations
{
    /// <inheritdoc />
    public partial class AddProductOwner : Migration
    {
        /// <inheritdoc />
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.AddColumn<int>(
        name: "OwnerId",
        table: "Products",
        type: "integer",
        nullable: true);

    migrationBuilder.CreateIndex(
        name: "IX_Products_OwnerId",
        table: "Products",
        column: "OwnerId");

    migrationBuilder.AddForeignKey(
        name: "FK_Products_Users_OwnerId",
        table: "Products",
        column: "OwnerId",
        principalTable: "Users",
        principalColumn: "Id",
        onDelete: ReferentialAction.Restrict);
}

        /// <inheritdoc />
protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropForeignKey(
        name: "FK_Products_Users_OwnerId",
        table: "Products");

    migrationBuilder.DropIndex(
        name: "IX_Products_OwnerId",
        table: "Products");

    migrationBuilder.DropColumn(
        name: "OwnerId",
        table: "Products");
}
    }
}
