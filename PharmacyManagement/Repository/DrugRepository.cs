using Microsoft.EntityFrameworkCore;
using PharmacyManagement.Data;
using PharmacyManagement.Interface;
using PharmacyManagement.Models;
namespace PharmacyManagement.Repository
{
    public class DrugRepository : IDrugRepository
    {
        private readonly ApplicationDbContext _context;
        public DrugRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async  Task<IEnumerable<Drug>> GetAllAsync()
        {
            Console.WriteLine("DrugRepository: GetAllAsync called - fetching fresh data from database");
            var drugs = await _context.Drugs.AsNoTracking().ToListAsync();
            Console.WriteLine($"DrugRepository: Retrieved {drugs.Count} drugs from database");
            
            foreach (var drug in drugs.Take(3)) // Log first 3 drugs
            {
                Console.WriteLine($"Drug: ID={drug.DrugId}, Name={drug.Name}, Price={drug.Price}, Stock={drug.Stock}");
            }
            return drugs;
        }
        

        public async Task<Drug?> GetByIdAsync(int id)
        {
            return await _context.Drugs.FindAsync(id);
        }
        public async Task<Drug?> GetByNameAsync(string name)
        {
            return await _context.Drugs.FirstOrDefaultAsync(d => d.Name.ToLower() == name.ToLower());
        }

