using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PharmacyManagement.DTO;
using PharmacyManagement.Interface;

namespace PharmacyManagement.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        [HttpPost("place")]
        [AllowAnonymous]
        public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDTO orderDto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                
                // Ensure DoctorId is set and valid
                if (!orderDto.DoctorId.HasValue || orderDto.DoctorId.Value <= 0)
                {
                    orderDto.DoctorId = 1; // Default doctor ID
                }
                
                _logger.LogInformation("Placing order for Drug ID: {DrugId}, Quantity: {Quantity}, Doctor ID: {DoctorId}", orderDto.DrugId, orderDto.Quantity, orderDto.DoctorId);
                
                var result = await _orderService.PlaceOrderAsync(orderDto);
                
                _logger.LogInformation("Order placed successfully with ID: {OrderId}", result);
                return Ok(new { Message = $"Order placed successfully for {orderDto.Quantity} units", OrderId = result, Success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing order for Drug ID: {DrugId}", orderDto.DrugId);
                return StatusCode(500, new { error = "Failed to place order", message = ex.Message, Success = false });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var orders = await _orderService.GetAllOrdersAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders");
                return StatusCode(500, new { error = "Failed to get orders", message = ex.Message });
            }
        }

        [HttpGet("sales-analytics")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSalesAnalytics()
        {
            try
            {
                var analytics = await _orderService.GetSalesAnalyticsAsync();
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sales analytics");
                return StatusCode(500, new { error = "Failed to get sales analytics", message = ex.Message });
            }
        }

        [HttpPut("{id}/status")]
        [AllowAnonymous]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDTO statusDto)
        {
            try
            {
                _logger.LogInformation("Received request to update order {OrderId} to status {Status}", id, statusDto.Status);
                var result = await _orderService.UpdateOrderStatusAsync(id, statusDto.Status);
                if (!result)
                {
                    _logger.LogWarning("Order {OrderId} not found for status update", id);
                    return NotFound(new { error = $"Order with ID {id} not found" });
                }
                _logger.LogInformation("Successfully updated order {OrderId} to status {Status}", id, statusDto.Status);
                return Ok(new { Message = $"Order {id} status updated to {statusDto.Status}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order status for Order ID: {OrderId}", id);
                return StatusCode(500, new { error = "Failed to update order status", message = ex.Message });
            }
        }




    }
}