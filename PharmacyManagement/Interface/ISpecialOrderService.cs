using PharmacyManagement.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyManagement.Interface
{
    public interface ISpecialOrdersService
    {
        Task<SpecialOrderDTO?> GetByIdAsync(int id);
        Task<IEnumerable<SpecialOrderDTO>> GetAllAsync();
        Task<IEnumerable<SpecialOrderDTO>> GetByDoctorIdAsync(int doctorId);
        Task<SpecialOrderDTO> CreateAsync(CreateSpecialOrderDTO dto);
        Task<bool> UpdateStatusAsync(int id, UpdateSpecialOrderStatusDTO dto);
    }
}