using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using SEA_Servers.Models;

namespace SEA_Servers.Models
{
    public class Section
    {
        [Key]
        public int SectionId { get; set; }

        [Required]
        public string SectionName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? SectionEmail { get; set; }

        [Required]
        [StringLength(20)]
        public string? SectionCode { get; set; } = null!;

        // Foreign Key for the Department relationship
        [Required] // Assuming a Section must belong to a Department
        [ForeignKey(nameof(Director))]
        public int DirId { get; set; }

        [JsonIgnore]
        public virtual Director? Director { get; set; }

        [JsonIgnore] // Prevents serialization issues if needed
        public virtual ICollection<SectionDelegate> SectionDelegates { get; set; } = new List<SectionDelegate>();

        [JsonIgnore]
        public virtual ICollection<SEAServer> SEAServers { get; set; } = new List<SEAServer>();
    }
}
