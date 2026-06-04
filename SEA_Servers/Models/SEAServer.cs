using SEA_Servers.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SEA_Servers.Models
{
    public class SEAServer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string SEA_IP { get; set; } = string.Empty;
        public string? SEA_APPLICATIONS { get; set; }
        public string? SEA_USERS { get; set; }
        public string? SEA_APPDB { get; set; }
        public string? SEA_COMMENT { get; set; }

        [NotMapped]
        public string? SEA_GD { get; set; } = string.Empty;
        [NotMapped]
        public string? SEA_DIR { get; set; } = string.Empty;
        [NotMapped]
        [StringLength(50)]
        public string? SEA_DIR_Email { get; set; }
        [NotMapped]
        public string SEA_SM { get; set; } = string.Empty;
        [NotMapped]
        [StringLength(50)]
        public string? SEA_SM_Email { get; set; }

        //[StringLength(50)]
        //public string? SEA_Delegate_Email { get; set; }

        public string? ServerType { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        public bool ConfirmDismantled { get; set; } = false;
        public bool ConfirmInactive { get; set; } = false;

        // 🔗 Relationship: SEAServer belongs to one Section
        public int? SectionId { get; set; }

        [ForeignKey("SectionId")]
        public virtual Section? Section { get; set; }

        // 🔗 Relationship: SEAServer created/modified by Users
        public int? CreatedByUserId { get; set; }
        public int? ModifiedByUserId { get; set; }

        [ForeignKey("CreatedByUserId")]
        public Users? CreatedByUser { get; set; }

        [ForeignKey("ModifiedByUserId")]
        public Users? ModifiedByUser { get; set; }
    }

}