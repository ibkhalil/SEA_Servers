using System.ComponentModel.DataAnnotations;
using SEA_Servers.Models;

namespace SEA_Servers.Models
{
    public class Department
    {
        [Key]
        [StringLength(10)]
        public string DeptCode { get; set; } = string.Empty;

        [Required]
        public string DeptName { get; set; } = string.Empty;

        [Required]
        public string GdName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string GdEmail { get; set; } = string.Empty;

        // Navigation
        public ICollection<Director> Directors { get; set; } = new List<Director>();

    }
}
