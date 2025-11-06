using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Photo360.Model
{
    public class InvoiceGood
    {
        [Key]
        public int Id { get; set; }
        public string GoodName { get; set; }
        public float GoodsCount { get; set; }
        public string GoodsUnits { get; set; }
        public double GoodsPrice { get; set; }
        public double GoodsTotal { get; set; }
        public double GoodsWeight { get; set; }
        public string GoodsContainerNo { get; set; }
        public string GoodsManufacterCountry { get; set; }
        public string Currency { get; set; }
        public double GoodsDiscount { get; set; }
        public double GoodsTaxPercent { get; set; }
        public double GoodsTaxSum { get; set; }
        public double GoodsTaxDiscount { get; set; }
        public int InvoiceId { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public Invoice? Invoice { get; set; }
    }
}
