using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace PharmacyManagement.Models
{
    public class Drug
    {
        [Key]
        public int DrugId { get; set; }
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        
        public int Stock { get; set; }

        public string? StorageInstructions { get; set; }
        public bool IsPrescriptionRequired { get; set; } = false;
    }
}