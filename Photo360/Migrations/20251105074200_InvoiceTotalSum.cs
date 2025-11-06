using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Photo360.Migrations
{
    /// <inheritdoc />
    public partial class InvoiceTotalSum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InvoiceTotal",
                table: "Invoices",
                newName: "InvoiceTotalSum");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InvoiceTotalSum",
                table: "Invoices",
                newName: "InvoiceTotal");
        }
    }
}
