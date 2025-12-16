using FoodDelivery.Application.DTOs;

namespace FoodDelivery.Application.Interfaces
{
    public interface IMenuItemService
    {
        Task<IEnumerable<MenuItemDto>> GetAllAsync();
        Task<IEnumerable<MenuItemDto>> GetByRestaurantIdAsync(int restaurantId);
        Task<MenuItemDto?> GetByIdAsync(int id);
        Task<MenuItemDto> CreateAsync(CreateMenuItemDto dto);
        Task UpdateAsync(int id, CreateMenuItemDto dto);
        Task DeleteAsync(int id);
    }
}