namespace FoodDelivery.Application.DTOs
{
    public class CreateOrderDto
    {
        public int CustomerId { get; set; }  
        public int RestaurantId { get; set; } 
        public List<int> MenuItemIds { get; set; } = new();  
    }
}