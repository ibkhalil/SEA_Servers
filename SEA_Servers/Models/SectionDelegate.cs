using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SEA_Servers.Models
{
    public class SectionDelegate
    {
        [Key]
        public int DelegateId { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string? DelegateEmail { get; set; }

        public int SectionId { get; set; }
        public virtual Section Section { get; set; } = default!;

    }
}
