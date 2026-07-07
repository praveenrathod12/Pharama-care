using System.ComponentModel.DataAnnotations;

namespace PharmacyManagement.DTO
{
    public class ReduceStockDTO
    {
        [Required]
        public int Quantity { get; set; }
        
        public string? Reason { get; set; } = "Doctor Order";
    }
}