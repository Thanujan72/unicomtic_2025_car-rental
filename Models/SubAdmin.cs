using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Car_Rent_System.Models
{
    public class SubAdmin
    {
        [Key]
        public int SubAdminID { get; set; }

        [Required]
        public string UserID { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(max)")]
        public string Permissions { get; set; } = "{}"; // JSON string

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("UserID")]
        public virtual ApplicationUser User { get; set; } = null!;
    }
}