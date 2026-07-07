using System.ComponentModel.DataAnnotations;

namespace PharmacyManagement.DTO
{
   
    public class SupplierDTO
    {
        public int SupplierId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

       
       
        public string? PhoneNumber { get; set; }
        
    }

    
    public class CreateSupplierDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        
        [Phone]
        [MaxLength(20)]
        public string? PhoneNumber { get; set; }
       
    }
   
}
