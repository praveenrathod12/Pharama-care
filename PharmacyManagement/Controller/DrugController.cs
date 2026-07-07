using Microsoft.AspNetCore.Mvc;
using PharmacyManagement.DTO;
using PharmacyManagement.Services;
using PharmacyManagement.Models;
using PharmacyManagement.Interface;
using Microsoft.AspNetCore.Authorization;

namespace PharmacyManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DrugsController : ControllerBase
    {
        private readonly IDrugsService _service;
        public DrugsController(IDrugsService service)
        {
            _service = service;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllDrugs()
        {
            try
            {
                Console.WriteLine("GetAllDrugs: Starting to fetch all drugs");
                var drugs = await _service.GetAllDrugsAsync();
                Console.WriteLine($"GetAllDrugs: Found {drugs?.Count()} drugs");
                return Ok(drugs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAllDrugs: Error - {ex.Message}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpGet("simple")]
        public async Task<IActionResult> GetDrugsSimpleView()
        {
            try
            {
                Console.WriteLine("GetDrugsSimpleView: Starting to fetch simple drug view");
                var drugs = await _service.GetAllDrugsAsync();
                Console.WriteLine($"GetDrugsSimpleView: Found {drugs?.Count()} drugs");
                var simpleDrugs = drugs.Select(d => new DrugViewDTO 
                { 
                    DrugId = d.DrugId, 
                    Name = d.Name, 
                    Price = d.Price 
                });
                return Ok(simpleDrugs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetDrugsSimpleView: Error - {ex.Message}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDrugById(int id)
        {
            var drug = await _service.GetDrugByIdAsync(id);
            if (drug == null)
            {
                return NotFound($"Drug with ID:{id} not found");
            }
            return Ok(drug);
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddDrug([FromBody] CreateDrugDTO createDrugdto)
        {
            try
            {
                Console.WriteLine($"Controller AddDrug: Received request for Name: '{createDrugdto.Name}', Manufacturer: '{createDrugdto.Manufacturer}', Price: {createDrugdto.Price}, Quantity: {createDrugdto.Quantity}");
                var added = await _service.AddDrugAsync(createDrugdto);
                Console.WriteLine($"Controller AddDrug: Successfully processed. Returned DrugId: {added.DrugId}, Price: {added.Price}, Stock: {added.Stock}");
                return CreatedAtAction(nameof(GetDrugById), new { id = added.DrugId }, added);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Controller AddDrug: Error - {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("check-duplicate/{name}/{manufacturer}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> CheckDuplicate(string name, string manufacturer)
        {
            var existing = await _service.GetByNameAndManufacturerAsync(name, manufacturer);
            return Ok(new { exists = existing != null, drug = existing });
        }

        [HttpPost("{id}/add-stock")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> AddStock(int id, [FromBody] AddStockDTO addStockDto)
        {
            var result = await _service.AddStockAsync(id, addStockDto);
            if (!result)
            {
                return NotFound($"Drug with Id:{id} not found");
            }
            return Ok($"Stock added successfully for drug {id}");
        }

        [HttpPost("{id}/reduce-stock")]
        [Authorize(Roles ="Doctor,Admin")]
        public async Task<IActionResult> ReduceStock(int id, [FromBody] ReduceStockDTO reduceStockDto)
        {
            var result = await _service.ReduceStockAsync(id, reduceStockDto);
            if (!result)
            {
                return BadRequest($"Insufficient stock or drug not found");
            }
            return Ok($"Stock reduced successfully for drug {id}");
        }
        [HttpPut("{id}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> UpdateDrug(int id, [FromBody] UpdateDrugDTO updateDrugDto)
        {
            var updated = await _service.UpdateDrugAsync(id, updateDrugDto);
            if (updated == null)
            {
                return NotFound($"Drug with Id:{id} not found");
            }
            return Ok(updated);
        }

        [HttpGet("from-inventory")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDrugsFromInventory()
        {
            try
            {
                Console.WriteLine("GetDrugsFromInventory: Starting to fetch drugs from inventory");
                var drugs = await _service.GetDrugsFromInventoryAsync();
                Console.WriteLine($"GetDrugsFromInventory: Found {drugs?.Count()} drugs");
                return Ok(drugs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetDrugsFromInventory: Error - {ex.Message}");
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        [HttpGet("test")]
        [AllowAnonymous]
        public IActionResult TestEndpoint()
        {
            return Ok(new { message = "Drugs controller is working", timestamp = DateTime.Now });
        }
        
        [HttpPut("{id}/price")]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateDrugPrice(int id, [FromBody] decimal newPrice)
        {
            try
            {
                var drug = await _service.GetDrugByIdAsync(id);
                if (drug == null)
                {
                    return NotFound($"Drug with ID {id} not found");
                }
                
                var updateDto = new UpdateDrugDTO
                {
                    Name = drug.Name,
                    Manufacturer = drug.Manufacturer,
                    Price = newPrice,
                    StorageInstructions = drug.StorageInstructions,
                    IsPrescriptionRequired = drug.IsPrescriptionRequired
                };
                
                var updated = await _service.UpdateDrugAsync(id, updateDto);
                return Ok(new { message = $"Drug price updated to {newPrice:C}", drug = updated });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("synchronize-stocks")]
        [AllowAnonymous]
        public async Task<IActionResult> SynchronizeStocks()
        {
            try
            {
                Console.WriteLine("SynchronizeStocks: Starting stock synchronization");
                await _service.SynchronizeAllStocksAsync();
                Console.WriteLine("SynchronizeStocks: Stock synchronization completed");
                return Ok(new { message = "All drug stocks synchronized successfully" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SynchronizeStocks: Error - {ex.Message}");
                return StatusCode(500, new { error = "Failed to synchronize stocks", details = ex.Message });
            }
        }

        [HttpPost("{id}/test-reduce/{quantity}")]
        [AllowAnonymous]
        public async Task<IActionResult> TestReduceStock(int id, int quantity)
        {
            try
            {
                Console.WriteLine($"TestReduceStock: Testing reduction for Drug {id}, Quantity {quantity}");
                var beforeDrug = await _service.GetDrugByIdAsync(id);
                Console.WriteLine($"TestReduceStock: Before - Stock: {beforeDrug?.Stock}");
                
                var result = await _service.ReduceStockAsync(id, new ReduceStockDTO { Quantity = quantity });
                
                var afterDrug = await _service.GetDrugByIdAsync(id);
                Console.WriteLine($"TestReduceStock: After - Stock: {afterDrug?.Stock}");
                
                return Ok(new { 
                    success = result, 
                    beforeStock = beforeDrug?.Stock, 
                    afterStock = afterDrug?.Stock,
                    reduced = (beforeDrug?.Stock ?? 0) - (afterDrug?.Stock ?? 0)
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TestReduceStock: Error - {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

    }
}

