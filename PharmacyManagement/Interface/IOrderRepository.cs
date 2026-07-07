using PharmacyManagement.Models;

namespace PharmacyManagement.Interface
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order);
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<Order?> GetOrderByIdAsync(int orderId);
        Task<Order> UpdateOrderAsync(Order order);
    }
}