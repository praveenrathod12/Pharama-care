using System;
using System.ComponentModel.DataAnnotations;

namespace PharmacyManagement.DTO
{
    
    public class OrderDTO
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public int DrugId { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }
        public DateTime PlacedAt { get; set; }

       
        public string? PrescriptionReference { get; set; }
        public DateTime? DateDispensed { get; set; }
        
    }

    
    public class CreateOrderDTO
    {
        [Required]
        public int DoctorId { get; set; }
        [Required]
        public int DrugId { get; set; }
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        
        [MaxLength(100)]
        public string? PrescriptionReference { get; set; }
        
    }

   
    public class UpdateOrderDTO
    {
        [Range(1, int.MaxValue)] 
        public int Quantity { get; set; }
        [Required]
        public string Status { get; set; }

       
        [MaxLength(100)]
        public string? PrescriptionReference { get; set; }
        public DateTime? DateDispensed { get; set; } 
       
    }

    public class ReadOrderDTO
    {
        public int OrderId { get; set; }
        public int DrugId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public string DrugName { get; set; }
        public decimal DrugPrice { get; set; }
        public string DrugManufacturer { get; set; }
    }

    public class UpdateOrderStatusDTO
    {
        [Required]
        public string Status { get; set; }
    }
}
