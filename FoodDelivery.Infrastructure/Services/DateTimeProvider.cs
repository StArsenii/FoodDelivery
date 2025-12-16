using FoodDelivery.Core.Interfaces;

namespace FoodDelivery.Infrastructure.Services
{
    public class DateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}