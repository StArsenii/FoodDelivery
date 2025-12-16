namespace FoodDelivery.Application.DTOs
{
 
    public class CreateRestaurantDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal MinOrderAmount { get; set; }
        public TimeSpan OpenTime { get; set; }
        public TimeSpan CloseTime { get; set; }
    }

 
    public class RestaurantDto : CreateRestaurantDto
    {
        public int Id { get; set; }
    }
}