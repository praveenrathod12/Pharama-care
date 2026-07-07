using PharmacyManagement.Models;
using PharmacyManagement.DTO;
namespace PharmacyManagement.Interface
{
    public interface IDrugsService
    {
        Task<IEnumerable<DrugDTO>> GetAllDrugsAsync();
        Task<DrugDTO?> GetDrugByIdAsync(int id);
        Task<DrugDTO> AddDrugAsync(CreateDrugDTO createdrugDto);
        Task<DrugDTO?> UpdateDrugAsync(int id, UpdateDrugDTO updatedrugdto);
        Task UpdateDrugStockAsync(int drugId);
        Task<Drug?> GetByNameAsync(string name);
        Task<Drug?> GetByNameAndManufacturerAsync(string name, string manufacturer);
        Task<IEnumerable<DrugDTO>> GetDrugsFromInventoryAsync();
        Task<bool> AddStockAsync(int drugId, AddStockDTO addStockDto);
        Task<bool> ReduceStockAsync(int drugId, ReduceStockDTO reduceStockDto);
        Task<bool> UpdateDrugPriceAsync(int drugId, decimal newPrice);
        Task SynchronizeAllStocksAsync();
    }
}