using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PharmacyManagement.DTO;
using PharmacyManagement.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyManagement.Controllers
{
    [Route("api/inventory")]
    [ApiController]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly IDrugsService _drugsService;
        private readonly ILogger<InventoryController> _logger;

        public InventoryController(IDrugsService drugsService, ILogger<InventoryController> logger)
        {
            _drugsService = drugsService;
            _logger = logger;
        }

        [HttpGet("view")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllInventory()
        {
            try
            {
                _logger.LogInformation("GetAllInventory: Fetching all drugs from drugs service");
                var drugs = await _drugsService.GetAllDrugsAsync();
                _logger.LogInformation($"GetAllInventory: Found {drugs?.Count()} drugs");
                return Ok(drugs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllInventory: Error occurred - {Error}", ex.Message);
                return StatusCode(500, new { error = "Failed to load inventory", details = ex.Message });
            }
        }

        [HttpGet("byId/{drugId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int drugId)
        {
            try
            {
                var drug = await _drugsService.GetDrugByIdAsync(drugId);
                return drug == null ? 
                    NotFound(new { message = $"Drug not found for ID: {drugId}" }) : 
                    Ok(drug);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting drug by ID: {DrugId}", drugId);
                return StatusCode(500, new { error = "Failed to get drug", message = ex.Message });
            }
        }

        [HttpGet("byName/{drugName}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByName(string drugName)
        {
            try
            {
                var drug = await _drugsService.GetByNameAsync(drugName);
                return drug == null ? 
                    NotFound(new { message = $"Drug not found for Name: {drugName}" }) : 
                    Ok(new {
                        DrugId = drug.DrugId,
                        Name = drug.Name,
                        Price = drug.Price,
                        Manufacturer = drug.Manufacturer,
                        Stock = drug.Stock,
                        StorageInstructions = drug.StorageInstructions,
                        IsPrescriptionRequired = drug.IsPrescriptionRequired
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting drug by name: {DrugName}", drugName);
                return StatusCode(500, new { error = "Failed to get drug", message = ex.Message });
            }
        }

        [HttpPost("add")]
        [AllowAnonymous]
        public async Task<IActionResult> AddInventory([FromBody] CreateDrugDTO dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                _logger.LogInformation("Adding drug: {DrugName}, Manufacturer: {Manufacturer}", dto.Name, dto.Manufacturer);
                var result = await _drugsService.AddDrugAsync(dto);
                return Ok(new { Message = $"Drug {dto.Name} added successfully.", Drug = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding drug: {DrugName}", dto.Name);
                return StatusCode(500, new { error = "Failed to add drug", message = ex.Message });
            }
        }

        [HttpPut("update/{drugId}")]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateStock(int drugId, [FromBody] AddStockDTO dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                _logger.LogInformation("Adding stock for drug ID: {DrugId}, Quantity: {Quantity}", drugId, dto.Quantity);
                var result = await _drugsService.AddStockAsync(drugId, dto);
                if (!result)
                {
                    return NotFound(new { error = $"Drug with ID {drugId} not found" });
                }
                return Ok(new { Message = $"Stock added successfully for drug {drugId}." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock for drug ID: {DrugId}", drugId);
                return StatusCode(500, new { error = "Failed to update stock", message = ex.Message });
            }
        }

        [HttpGet("test")]
        [AllowAnonymous]
        public IActionResult TestEndpoint()
        {
            return Ok(new { message = "Inventory controller is working", timestamp = DateTime.Now });
        }

        [HttpGet("debug")]
        [AllowAnonymous]
        public async Task<IActionResult> DebugInventory()
        {
            try
            {
                _logger.LogInformation("Debug: Testing drugs service");
                var result = await _drugsService.GetAllDrugsAsync();
                return Ok(new { 
                    message = "Debug successful", 
                    count = result?.Count() ?? 0,
                    data = result?.Take(3)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Debug: Error in drugs service");
                return StatusCode(500, new { error = ex.Message, stackTrace = ex.StackTrace });
            }
        }


    }
}
