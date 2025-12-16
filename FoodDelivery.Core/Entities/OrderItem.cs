namespace FoodDelivery.Core.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;  
        public decimal Price { get; set; }  
        public int Quantity { get; set; }
    }
}