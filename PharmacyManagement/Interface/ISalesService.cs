using PharmacyManagement.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyManagement.Interface
{
    public interface ISalesService
    {
        Task<IEnumerable<SaleDTO>> GetAllSalesAsync();
        Task<SaleDTO> GetSaleByIdAsync(int id);
        Task<SaleDTO> CreateSaleAsync(CreateSaleDTO dto);
        Task<SaleDTO> UpdateSaleAsync(int id, UpdateSaleDTO dto);
        Task DeleteSaleAsync(int id);
    }
}