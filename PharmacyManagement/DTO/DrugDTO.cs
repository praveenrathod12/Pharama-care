using System.ComponentModel.DataAnnotations;

namespace PharmacyManagement.DTO
{
    
    public class DrugDTO
    {
        public int DrugId { get; set; }
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? StorageInstructions { get; set; }
        public bool IsPrescriptionRequired { get; set; }
       
    }

    public class DrugViewDTO
    {
        public int DrugId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

    
    public class CreateDrugDTO
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Manufacturer { get; set; }
        [Range(0.01, 10000)]
        public decimal Price { get; set; }
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int SupplierId { get; set; } = 1;

        [MaxLength(250)]
        public string? StorageInstructions { get; set; }
        public bool IsPrescriptionRequired { get; set; } = false;
        
    }

    // DTO for updating an existing Drug
    public class UpdateDrugDTO
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Manufacturer { get; set; }
        [Required]
        [Range(0.01, 10000)]
        public decimal Price { get; set; }

        [MaxLength(250)]
        public string? StorageInstructions { get; set; }
        public bool IsPrescriptionRequired { get; set; }
    }
}

