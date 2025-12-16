using FoodDelivery.Application.DTOs;
using FoodDelivery.Application.Interfaces;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Interfaces;

namespace FoodDelivery.Application.Services
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IRepository<Restaurant> _restaurantRepo;

        public RestaurantService(IRepository<Restaurant> restaurantRepo)
        {
            _restaurantRepo = restaurantRepo;
        }

        public async Task<IEnumerable<RestaurantDto>> GetAllAsync()
        {
            var restaurants = await _restaurantRepo.GetAllAsync();
            return restaurants.Select(MapToDto);
        }

        public async Task<RestaurantDto?> GetByIdAsync(int id)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(id);
            return restaurant == null ? null : MapToDto(restaurant);
        }

        public async Task<RestaurantDto> CreateAsync(CreateRestaurantDto dto)
        {
            var restaurant = new Restaurant
            {
                Name = dto.Name,
                MinOrderAmount = dto.MinOrderAmount,
                OpenTime = dto.OpenTime,
                CloseTime = dto.CloseTime
            };

            await _restaurantRepo.AddAsync(restaurant);
            return MapToDto(restaurant);
        }

        public async Task UpdateAsync(int id, CreateRestaurantDto dto)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(id);
            if (restaurant == null) throw new Exception("Restaurant not found");

            restaurant.Name = dto.Name;
            restaurant.MinOrderAmount = dto.MinOrderAmount;
            restaurant.OpenTime = dto.OpenTime;
            restaurant.CloseTime = dto.CloseTime;

            await _restaurantRepo.UpdateAsync(restaurant);
        }

        public async Task DeleteAsync(int id)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(id);
            if (restaurant != null)
            {
                await _restaurantRepo.DeleteAsync(restaurant);
            }
        }

        private static RestaurantDto MapToDto(Restaurant r) => new RestaurantDto
        {
            Id = r.Id,
            Name = r.Name,
            MinOrderAmount = r.MinOrderAmount,
            OpenTime = r.OpenTime,
            CloseTime = r.CloseTime
        };
    }
}