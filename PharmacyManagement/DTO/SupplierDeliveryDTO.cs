using System.ComponentModel.DataAnnotations;

namespace PharmacyManagement.DTO
{
    public class SupplierDeliveryDTO
    {
        [Required]
        public List<DrugDeliveryItem> Drugs { get; set; } = new List<DrugDeliveryItem>();
        
        public DateTime DeliveryDate { get; set; } = DateTime.Now;
        public string? Notes { get; set; }
    }

    public class DrugDeliveryItem
    {
        [Required]
        public int DrugId { get; set; }
        
        [Required]
        public string DrugName { get; set; } = string.Empty;
        
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }
        
        [Required]
        public DateTime ExpiryDate { get; set; }
        
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
    }

    public class DeliveryResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> UpdatedDrugs { get; set; } = new List<string>();
    }
}