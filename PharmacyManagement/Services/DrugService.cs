using AutoMapper;
using PharmacyManagement.DTO;
using PharmacyManagement.Interface;
using PharmacyManagement.Models;
using PharmacyManagement.Repository;
namespace PharmacyManagement.Services
{
    public class DrugService : IDrugsService
    {
        private readonly IDrugRepository _repo;
        private readonly IMapper _mapper;
        public DrugService(IDrugRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<DrugDTO>> GetAllDrugsAsync()
        {
            Console.WriteLine("DrugService: GetAllDrugsAsync called - fetching fresh data");
            var drugs = await _repo.GetAllAsync();
            Console.WriteLine($"DrugService: Found {drugs?.Count()} drugs from repository");
            
            // Log stock values for debugging
            foreach (var drug in drugs.Take(3))
            {
                Console.WriteLine($"DrugService: Drug {drug.DrugId} ({drug.Name}) - Stock: {drug.Stock}");
            }
            
            var result = _mapper.Map<IEnumerable<DrugDTO>>(drugs);
            Console.WriteLine($"DrugService: Mapped to {result?.Count()} DTOs");
            return result;
        }
        public async Task<DrugDTO?> GetDrugByIdAsync(int id)
        {
            var drug = await _repo.GetByIdAsync(id);
            return drug == null ? null : _mapper.Map<DrugDTO>(drug);
        }
        public async Task<DrugDTO> AddDrugAsync(CreateDrugDTO createDrugDto)
        {
            Console.WriteLine($"DrugService.AddDrugAsync: ENTRY - Name: '{createDrugDto.Name.Trim()}', Manufacturer: '{createDrugDto.Manufacturer.Trim()}', Price: {createDrugDto.Price}, Quantity: {createDrugDto.Quantity}");
            
            // Use the repository method that properly handles both drugs and inventory
            var resultDrug = await _repo.AddDrugToInventoryDirectAsync(
                createDrugDto.Name.Trim(), 
                createDrugDto.Manufacturer.Trim(),
                createDrugDto.Price,
                createDrugDto.Quantity, 
                createDrugDto.ExpiryDate, 
                createDrugDto.SupplierId,
                createDrugDto.StorageInstructions ?? "Store in cool, dry place",
                createDrugDto.IsPrescriptionRequired
            );
            
            Console.WriteLine($"DrugService.AddDrugAsync: REPOSITORY RESULT - ID: {resultDrug.DrugId}, Price: {resultDrug.Price}, Stock: {resultDrug.Stock}");
            
            var mappedResult = _mapper.Map<DrugDTO>(resultDrug);
            Console.WriteLine($"DrugService.AddDrugAsync: MAPPED DTO - ID: {mappedResult.DrugId}, Price: {mappedResult.Price}, Stock: {mappedResult.Stock}");
            
            return mappedResult;
        }
        public async Task<DrugDTO?> UpdateDrugAsync(int id, UpdateDrugDTO updateDrugDto)
        {
            Console.WriteLine($"DrugService.UpdateDrugAsync: Updating drug {id} with price {updateDrugDto.Price}");
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
            {
                Console.WriteLine($"DrugService.UpdateDrugAsync: Drug {id} not found");
                return null;
            }
            
            Console.WriteLine($"DrugService.UpdateDrugAsync: Before update - Price: {existing.Price}");
            _mapper.Map(updateDrugDto, existing);
            Console.WriteLine($"DrugService.UpdateDrugAsync: After mapping - Price: {existing.Price}");
            
            var updated = await _repo.UpdateAsync(existing);
            Console.WriteLine($"DrugService.UpdateDrugAsync: After save - Price: {updated?.Price}");
            return _mapper.Map<DrugDTO>(updated);
        }
        public async Task UpdateDrugStockAsync(int drugId)
        {
            await _repo.UpdateDrugstockAsync(drugId);
        }
        
        public async Task<Drug?> GetByNameAsync(string name)
        {
            return await _repo.GetByNameAsync(name);
        }

        public async Task<Drug?> GetByNameAndManufacturerAsync(string name, string manufacturer)
        {
            return await _repo.GetByNameAndManufacturerAsync(name, manufacturer);
        }

        public async Task<IEnumerable<DrugDTO>> GetDrugsFromInventoryAsync()
        {
            Console.WriteLine("DrugService: GetDrugsFromInventoryAsync called");
            var drugs = await _repo.GetDrugsFromInventoryAsync();
            Console.WriteLine($"DrugService: Found {drugs?.Count()} drugs from inventory");
            
            var result = _mapper.Map<IEnumerable<DrugDTO>>(drugs);
            Console.WriteLine($"DrugService: Mapped to {result?.Count()} DTOs");
            return result;
        }
        


        public async Task<bool> AddStockAsync(int drugId, AddStockDTO addStockDto)
        {
            return await _repo.AddStockAsync(drugId, addStockDto.Quantity, addStockDto.ExpiryDate, addStockDto.SupplierId);
        }

        public async Task<bool> ReduceStockAsync(int drugId, ReduceStockDTO reduceStockDto)
        {
            Console.WriteLine($"DrugService.ReduceStockAsync: Called for DrugId {drugId}, Quantity {reduceStockDto.Quantity}");
            var result = await _repo.ReduceStockAsync(drugId, reduceStockDto.Quantity);
            Console.WriteLine($"DrugService.ReduceStockAsync: Repository returned {result}");
            return result;
        }
        
        public async Task<bool> UpdateDrugPriceAsync(int drugId, decimal newPrice)
        {
            Console.WriteLine($"DrugService.UpdateDrugPriceAsync: Updating drug {drugId} price to {newPrice}");
            var drug = await _repo.GetByIdAsync(drugId);
            if (drug == null)
            {
                Console.WriteLine($"DrugService.UpdateDrugPriceAsync: Drug {drugId} not found");
                return false;
            }
            
            drug.Price = newPrice;
            var updatedDrug = await _repo.UpdateAsync(drug);
            Console.WriteLine($"DrugService.UpdateDrugPriceAsync: Drug {drugId} price updated to {updatedDrug?.Price}");
            return updatedDrug != null;
        }

        public async Task SynchronizeAllStocksAsync()
        {
            await _repo.SynchronizeAllStocksAsync();
        }
    }
}