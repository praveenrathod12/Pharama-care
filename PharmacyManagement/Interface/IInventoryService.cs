using PharmacyManagement.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyManagement.Interface
{
    public interface IInventoryService
    {
        Task<IEnumerable<ReadInventoryDTO>> GetAllInventoryAsync();
        Task<ReadInventoryDTO?> GetInventoryByDrugIdAsync(int drugId);
        Task<ReadInventoryDTO?> GetInventoryByDrugNameAsync(string drugName);
        Task<bool> AddDrugToInventoryAsync(AddInventoryDTO dto);
        Task<bool> UpdateDrugQuantityAsync(string drugName, UpdateInventoryQuantityDTO dto);
    }
}