using FoodDelivery.Application.DTOs;

namespace FoodDelivery.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(CreateOrderDto dto);

  
        Task<OrderDto?> GetOrderByIdAsync(int id);
        Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int customerId);
        Task<bool> CancelOrderAsync(int orderId);
    }
}