using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyManagement.DTO;
using PharmacyManagement.Interface;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PharmacyManagement.Controllers
{
    [Route("api/special-orders")]
    [ApiController]
    [Authorize]
    public class SpecialOrdersController : ControllerBase
    {
        private readonly ISpecialOrdersService _service;

        public SpecialOrdersController(ISpecialOrdersService service)
        {
            _service = service;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<SpecialOrderDTO>> CreateSpecialOrder([FromBody] CreateSpecialOrderDTO dto)
        {
            try
            {
                Console.WriteLine($"CreateSpecialOrder: Doctor {dto.DoctorId} submitting order for {dto.DrugName}");
                
                var createdOrder = await _service.CreateAsync(dto);
                Console.WriteLine($"CreateSpecialOrder: Order created with ID {createdOrder.RequestId}");
                
                return Ok(new { 
                    success = true, 
                    message = "Special order submitted successfully", 
                    order = createdOrder 
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateSpecialOrder: Error - {ex.Message}");
                return StatusCode(500, new { success = false, error = "Failed to create special order", details = ex.Message });
            }
        }

        [HttpPost("doctor/submit")]
        [AllowAnonymous]
        public async Task<IActionResult> DoctorSubmitSpecialOrder([FromBody] CreateSpecialOrderDTO dto)
        {
            try
            {
                Console.WriteLine($"DoctorSubmitSpecialOrder: Submitting order - Drug: {dto.DrugName}, Doctor: {dto.DoctorId}, Quantity: {dto.Quantity}");
                
                var createdOrder = await _service.CreateAsync(dto);
                Console.WriteLine($"DoctorSubmitSpecialOrder: Successfully created order with ID {createdOrder.RequestId}");
                
                return Ok(new { 
                    success = true, 
                    message = "Special order request submitted successfully. Admin will review your request.", 
                    orderId = createdOrder.RequestId,
                    status = createdOrder.Status
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DoctorSubmitSpecialOrder: Error - {ex.Message}");
                return BadRequest(new { success = false, error = "Failed to submit special order", details = ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetSpecialOrders()
        {
            var orders = await _service.GetAllAsync();
            return Ok(orders);
        }

        [HttpGet("direct")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSpecialOrdersDirect([FromServices] PharmacyManagement.Data.ApplicationDbContext context)
        {
            try
            {
                var orders = await context.SpecialOrders.ToListAsync();
                return Ok(new { count = orders.Count, data = orders });
            }
            catch (Exception ex)
            {
                return Ok(new { error = ex.Message, count = 0, data = new object[0] });
            }
        }

        [HttpPost("seed")]
        [AllowAnonymous]
        public async Task<IActionResult> SeedTestData()
        {
            try
            {
                // Create test orders
                var testOrders = new[]
                {
                    new CreateSpecialOrderDTO
                    {
                        DrugName = "Rare Disease Drug A",
                        Manufacturer = "Pharma Corp",
                        Reason = "Patient needs this for rare condition",
                        Quantity = 2,
                        DoctorId = 1
                    },
                    new CreateSpecialOrderDTO
                    {
                        DrugName = "Cancer Treatment B",
                        Manufacturer = "Medical Labs",
                        Reason = "Urgent cancer treatment required",
                        Quantity = 1,
                        DoctorId = 2
                    },
                    new CreateSpecialOrderDTO
                    {
                        DrugName = "Orphan Drug C",
                        Manufacturer = "Specialty Meds",
                        Reason = "Only treatment available for condition",
                        Quantity = 3,
                        DoctorId = 1
                    }
                };

                foreach (var order in testOrders)
                {
                    await _service.CreateAsync(order);
                }

                return Ok(new { message = $"Created {testOrders.Length} test special orders" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<ActionResult<SpecialOrderDTO>> GetSpecialOrderById(int id)
        {
            var order = await _service.GetByIdAsync(id);
            if (order == null)
                return NotFound();

            var role = User.FindFirstValue(ClaimTypes.Role);
            var doctorIdClaim = User.FindFirstValue("DoctorId");

            if (role == "Doctor" && order.DoctorId.ToString() != doctorIdClaim)
                return Forbid();

            return Ok(order);
        }

        [HttpPut("{id}/status")]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateSpecialOrderStatusDTO dto)
        {
            var success = await _service.UpdateStatusAsync(id, dto);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpGet("admin/all")]
        [AllowAnonymous]
        public async Task<ActionResult> GetAllSpecialOrdersForAdmin()
        {
            try
            {
                Console.WriteLine("Admin: Fetching all special orders for admin dashboard");
                var allOrders = await _service.GetAllAsync();
                Console.WriteLine($"Admin: Retrieved {allOrders.Count()} special orders from database");
                
                var adminResponse = new
                {
                    success = true,
                    message = $"Retrieved {allOrders.Count()} special orders",
                    orders = allOrders.Select(order => new
                    {
                        id = order.RequestId,
                        dateRequested = order.DateRequested.ToString("dd/MM/yyyy HH:mm"),
                        drugName = order.DrugName,
                        manufacturer = order.Manufacturer ?? "Not specified",
                        reason = order.Reason,
                        quantity = order.Quantity,
                        status = order.Status,
                        doctorId = order.DoctorId,
                        adminNotes = order.AdminNotes ?? "",
                        dateResolved = order.DateResolved?.ToString("dd/MM/yyyy HH:mm") ?? null,
                        canApprove = order.Status == "Pending",
                        canReject = order.Status == "Pending"
                    }).OrderByDescending(o => o.dateRequested).ToList(),
                    totalCount = allOrders.Count(),
                    pendingCount = allOrders.Count(o => o.Status == "Pending"),
                    approvedCount = allOrders.Count(o => o.Status == "Approved"),
                    rejectedCount = allOrders.Count(o => o.Status == "Rejected")
                };
                
                return Ok(adminResponse);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Admin: Error fetching special orders - {ex.Message}");
                return StatusCode(500, new { success = false, error = "Failed to fetch special orders", details = ex.Message });
            }
        }

        [HttpPost("admin/approve/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> ApproveSpecialOrder(int id, [FromBody] AdminActionDTO dto)
        {
            try
            {
                var updateDto = new UpdateSpecialOrderStatusDTO
                {
                    Status = "Approved",
                    AdminNotes = dto.Notes ?? "Approved by admin"
                };
                
                var success = await _service.UpdateStatusAsync(id, updateDto);
                if (!success)
                {
                    return NotFound(new { success = false, message = "Special order not found" });
                }
                
                Console.WriteLine($"Admin: Approved special order {id}");
                return Ok(new { success = true, message = "Special order approved successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        }

        [HttpPost("admin/reject/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> RejectSpecialOrder(int id, [FromBody] AdminActionDTO dto)
        {
            try
            {
                var updateDto = new UpdateSpecialOrderStatusDTO
                {
                    Status = "Rejected",
                    AdminNotes = dto.Notes ?? "Rejected by admin"
                };
                
                var success = await _service.UpdateStatusAsync(id, updateDto);
                if (!success)
                {
                    return NotFound(new { success = false, message = "Special order not found" });
                }
                
                Console.WriteLine($"Admin: Rejected special order {id}");
                return Ok(new { success = true, message = "Special order rejected" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        }

        [HttpGet("admin")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSpecialOrdersForAdmin()
        {
            try
            {
                Console.WriteLine("=== ADMIN SPECIAL ORDERS REQUEST ===");
                var orders = await _service.GetAllAsync();
                Console.WriteLine($"Retrieved {orders.Count()} special orders from service");
                
                if (!orders.Any())
                {
                    Console.WriteLine("No special orders found - returning empty array");
                    return Ok(new object[0]);
                }
                
                var result = orders.Select(o => new
                {
                    id = o.RequestId,
                    date = o.DateRequested.ToString("yyyy-MM-dd"),
                    drugName = o.DrugName,
                    manufacturer = o.Manufacturer ?? "",
                    reason = o.Reason,
                    quantity = o.Quantity,
                    status = o.Status,
                    doctorId = o.DoctorId,
                    notes = o.AdminNotes ?? ""
                }).ToList();
                
                Console.WriteLine($"Returning {result.Count} formatted orders");
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in GetSpecialOrdersForAdmin: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return Ok(new { error = true, message = ex.Message, data = new object[0] });
            }
        }

        [HttpGet("test")]
        [AllowAnonymous]
        public async Task<IActionResult> TestSpecialOrders()
        {
            try
            {
                Console.WriteLine("TestSpecialOrders: Starting test");
                var orders = await _service.GetAllAsync();
                Console.WriteLine($"TestSpecialOrders: Found {orders.Count()} orders");
                
                return Ok(new { 
                    success = true, 
                    count = orders.Count(), 
                    orders = orders.ToList(),
                    message = "Special orders test successful",
                    timestamp = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TestSpecialOrders: Error - {ex.Message}");
                return Ok(new { 
                    success = false, 
                    error = ex.Message, 
                    stackTrace = ex.StackTrace,
                    timestamp = DateTime.Now
                });
            }
        }

        [HttpPost("test/seed-data")]
        [AllowAnonymous]
        public async Task<IActionResult> SeedSpecialOrderData()
        {
            try
            {
                var testOrder = new CreateSpecialOrderDTO
                {
                    DrugName = "Test Special Drug",
                    Manufacturer = "Test Pharma",
                    Reason = "Testing special order system",
                    Quantity = 1,
                    DoctorId = 1
                };

                var created = await _service.CreateAsync(testOrder);
                return Ok(new { message = "Test data created", order = created });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("test/create")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateTestSpecialOrder()
        {
            try
            {
                var testOrder = new CreateSpecialOrderDTO
                {
                    DrugName = "Test Special Drug",
                    Manufacturer = "Test Pharma",
                    Reason = "Patient requires this specific medication for rare condition",
                    Quantity = 5,
                    DoctorId = 1
                };

                var created = await _service.CreateAsync(testOrder);
                Console.WriteLine($"CreateTestSpecialOrder: Created test order with ID {created.RequestId}");
                return Ok(new { message = "Test special order created", order = created });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CreateTestSpecialOrder: Error - {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}