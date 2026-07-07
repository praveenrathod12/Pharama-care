using PharmacyManagement.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyManagement.Interface
{
    public interface ISupplierService
    {
        Task<IEnumerable<SupplierDTO>> GetAllSuppliersAsync();
        Task<SupplierDTO> AddSupplierAsync(CreateSupplierDTO supplierDto);
        Task<SupplierDTO?> GetSupplierByIdAsync(int id);
        Task<DeliveryResult> ProcessDeliveryAsync(int supplierId, SupplierDeliveryDTO deliveryDto);
    }
}