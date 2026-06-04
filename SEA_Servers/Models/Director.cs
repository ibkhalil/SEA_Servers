using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using SEA_Servers.Models;

namespace SEA_Servers.Models
{
    public class Director
    {
        [Key]
        public int DirId { get; set; }

        [Required]
        [StringLength(100)]
        public string DirName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string DirEmail { get; set; } = null!;

        [Required]
        [StringLength(10)]
        public string DeptCode { get; set; } = null!;

        [JsonIgnore]
        public virtual ICollection<Section> Sections { get; set; } = new List<Section>();

        [JsonIgnore]
        [ForeignKey(nameof(DeptCode))]
        public virtual Department? Department { get; set; } = null!;
    }
}
