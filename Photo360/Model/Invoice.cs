using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Photo360.Model
{
    public class Invoice
    {
        [Key]
        public int Id { get; set; }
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
        public int ProjectId { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public Project? Project { get; set; }
        public IEnumerable<InvoiceGood>? InvoiceGoods {get;set;}
    }
}
