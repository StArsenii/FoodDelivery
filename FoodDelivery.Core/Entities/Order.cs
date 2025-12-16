using FoodDelivery.Core.Enums; 

namespace FoodDelivery.Core.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }  
        public int RestaurantId { get; set; }

        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    
        public decimal ItemsTotal { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal DiscountAmount { get; set; }

       
        public List<OrderItem> Items { get; set; } = new();

        public decimal TotalPrice => (ItemsTotal - DiscountAmount) + DeliveryFee;
    }
}