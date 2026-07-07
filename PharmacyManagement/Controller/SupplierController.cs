using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyManagement.DTO;
using PharmacyManagement.Interface;
using System.Threading.Tasks;

namespace PharmacyManagement.Controllers
{
    [Route("api/suppliers")]
    [ApiController]
    [Authorize]
    public class SupplierController : ControllerBase
    {
        private readonly ISupplierService _supplierService;

        public SupplierController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetSuppliers()
        {
            var suppliers = await _supplierService.GetAllSuppliersAsync();
            return Ok(suppliers);
        }

        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddSupplier([FromBody] CreateSupplierDTO supplierDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdSupplier = await _supplierService.AddSupplierAsync(supplierDto);
            return CreatedAtAction(nameof(GetSuppliers), new { id = createdSupplier.SupplierId }, createdSupplier);
        }

        [HttpPost("{supplierId}/delivery")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProcessSupplierDelivery(int supplierId, [FromBody] SupplierDeliveryDTO deliveryDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _supplierService.ProcessDeliveryAsync(supplierId, deliveryDto);
            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            return Ok(new { Message = "Delivery processed successfully", UpdatedDrugs = result.UpdatedDrugs });
        }

        [HttpGet("{id}")] 
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> GetSupplierById(int id)
        {
            var supplier = await _supplierService.GetSupplierByIdAsync(id);
            if (supplier == null)
            {
                return NotFound($"Supplier with ID {id} not found");
            }
            return Ok(supplier);
        }
    }
}
    