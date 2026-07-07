using PharmacyManagement.DTO;

namespace PharmacyManagement.Interface
{
    public interface IOrderService
    {
        Task<int> PlaceOrderAsync(PlaceOrderDTO orderDto);
        Task<IEnumerable<ReadOrderDTO>> GetAllOrdersAsync();
        Task<object> GetSalesAnalyticsAsync();
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
    }
}