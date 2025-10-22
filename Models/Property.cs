using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstate.Models
{
    public class Property
    {
        [Key]
        public int PropertyId { get; set; }

        [Required]
        public string AddressLine1 { get; set; } = string.Empty;
        
        [Required]
        public string PropertyType { get; set; } = string.Empty;

        public int? Bedrooms { get; set; }
        [Column(TypeName = "decimal(10, 2)")]

        public decimal RentAmount { get; set; }

        public int? OwnerId { get; set; }

        public Owner? Owner { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        [Required]
        public string City { get; set; } = string.Empty;
    }
}
