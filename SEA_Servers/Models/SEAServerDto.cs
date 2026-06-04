using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SEA_Servers.Models
{
    public class SEAServerDto
    {
        public int Id { get; set; }
        public string SEA_IP { get; set; } = string.Empty;
        public string? SEA_APPLICATIONS { get; set; }
        public string? SEA_USERS { get; set; }
        public string? SEA_APPDB { get; set; }
        public string? SEA_COMMENT { get; set; }

        [NotMapped]
        public string? SEA_Delegate_Email { get; set; }

        public string? ServerType { get; set; }

        // ✅ Status
        public bool ConfirmDismantled { get; set; } = false;
        public bool ConfirmInactive { get; set; } = false;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // ✅ Flat Fields (for display only) - Mark as NotMapped if they're not database columns
        [NotMapped]
        public string? SEA_GD { get; set; }
        [NotMapped]
        public string? SEA_DIR { get; set; }
        [NotMapped]
        public string? SEA_DIR_Email { get; set; }
        [NotMapped]
        public string? SEA_SM { get; set; }
        [NotMapped]
        public string? SEA_SM_Email { get; set; }
    }
}