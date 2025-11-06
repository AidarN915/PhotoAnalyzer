using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Photo360.Migrations
{
    /// <inheritdoc />
    public partial class InvoiceFullInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "InvoiceDate",
                table: "Invoices",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<double>(
                name: "InvoiceDue",
                table: "Invoices",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceExporterAddress",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceExporterBankAccount",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceExporterCountry",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceExporterMail",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceExporterPhone",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceGoodsManufacterCompany",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceGoodsManufacterCountry",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceName",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "InvoicePaid",
                table: "Invoices",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceReceiverAddress",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceReceiverBankAccount",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceReceiverCountry",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceReceiverMail",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceReceiverPhone",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "InvoiceTotal",
                table: "Invoices",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceTransportName",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceTransportType",
                table: "Invoices",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "TotalWeight",
                table: "Invoices",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "GoodsContainerNo",
                table: "InvoiceGoods",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "GoodsDiscount",
                table: "InvoiceGoods",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "GoodsManufacterCountry",
                table: "InvoiceGoods",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "GoodsTotal",
                table: "InvoiceGoods",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "GoodsUnits",
                table: "InvoiceGoods",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "GoodsWeight",
                table: "InvoiceGoods",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InvoiceDate",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceDue",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceExporterAddress",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceExporterBankAccount",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceExporterCountry",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceExporterMail",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceExporterPhone",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceGoodsManufacterCompany",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceGoodsManufacterCountry",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceName",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceNumber",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoicePaid",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceReceiverAddress",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceReceiverBankAccount",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceReceiverCountry",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceReceiverMail",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceReceiverPhone",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceTotal",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceTransportName",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "InvoiceTransportType",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "TotalWeight",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "GoodsContainerNo",
                table: "InvoiceGoods");

            migrationBuilder.DropColumn(
                name: "GoodsDiscount",
                table: "InvoiceGoods");

            migrationBuilder.DropColumn(
                name: "GoodsManufacterCountry",
                table: "InvoiceGoods");

            migrationBuilder.DropColumn(
                name: "GoodsTotal",
                table: "InvoiceGoods");

            migrationBuilder.DropColumn(
                name: "GoodsUnits",
                table: "InvoiceGoods");

            migrationBuilder.DropColumn(
                name: "GoodsWeight",
                table: "InvoiceGoods");
        }
    }
}
