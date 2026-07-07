using System;
using System.ComponentModel.DataAnnotations;

namespace PharmacyManagement.DTO
{
    /// <summary>
    /// DTO for reading Special Order data.
    /// </summary>
    public class SpecialOrderDTO
    {
        public int RequestId { get; set; }
        public DateTime DateRequested { get; set; }
        public string DrugName { get; set; }
        public string? Manufacturer { get; set; }
        public string Reason { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }
        public string? AdminNotes { get; set; }
        public DateTime? DateResolved { get; set; }
        public int DoctorId { get; set; }
        // Add DoctorName if needed, requires joining or mapping logic
        // public string DoctorName { get; set; }
    }

    /// <summary>
    /// DTO for creating a new Special Order.
    /// </summary>
    public class CreateSpecialOrderDTO
    {
        [Required(ErrorMessage = "Drug Name is required.")]
        [MaxLength(150, ErrorMessage = "Drug Name cannot exceed 150 characters.")]
        public string DrugName { get; set; }

        [MaxLength(100, ErrorMessage = "Manufacturer cannot exceed 100 characters.")]
        public string? Manufacturer { get; set; }

        [Required(ErrorMessage = "Reason for the special order is required.")]
        public string Reason { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Doctor ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Doctor ID.")]
        public int DoctorId { get; set; } // ID of the doctor making the request
    }

    /// <summary>
    /// DTO for updating the status of a Special Order (used by Admin).
    /// </summary>
    public class UpdateSpecialOrderStatusDTO
    {
        [Required(ErrorMessage = "Status is required.")]
        [MaxLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        // Consider using an Enum for Status and validating against it
        public string Status { get; set; } // e.g., "Approved", "Rejected", "Ordered"

        public string? AdminNotes { get; set; } // Optional notes from the admin
    }

    /// <summary>
    /// DTO for admin actions on special orders.
    /// </summary>
    public class AdminActionDTO
    {
        public string? Notes { get; set; } // Admin notes for the action
    }
}
