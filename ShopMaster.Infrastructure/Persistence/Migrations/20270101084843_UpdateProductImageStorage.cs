using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopMaster.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProductImageStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Url",
                table: "ProductImages",
                newName: "StorageKey");

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "ProductImages",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "ProductImages");

            migrationBuilder.RenameColumn(
                name: "StorageKey",
                table: "ProductImages",
                newName: "Url");
        }
    }
}
