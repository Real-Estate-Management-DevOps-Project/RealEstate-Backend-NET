using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstate.Models
{
    public class Lease
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LeaseId { get; set; }

        [Required]
        public int PropertyId { get; set; }
        public Property? Property { get; set; }

        [Required]
        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal MonthlyRent { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? SecurityDeposit { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Active"; 
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    }
}
