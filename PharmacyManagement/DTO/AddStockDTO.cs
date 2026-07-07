using System.ComponentModel.DataAnnotations;

namespace PharmacyManagement.DTO
{
    public class AddStockDTO
    {
        [Required]
        public int Quantity { get; set; }
        
        [Required]
        public DateTime ExpiryDate { get; set; }
        
        public int SupplierId { get; set; }
    }
}