using System.ComponentModel.DataAnnotations;

namespace SEA_Servers.Models
{
    public class Users
    {
        [Key]
        public int? UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string UserEmail { get; set; } = string.Empty;

        // Consider adding a separate field for storing the hashed password
        // Adjust the size according to the hashing algorithm you use (e.g., PBKDF2 typically produces longer strings)
        [StringLength(256)] // Adjust size as needed
        public string? PasswordHash { get; set; } // <-- Renamed and intended for hashed password

        [StringLength(256)]
        public string? PasswordSalt { get; set; }

        [StringLength(256)]
        public string? FullName { get; set; }

        public string? PhotoBase64 { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string? PhotoSource { get; set; }

        // 🔽 New fields for login tracking
        public DateTime? LastLoginTime { get; set; }
        public int LoginCount { get; set; } = 0;
    }
}