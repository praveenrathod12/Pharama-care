using AutoMapper;
using Microsoft.Extensions.Logging;
using PharmacyManagement.DTO;
using PharmacyManagement.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyManagement.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _repo;
        private readonly IDrugsService _drugService;
        private readonly IMapper _mapper;
        private readonly ILogger<InventoryService> _logger;

        public InventoryService(IInventoryRepository repo,IDrugsService drugService, IMapper mapper, ILogger<InventoryService> logger)
        {
            _repo = repo;
             _drugService=drugService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<ReadInventoryDTO>> GetAllInventoryAsync()
        {
            try
            {
                _logger.LogInformation("InventoryService: GetAllInventoryAsync called");
                var data = await _repo.GetAllInventoryAsync();
                _logger.LogInformation($"InventoryService: Found {data?.Count()} inventory items from repository");
                
                if (data == null || !data.Any())
                {
                    _logger.LogInformation("InventoryService: No inventory data found, returning empty list");
                    return new List<ReadInventoryDTO>();
                }
                
                var result = _mapper.Map<IEnumerable<ReadInventoryDTO>>(data);
                _logger.LogInformation($"InventoryService: Mapped to {result?.Count()} DTOs");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "InventoryService: Error in GetAllInventoryAsync");
                throw;
            }
        }

        public async Task<ReadInventoryDTO?> GetInventoryByDrugIdAsync(int drugId)
        {
            try
            {
                _logger.LogInformation($"InventoryService: GetInventoryByDrugIdAsync called for DrugId: {drugId}");
                var data = await _repo.GetInventoryByDrugIdAsync(drugId);
                if (data == null)
                {
                    _logger.LogInformation($"InventoryService: No inventory found for DrugId: {drugId}");
                    return null;
                }
                return _mapper.Map<ReadInventoryDTO>(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InventoryService: Error getting inventory for DrugId: {drugId}");
                throw;
            }
        }

        public async Task<ReadInventoryDTO?> GetInventoryByDrugNameAsync(string drugName)
        {
            try
            {
                _logger.LogInformation($"InventoryService: GetInventoryByDrugNameAsync called for DrugName: {drugName}");
                var data = await _repo.GetInventoryByDrugNameAsync(drugName);
                if (data == null)
                {
                    _logger.LogInformation($"InventoryService: No inventory found for DrugName: {drugName}");
                    return null;
                }
                return _mapper.Map<ReadInventoryDTO>(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"InventoryService: Error getting inventory for DrugName: {drugName}");
                throw;
            }
        }

        public async Task<bool> AddDrugToInventoryAsync(AddInventoryDTO dto)
        {
            _logger.LogInformation("InventoryService: Adding inventory for drug {DrugName} with price {Price}", dto.DrugName, dto.Price);
            
            // Add drug and inventory through repository
            var result = await _repo.AddDrugToInventoryAsync(dto.DrugName, dto.Manufacturer, dto.Price, dto.SupplierId, dto.Quantity);
            
            // Ensure drug price is updated through DrugService as well
            var drug = await _drugService.GetByNameAsync(dto.DrugName);
            if (drug != null)
            {
                _logger.LogInformation("InventoryService: Updating drug {DrugId} price to {Price} through DrugService", drug.DrugId, dto.Price);
                await _drugService.UpdateDrugPriceAsync(drug.DrugId, dto.Price);
                await _drugService.UpdateDrugStockAsync(drug.DrugId);
            }
            
            return result;
        }

        public async Task<bool> UpdateDrugQuantityAsync(string drugName, UpdateInventoryQuantityDTO dto)
        {
            _logger.LogInformation("Service: Updating quantity for drug {DrugName}", drugName);
            var result = await _repo.UpdateDrugQuantityAsync(drugName, dto.NewQuantity);
            var drug = await _drugService.GetByNameAsync(drugName);
            if (drug != null)
            {
                await _drugService.UpdateDrugStockAsync(drug.DrugId);
            }
            return result;
        }
    }
}
