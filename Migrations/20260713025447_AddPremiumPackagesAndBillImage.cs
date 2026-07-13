using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobGenZZ.Migrations
{
    /// <inheritdoc />
    public partial class AddPremiumPackagesAndBillImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BillImagePath",
                table: "PremiumOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PremiumPackages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OriginalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DurationMonths = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PremiumPackages", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "PremiumPackages",
                columns: new[] { "Id", "DurationMonths", "IsActive", "Name", "OriginalPrice", "SalePrice" },
                values: new object[,]
                {
                    { 1, 1, true, "Premium 1 tháng", 98000m, 68600m },
                    { 2, 3, true, "Premium 3 tháng", 199000m, 139300m },
                    { 3, 6, true, "Premium 6 tháng", 599000m, 419300m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PremiumPackages");

            migrationBuilder.DropColumn(
                name: "BillImagePath",
                table: "PremiumOrders");
        }
    }
}
