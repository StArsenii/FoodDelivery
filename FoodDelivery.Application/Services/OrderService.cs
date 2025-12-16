using FoodDelivery.Application.DTOs;
using FoodDelivery.Application.Interfaces;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Enums;
using FoodDelivery.Core.Interfaces;

namespace FoodDelivery.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Restaurant> _restaurantRepo;
        private readonly IRepository<MenuItem> _menuItemRepo;
        private readonly IRepository<Order> _orderRepo;
        private readonly IDateTimeProvider _timeProvider;

        public OrderService(
            IRepository<Restaurant> restaurantRepo,
            IRepository<MenuItem> menuItemRepo,
            IRepository<Order> orderRepo,
            IDateTimeProvider timeProvider)
        {
            _restaurantRepo = restaurantRepo;
            _menuItemRepo = menuItemRepo;
            _orderRepo = orderRepo;
            _timeProvider = timeProvider;
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto)
        {
     
            var restaurant = await _restaurantRepo.GetByIdAsync(dto.RestaurantId);
            if (restaurant == null)
                throw new Exception("Restaurant not found");

            
            var currentTime = _timeProvider.UtcNow.TimeOfDay;

           
            if (currentTime < restaurant.OpenTime || currentTime > restaurant.CloseTime)
            {
                throw new Exception($"Restaurant is closed. Open from {restaurant.OpenTime} to {restaurant.CloseTime}");
            }

          
            var orderItems = new List<OrderItem>();
            decimal itemsTotal = 0;

            foreach (var itemId in dto.MenuItemIds)
            {
                var item = await _menuItemRepo.GetByIdAsync(itemId);
                if (item == null) continue; 

                itemsTotal += item.Price;
                orderItems.Add(new OrderItem
                {
                    MenuItemId = item.Id,
                    ItemName = item.Name,
                    Price = item.Price,
                    Quantity = 1  
                });
            }

            if (itemsTotal == 0)
                throw new Exception("Order is empty");

        
            if (itemsTotal < restaurant.MinOrderAmount)
            {
                throw new Exception($"Minimum order amount is {restaurant.MinOrderAmount}");
            }

  
            decimal deliveryFee = itemsTotal > 500 ? 0 : 50;

        
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                RestaurantId = restaurant.Id,
                Status = OrderStatus.Created,
                ItemsTotal = itemsTotal,
                DeliveryFee = deliveryFee,
                DiscountAmount = 0,  
                CreatedAt = _timeProvider.UtcNow,
                Items = orderItems
            };

      
            await _orderRepo.AddAsync(order);

          
            return new OrderDto
            {
                Id = order.Id,
                Status = order.Status.ToString(),
                TotalPrice = order.TotalPrice,
                DeliveryFee = order.DeliveryFee,
                CreatedAt = order.CreatedAt
            };
        }
        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null) return null;

            return new OrderDto
            {
                Id = order.Id,
                Status = order.Status.ToString(),
                TotalPrice = order.TotalPrice,
                DeliveryFee = order.DeliveryFee,
                CreatedAt = order.CreatedAt
            };
        }

       
        public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int customerId)
        {
            
            var allOrders = await _orderRepo.GetAllAsync();
            var userOrders = allOrders.Where(o => o.CustomerId == customerId).ToList();

            return userOrders.Select(o => new OrderDto
            {
                Id = o.Id,
                Status = o.Status.ToString(),
                TotalPrice = o.TotalPrice
            });
        }

     
        public async Task<bool> CancelOrderAsync(int orderId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null) return false;
 
            if (order.Status == OrderStatus.Delivered)
            {
                return false;
            }

            order.Status = OrderStatus.Cancelled;
            await _orderRepo.UpdateAsync(order);  
            return true;
        }
    }
}
