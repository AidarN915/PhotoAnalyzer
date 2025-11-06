using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Photo360.Model
{
    public class PhotoAnalyzeResult
    {
        [Key]
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Compliance { get; set; }
        public ICollection<Issue>? Issues { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public Project? Project { get; set; }
    }
}
