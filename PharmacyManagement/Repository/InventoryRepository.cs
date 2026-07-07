using Microsoft.EntityFrameworkCore;

using Microsoft.Extensions.Logging;

using PharmacyManagement.Interface;

using PharmacyManagement.Models;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Threading.Tasks;
using PharmacyManagement.Data;

namespace PharmacyManagement.Repository

{

    public class InventoryRepository : IInventoryRepository

    {

        private readonly ApplicationDbContext _context;

        private readonly ILogger<InventoryRepository> _logger;

        public InventoryRepository(ApplicationDbContext context, ILogger<InventoryRepository> logger)

        {

            _context = context;

            _logger = logger;

        }

        public async Task<IEnumerable<Inventory>> GetAllInventoryAsync()

        {
            try
            {
                _logger.LogInformation("Fetching all inventory items from DB.");

                var inventoryItems = await _context.Inventory

                    .Include(i => i.Drug)

                    .Include(i => i.Supplier)

                    .AsNoTracking()

                    .ToListAsync();

                _logger.LogInformation($"Found {inventoryItems.Count} inventory items");
                return inventoryItems;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching inventory from database");
                throw;
            }
        }

        public async Task<Inventory?> GetInventoryByDrugIdAsync(int drugId)

        {

            _logger.LogInformation("Fetching inventory for Drug ID: {DrugId}", drugId);

            return await _context.Inventory

                .Include(i => i.Drug)

                .Include(i => i.Supplier)

                .AsNoTracking()

                .FirstOrDefaultAsync(i => i.DrugId == drugId);

        }

        public async Task<Inventory?> GetInventoryByDrugNameAsync(string drugName)

        {

            _logger.LogInformation("Fetching inventory for Drug Name: {DrugName}", drugName);

            return await _context.Inventory

                .Include(i => i.Drug)

                .Include(i => i.Supplier)

                .AsNoTracking()

                .FirstOrDefaultAsync(i => i.Drug.Name.ToLower() == drugName.ToLower());

        }

        public async Task<bool> AddDrugToInventoryAsync(string drugName, string manufacturer, decimal price, int supplierId, int quantity)

        {
            _logger.LogInformation("AddDrugToInventoryAsync: Starting - Drug: {DrugName}, Manufacturer: {Manufacturer}, Price: {Price}, Quantity: {Quantity}", drugName, manufacturer, price, quantity);

            var drug = await _context.Drugs.FirstOrDefaultAsync(d => d.Name.ToLower() == drugName.ToLower() && d.Manufacturer.ToLower() == manufacturer.ToLower());

            if (drug == null)

            {

                _logger.LogInformation("Drug '{DrugName}' by '{Manufacturer}' not found. Creating new drug with price {Price}.", drugName, manufacturer, price);

                drug = new Drug

                {

                    Name = drugName,

                    Manufacturer = manufacturer,

                    Price = price,

                    Stock = 0,

                    StorageInstructions = "Store in cool, dry place",

                    IsPrescriptionRequired = false

                };

                await _context.Drugs.AddAsync(drug);

                await _context.SaveChangesAsync();
                _logger.LogInformation("New drug created with ID: {DrugId} and Price: {Price}", drug.DrugId, drug.Price);

            }
            else
            {
                _logger.LogInformation("Found existing drug ID: {DrugId}, Current Price: {CurrentPrice}, New Price: {NewPrice}", drug.DrugId, drug.Price, price);
            }

            var supplierExists = await _context.Suppliers.AnyAsync(s => s.SupplierId == supplierId);

            if (!supplierExists)

            {

                var supplierCount = await _context.Suppliers.CountAsync();

                if (supplierCount == 0 && supplierId == 1)

                {

                    _logger.LogInformation("No suppliers found. Creating default supplier.");

                    var defaultSupplier = new Supplier

                    {

                        Name = "Default Supplier",

                        Email = "default@supplier.com",

                        PhoneNumber = "1234567890"

                    };

                    await _context.Suppliers.AddAsync(defaultSupplier);

                    await _context.SaveChangesAsync();

                }

                else

                {

                    _logger.LogWarning("Supplier with ID {SupplierId} not found. Available suppliers: {SupplierCount}", supplierId, supplierCount);

                    throw new KeyNotFoundException($"Supplier with ID {supplierId} not found. Available suppliers: {supplierCount}. Use supplier ID 1 for default supplier.");

                }

            }

            var existingInventory = await _context.Inventory

                .FirstOrDefaultAsync(i => i.DrugId == drug.DrugId && i.SupplierId == supplierId);

            DateTime now = DateTime.UtcNow;

            // Always update drug price and stock
            var oldPrice = drug.Price;
            var oldStock = drug.Stock;
            _logger.LogInformation("BEFORE UPDATE - Drug ID: {DrugId}, Current Price: {OldPrice}, New Price: {NewPrice}, Current Stock: {OldStock}, Adding Quantity: {Quantity}", drug.DrugId, oldPrice, price, oldStock, quantity);
            
            // Force update the drug price and stock
            drug.Price = price;
            drug.Stock += quantity;
            
            // Update the drug
            _context.Drugs.Update(drug);
            
            _logger.LogInformation("AFTER UPDATE - Drug ID: {DrugId}, Updated Price: {Price}, Updated Stock: {Stock}", drug.DrugId, drug.Price, drug.Stock);
            
            // Save drug changes first
            var drugChangesSaved = await _context.SaveChangesAsync();
            _logger.LogInformation("Drug changes saved: {DrugChangesSaved}", drugChangesSaved);
            
            if (existingInventory != null)

            {

                _logger.LogInformation("Updating existing inventory for Drug ID: {DrugId}, Supplier ID: {SupplierId}", drug.DrugId, supplierId);

                existingInventory.Quantity += quantity;

                existingInventory.LastRestockDate = now;

                _context.Inventory.Update(existingInventory);

            }

            else

            {

                _logger.LogInformation("Creating new inventory record for Drug ID: {DrugId}, Supplier ID: {SupplierId}", drug.DrugId, supplierId);

                await _context.Inventory.AddAsync(new Inventory

                {

                    DrugId = drug.DrugId,

                    SupplierId = supplierId,

                    Quantity = quantity,

                    LastRestockDate = now

                });

            }

            var inventoryChangesSaved = await _context.SaveChangesAsync();
            _logger.LogInformation("Inventory changes saved: {InventoryChangesSaved}", inventoryChangesSaved);
            
            // Verify the drug price was actually updated in database
            var verifyDrug = await _context.Drugs.AsNoTracking().FirstOrDefaultAsync(d => d.DrugId == drug.DrugId);
            if (verifyDrug != null)
            {
                _logger.LogInformation("Verification - Drug ID: {DrugId} now has Price: {Price} and Stock: {Stock} in database", verifyDrug.DrugId, verifyDrug.Price, verifyDrug.Stock);
            }

            return true;

        }

        public async Task<bool> UpdateDrugQuantityAsync(string drugName, int newQuantity)

        {

            var inventoryItem = await _context.Inventory

                .Include(i => i.Drug)

                .FirstOrDefaultAsync(i => i.Drug.Name.ToLower() == drugName.ToLower());

            if (inventoryItem == null)

                throw new KeyNotFoundException($"Inventory for drug '{drugName}' not found.");

            inventoryItem.Quantity += newQuantity;

            _context.Inventory.Update(inventoryItem);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated quantity for Drug: {DrugName} to {NewQuantity}", drugName, newQuantity);

            return true;

        }

    }

}