        public async Task<Drug?> GetByNameAndManufacturerAsync(string name, string manufacturer)
        {
            Console.WriteLine($"GetByNameAndManufacturerAsync: Searching for Name: '{name}', Manufacturer: '{manufacturer}'");
            
            var result = await _context.Drugs.FirstOrDefaultAsync(d => 
                d.Name.ToLower().Trim() == name.ToLower().Trim() && 
                d.Manufacturer.ToLower().Trim() == manufacturer.ToLower().Trim());
                
            Console.WriteLine($"GetByNameAndManufacturerAsync: Found existing drug: {result != null}");
            if (result != null)
            {
                Console.WriteLine($"GetByNameAndManufacturerAsync: Existing drug ID: {result.DrugId}, Name: {result.Name}");
            }
            
            return result;
        }
        public async Task<Drug> AddAsync(Drug drug)
        {
            Console.WriteLine($"AddAsync: Adding new drug - Name: '{drug.Name}', Manufacturer: '{drug.Manufacturer}'");
            
            // Double-check for duplicates before adding
            var existing = await GetByNameAndManufacturerAsync(drug.Name, drug.Manufacturer);
            if (existing != null)
            {
                Console.WriteLine($"AddAsync: Duplicate found! Existing drug ID: {existing.DrugId}");
                throw new InvalidOperationException($"Drug '{drug.Name}' by '{drug.Manufacturer}' already exists with ID {existing.DrugId}");
            }
            
            _context.Drugs.Add(drug);
            var changes = await _context.SaveChangesAsync();
            Console.WriteLine($"AddAsync: Drug added successfully with ID: {drug.DrugId}. Changes: {changes}");
            return drug;
        }
        public async Task<Drug?> UpdateAsync(Drug drug)
        {
            Console.WriteLine($"UpdateAsync: Updating drug {drug.DrugId} with price {drug.Price}");
            _context.Drugs.Update(drug);
            var changes = await _context.SaveChangesAsync();
            Console.WriteLine($"UpdateAsync: Changes saved: {changes}");
            
            // Verify the update
            var updated = await _context.Drugs.AsNoTracking().FirstOrDefaultAsync(d => d.DrugId == drug.DrugId);
            Console.WriteLine($"UpdateAsync: Verified price after update: {updated?.Price}");
            return updated;
        }
        public async Task UpdateDrugstockAsync(int drugId)
        {
            Console.WriteLine($"UpdateDrugstockAsync: Calculating stock for DrugId: {drugId}");
            
            try
            {
                var totalQuantity = await _context.Inventory
                    .Where(i => i.DrugId == drugId && i.Quantity > 0)
                    .SumAsync(i => i.Quantity);
                    
                Console.WriteLine($"UpdateDrugstockAsync: Total quantity from inventory: {totalQuantity}");
                
                var drug = await _context.Drugs.FindAsync(drugId);
                if (drug != null)
                {
                    Console.WriteLine($"UpdateDrugstockAsync: Old stock: {drug.Stock}, New stock: {totalQuantity}");
                    drug.Stock = totalQuantity;
                    
                    _context.Drugs.Update(drug);
                    var changes = await _context.SaveChangesAsync();
                    Console.WriteLine($"UpdateDrugstockAsync: Stock updated successfully. Changes saved: {changes}");
                }
                else
                {
                    Console.WriteLine($"UpdateDrugstockAsync: Drug with ID {drugId} not found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateDrugstockAsync: Error updating stock for drug {drugId}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> AddStockAsync(int drugId, int quantity, DateTime expiryDate, int supplierId)
        {
            Console.WriteLine($"AddStockAsync: DrugId: {drugId}, Quantity: {quantity}, SupplierId: {supplierId}");
            
            try
            {
                var drug = await _context.Drugs.FindAsync(drugId);
                if (drug == null) 
                {
                    Console.WriteLine($"AddStockAsync: Drug with ID {drugId} not found");
                    return false;
                }

                Console.WriteLine($"AddStockAsync: Found drug: {drug.Name}, Current Stock: {drug.Stock}");

                // Add to inventory
                var inventory = new Inventory
                {
                    DrugId = drugId,
                    Quantity = quantity,
                    SupplierId = supplierId,
                    LastRestockDate = DateTime.Now
                };

                _context.Inventory.Add(inventory);
                var inventoryChanges = await _context.SaveChangesAsync();
                Console.WriteLine($"AddStockAsync: Added inventory record with quantity: {quantity}. Changes: {inventoryChanges}");

                // Update drug stock
                await UpdateDrugstockAsync(drugId);
                
                // Verify stock was updated
                var updatedDrug = await _context.Drugs.AsNoTracking().FirstOrDefaultAsync(d => d.DrugId == drugId);
                Console.WriteLine($"AddStockAsync: Final drug stock: {updatedDrug?.Stock}");
                
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AddStockAsync: Error adding stock for drug {drugId}: {ex.Message}");
                Console.WriteLine($"AddStockAsync: Exception details: {ex}");
                return false;
            }
        }

        public async Task<bool> ReduceStockAsync(int drugId, int quantity)
        {
            Console.WriteLine($"ReduceStockAsync: DrugId: {drugId}, Quantity to reduce: {quantity}");
            
            var drug = await _context.Drugs.FirstOrDefaultAsync(d => d.DrugId == drugId);
            if (drug == null)
            {
                Console.WriteLine($"ReduceStockAsync: Drug {drugId} not found");
                return false;
            }

            Console.WriteLine($"ReduceStockAsync: BEFORE - Drug stock: {drug.Stock}");
            
            if (drug.Stock < quantity)
            {
                Console.WriteLine($"ReduceStockAsync: Insufficient stock. Available: {drug.Stock}, Requested: {quantity}");
                return false;
            }

            // Reduce stock
            drug.Stock = drug.Stock - quantity;
            Console.WriteLine($"ReduceStockAsync: AFTER calculation - New stock: {drug.Stock}");
            
            _context.Drugs.Update(drug);
            var changes = await _context.SaveChangesAsync();
            Console.WriteLine($"ReduceStockAsync: Database changes saved: {changes}");
            
            // Verify the update
            var verifyDrug = await _context.Drugs.AsNoTracking().FirstOrDefaultAsync(d => d.DrugId == drugId);
            Console.WriteLine($"ReduceStockAsync: VERIFIED - Final stock in DB: {verifyDrug?.Stock}");
            
            return changes > 0;
        }

        public async Task<IEnumerable<Drug>> GetDrugsFromInventoryAsync()
        {
            Console.WriteLine("DrugRepository: GetDrugsFromInventoryAsync called");
            
            var drugsWithInventory = await _context.Inventory
                .Include(i => i.Drug)
                .GroupBy(i => i.DrugId)
                .Select(g => new 
                {
                    Drug = g.First().Drug,
                    TotalStock = g.Sum(i => i.Quantity)
                })
                .ToListAsync();

            Console.WriteLine($"DrugRepository: Found {drugsWithInventory.Count} drugs with inventory");

            var result = drugsWithInventory.Select(d => new Drug
            {
                DrugId = d.Drug.DrugId,
                Name = d.Drug.Name,
                Manufacturer = d.Drug.Manufacturer,
                Price = d.Drug.Price,
                Stock = d.TotalStock,
                StorageInstructions = d.Drug.StorageInstructions,
                IsPrescriptionRequired = d.Drug.IsPrescriptionRequired
            }).ToList();

            Console.WriteLine($"DrugRepository: Returning {result.Count} drugs with calculated stock and proper prices");
            return result;
        }

        public async Task<Drug> AddDrugToInventoryDirectAsync(string name, string manufacturer, decimal price, int quantity, DateTime expiryDate, int supplierId, string storageInstructions, bool isPrescriptionRequired)
        {
            Console.WriteLine($"AddDrugToInventoryDirectAsync: Name: {name}, Manufacturer: {manufacturer}, Price: {price}, Quantity: {quantity}, SupplierId: {supplierId}");
            
            // Validate supplier exists
            var supplierExists = await _context.Suppliers.AnyAsync(s => s.SupplierId == supplierId);
            if (!supplierExists)
            {
                throw new ArgumentException($"Supplier with ID {supplierId} not found");
            }
            
            // Check if drug exists in drugs table
            var existingDrug = await GetByNameAndManufacturerAsync(name, manufacturer);
            bool isNewDrug = existingDrug == null;
            
            if (isNewDrug)
            {
                // Create new drug with the entered quantity
                existingDrug = new Drug
                {
                    Name = name,
                    Manufacturer = manufacturer,
                    Price = price,
                    Stock = quantity, // Set to entered quantity for new drug
                    StorageInstructions = storageInstructions,
                    IsPrescriptionRequired = isPrescriptionRequired
                };
                
                _context.Drugs.Add(existingDrug);
                await _context.SaveChangesAsync();
                Console.WriteLine($"AddDrugToInventoryDirectAsync: Created new drug with ID: {existingDrug.DrugId}, Stock: {quantity}");
            }
            else
            {
                // For existing drug, add to current stock
                Console.WriteLine($"AddDrugToInventoryDirectAsync: Existing drug found. Current stock: {existingDrug.Stock}");
                existingDrug.Price = price;
                existingDrug.StorageInstructions = storageInstructions;
                existingDrug.IsPrescriptionRequired = isPrescriptionRequired;
                existingDrug.Stock += quantity; // Add new quantity to existing stock
                _context.Drugs.Update(existingDrug);
                await _context.SaveChangesAsync();
                Console.WriteLine($"AddDrugToInventoryDirectAsync: Updated existing drug. New stock: {existingDrug.Stock}");
            }
            
            // Add to inventory with same quantity
            var inventory = new Inventory
            {
                DrugId = existingDrug.DrugId,
                Quantity = quantity,
                SupplierId = supplierId,
                LastRestockDate = DateTime.Now
            };
            
            _context.Inventory.Add(inventory);
            await _context.SaveChangesAsync();
            Console.WriteLine($"AddDrugToInventoryDirectAsync: Added inventory record with quantity: {quantity}");
            
            // Return the drug (no recalculation needed as we set it correctly)
            var finalDrug = await GetByIdAsync(existingDrug.DrugId);
            Console.WriteLine($"AddDrugToInventoryDirectAsync: Final drug - ID: {finalDrug?.DrugId}, Price: {finalDrug?.Price}, Stock: {finalDrug?.Stock}");
            return finalDrug;
        }

        public async Task SynchronizeAllStocksAsync()
        {
            Console.WriteLine("SynchronizeAllStocksAsync: Starting stock synchronization for all drugs");
            
            var allDrugs = await _context.Drugs.ToListAsync();
            
            foreach (var drug in allDrugs)
            {
                await UpdateDrugstockAsync(drug.DrugId);
            }
            
            Console.WriteLine($"SynchronizeAllStocksAsync: Completed synchronization for {allDrugs.Count} drugs");
        }
        
    }
}
