using AutoMapper;
using PharmacyManagement.DTO;
using PharmacyManagement.Interface;
using PharmacyManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyManagement.Services
{
    public class SpecialOrderService : ISpecialOrdersService
    {
        private readonly ISpecialOrderRepository _repository;
        private readonly IMapper _mapper;

        public SpecialOrderService(ISpecialOrderRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<SpecialOrderDTO?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return _mapper.Map<SpecialOrderDTO>(entity);
        }

        public async Task<IEnumerable<SpecialOrderDTO>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SpecialOrderDTO>>(entities);
        }

        public async Task<IEnumerable<SpecialOrderDTO>> GetByDoctorIdAsync(int doctorId)
        {
            var entities = await _repository.GetByDoctorIdAsync(doctorId);
            return _mapper.Map<IEnumerable<SpecialOrderDTO>>(entities);
        }

        public async Task<SpecialOrderDTO> CreateAsync(CreateSpecialOrderDTO dto)
        {
            var model = _mapper.Map<SpecialOrder>(dto);
            model.DateRequested = System.DateTime.UtcNow;
            model.Status = "Pending";

            var created = await _repository.CreateAsync(model);
            return _mapper.Map<SpecialOrderDTO>(created);
        }

        public async Task<bool> UpdateStatusAsync(int id, UpdateSpecialOrderStatusDTO dto)
        {
            return await _repository.UpdateStatusAsync(id, dto.Status, dto.AdminNotes);
        }
    }
}