using System.ComponentModel.DataAnnotations;

namespace PharmacyManagement.DTO
{
    public class PlaceOrderDTO
    {
        public int? DoctorId { get; set; }
        
        [Required]
        public int DrugId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }
}