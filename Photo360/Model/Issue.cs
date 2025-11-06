using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Photo360.Model
{
    public class Issue
    {
        [Key]
        public int Id { get; set; }
        public int PhotoAnalyzeResultId { get; set; }
        public string IssueText { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public PhotoAnalyzeResult? PhotoAnalyzeResult { get; set; }
    }
}
