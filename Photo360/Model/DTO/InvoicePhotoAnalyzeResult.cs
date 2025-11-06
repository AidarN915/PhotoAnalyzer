namespace Photo360.Model.DTO
{
    public class InvoicePhotoAnalyzeResult
    {
        public string InvoiceNumber { get; set; }
        public string InvoiceName { get; set; }
        public string InvoiceTransportType { get; set; }
        public string InvoiceTransportName { get; set; }
        public string InvoiceGoodsManufacterCompany { get; set; }
        public string InvoiceGoodsManufacterCountry { get; set; }
        public string InvoiceExporterCountry { get; set; }
        public string InvoiceExporterBankAccount { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string InvoiceExporter { get; set; }
        public string InvoiceExporterAddress { get; set; }
        public string InvoiceExporterPhone { get; set; }
        public string InvoiceExporterMail { get; set; }
        public string InvoiceReceiver { get; set; }
        public string InvoiceReceiverAddress { get; set; }
        public string InvoiceReceiverPhone { get; set; }
        public string InvoiceReceiverMail { get; set; }
        public string InvoiceReceiverCountry { get; set; }
        public string InvoiceReceiverBankAccount { get; set; }
        public double TotalWeightNetto { get; set; }
        public double TotalWeightBrutto { get; set; }
        public double InvoiceTotalSum { get; set; }
        public double InvoicePaid { get; set; }
        public double InvoiceDue { get; set; }

        public List<GoodsReceived> GoodsReceived { get; set; }
    }
    public class GoodsReceived
    {
        public string GoodName { get; set; }
        public double GoodsCount { get; set; }
        public string GoodsUnits { get; set; }
        public double GoodsPrice { get; set; }
        public double GoodsTotal { get; set; }
        public double GoodsWeight { get; set; }
        public string GoodsContainerNo { get; set; }
        public string GoodsManufacterCountry { get; set; }
        public double GoodsDiscount { get; set; }
        public string Currency { get; set; }
        public double GoodsTaxPercent { get; set; }
        public double GoodsTaxSum { get; set; }
        public double GoodsTaxDiscount { get; set; }
    }
}
