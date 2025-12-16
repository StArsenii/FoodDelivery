namespace FoodDelivery.Application.DTOs
{
    public class CreateMenuItemDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int RestaurantId { get; set; }
    }

    public class MenuItemDto : CreateMenuItemDto
    {
        public int Id { get; set; }
    }
}