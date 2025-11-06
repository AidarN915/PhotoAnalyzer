using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Photo360.Migrations
{
    /// <inheritdoc />
    public partial class goodsTax : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TotalWeight",
                table: "Invoices",
                newName: "TotalWeightNetto");

            migrationBuilder.AddColumn<double>(
                name: "TotalWeightBrutto",
                table: "Invoices",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "GoodsTaxDiscount",
                table: "InvoiceGoods",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "GoodsTaxPercent",
                table: "InvoiceGoods",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "GoodsTaxSum",
                table: "InvoiceGoods",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalWeightBrutto",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "GoodsTaxDiscount",
                table: "InvoiceGoods");

            migrationBuilder.DropColumn(
                name: "GoodsTaxPercent",
                table: "InvoiceGoods");

            migrationBuilder.DropColumn(
                name: "GoodsTaxSum",
                table: "InvoiceGoods");

            migrationBuilder.RenameColumn(
                name: "TotalWeightNetto",
                table: "Invoices",
                newName: "TotalWeight");
        }
    }
}
