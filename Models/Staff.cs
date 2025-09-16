using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Car_Rent_System.Models
{
    public class Staff
    {
        [Key]
        public int StaffID { get; set; }

        [Required]
        public string UserID { get; set; } = string.Empty;

        [StringLength(50)]
        public string Role { get; set; } = string.Empty; // e.g., "Inspector"

        [StringLength(100)]
        public string? AssignedArea { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("UserID")]
        public virtual ApplicationUser User { get; set; } = null!;
    }
}