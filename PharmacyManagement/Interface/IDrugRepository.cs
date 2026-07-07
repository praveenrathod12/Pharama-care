using PharmacyManagement.Models;
namespace PharmacyManagement.Interface
{
    public interface IDrugRepository
    {
        Task<IEnumerable<Drug>> GetAllAsync();
        Task<Drug?> GetByIdAsync(int id);
        Task<Drug> AddAsync(Drug drug);
        Task<Drug?> UpdateAsync(Drug drug);
        Task UpdateDrugstockAsync(int drugId);
        Task<Drug?> GetByNameAsync(string name);
        Task<Drug?> GetByNameAndManufacturerAsync(string name, string manufacturer);
        Task<IEnumerable<Drug>> GetDrugsFromInventoryAsync();
        Task<Drug> AddDrugToInventoryDirectAsync(string name, string manufacturer, decimal price, int quantity, DateTime expiryDate, int supplierId, string storageInstructions, bool isPrescriptionRequired);
        Task<bool> AddStockAsync(int drugId, int quantity, DateTime expiryDate, int supplierId);
        Task<bool> ReduceStockAsync(int drugId, int quantity);
        Task SynchronizeAllStocksAsync();
    }
}
