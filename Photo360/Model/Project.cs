using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Photo360.Model
{
    public class Project
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string ProjectName { get; set; }
        public ICollection<Invoice>? Invoices { get; set; }
        public ICollection<PhotoAnalyzeResult>? PhotoAnalyzeResults { get; set; }
    }
}
