using System.ComponentModel.DataAnnotations;

namespace RealEstate.Models
{
    public class MaintenanceRequest
    {
        [Key]
        public int RequestId { get; set; }

        [Required]
        public int PropertyId { get; set; }
        public Property? Property { get; set; }

        public int? LeaseId { get; set; }
        public Lease? Lease { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Submitted";

        [Required]
        [MaxLength(50)]
        public string Priority { get; set; } = "Medium";

        public DateTime RequestedDate { get; set; } = DateTime.UtcNow;
        public DateTime? CompletionDate { get; set; }

        public string? ResolutionNotes { get; set; }
    }
}
