using AutoMapper;
using PharmacyManagement.DTO;
using PharmacyManagement.Interface;
using PharmacyManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PharmacyManagement.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _repository;
        private readonly IDrugRepository _drugRepository;
        private readonly IMapper _mapper;

        public SupplierService(ISupplierRepository repository, IDrugRepository drugRepository, IMapper mapper)
        {
            _repository = repository;
            _drugRepository = drugRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SupplierDTO>> GetAllSuppliersAsync()
        {
            var suppliers = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SupplierDTO>>(suppliers);
        }

        public async Task<SupplierDTO> AddSupplierAsync(CreateSupplierDTO supplierDto)
        {
            if (await _repository.EmailExistsAsync(supplierDto.Email))
                throw new InvalidOperationException($"Supplier with email '{supplierDto.Email}' already exists.");

            var supplier = _mapper.Map<Supplier>(supplierDto);
            var addedSupplier = await _repository.AddAsync(supplier);

            return _mapper.Map<SupplierDTO>(addedSupplier);
        }

        public async Task<SupplierDTO?> GetSupplierByIdAsync(int id)
        {
            var supplier = await _repository.GetByIdAsync(id);
            return supplier == null ? null : _mapper.Map<SupplierDTO>(supplier);
        }

        public async Task<DeliveryResult> ProcessDeliveryAsync(int supplierId, SupplierDeliveryDTO deliveryDto)
        {
            var result = new DeliveryResult();
            
            // Verify supplier exists
            var supplier = await _repository.GetByIdAsync(supplierId);
            if (supplier == null)
            {
                result.Success = false;
                result.Message = "Supplier not found";
                return result;
            }

            try
            {
                foreach (var drugItem in deliveryDto.Drugs)
                {
                    // Check if drug exists, if not create it
                    var existingDrug = await _drugRepository.GetByIdAsync(drugItem.DrugId);
                    if (existingDrug == null)
                    {
                        // Create new drug
                        var newDrug = new Drug
                        {
                            Name = drugItem.DrugName,
                            Manufacturer = supplier.Name,
                            Price = drugItem.Price,
                            Stock = 0
                        };
                        existingDrug = await _drugRepository.AddAsync(newDrug);
                        drugItem.DrugId = existingDrug.DrugId;
                    }

                    // Add stock to inventory
                    var stockAdded = await _drugRepository.AddStockAsync(
                        drugItem.DrugId, 
                        drugItem.Quantity, 
                        drugItem.ExpiryDate, 
                        supplierId
                    );

                    if (stockAdded)
                    {
                        result.UpdatedDrugs.Add($"{drugItem.DrugName}: +{drugItem.Quantity} units");
                    }
                }

                result.Success = true;
                result.Message = $"Successfully processed delivery from {supplier.Name}";
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Error processing delivery: {ex.Message}";
            }

            return result;
        }
    }
}
