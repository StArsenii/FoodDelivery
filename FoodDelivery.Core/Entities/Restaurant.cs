namespace FoodDelivery.Core.Entities
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal MinOrderAmount { get; set; }
        public TimeSpan OpenTime { get; set; }
        public TimeSpan CloseTime { get; set; }

 
        public List<MenuItem> MenuItems { get; set; } = new();
    }
}