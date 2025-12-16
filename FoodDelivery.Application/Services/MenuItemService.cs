using FoodDelivery.Application.DTOs;
using FoodDelivery.Application.Interfaces;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Interfaces;

namespace FoodDelivery.Application.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IRepository<MenuItem> _menuItemRepo;
        private readonly IRepository<Restaurant> _restaurantRepo;

        public MenuItemService(IRepository<MenuItem> menuItemRepo, IRepository<Restaurant> restaurantRepo)
        {
            _menuItemRepo = menuItemRepo;
            _restaurantRepo = restaurantRepo;
        }

        public async Task<IEnumerable<MenuItemDto>> GetAllAsync()
        {
            var items = await _menuItemRepo.GetAllAsync();
            return items.Select(MapToDto);
        }

        public async Task<IEnumerable<MenuItemDto>> GetByRestaurantIdAsync(int restaurantId)
        {
            
            var allItems = await _menuItemRepo.GetAllAsync();
            return allItems
                .Where(x => x.RestaurantId == restaurantId)
                .Select(MapToDto);
        }

        public async Task<MenuItemDto?> GetByIdAsync(int id)
        {
            var item = await _menuItemRepo.GetByIdAsync(id);
            return item == null ? null : MapToDto(item);
        }

        public async Task<MenuItemDto> CreateAsync(CreateMenuItemDto dto)
        {
       
            var restaurant = await _restaurantRepo.GetByIdAsync(dto.RestaurantId);
            if (restaurant == null)
                throw new Exception("Restaurant not found");

            var menuItem = new MenuItem
            {
                Name = dto.Name,
                Price = dto.Price,
                RestaurantId = dto.RestaurantId
            };

            await _menuItemRepo.AddAsync(menuItem);
            return MapToDto(menuItem);
        }

        public async Task UpdateAsync(int id, CreateMenuItemDto dto)
        {
            var item = await _menuItemRepo.GetByIdAsync(id);
            if (item == null) throw new Exception("Menu item not found");
 
            if (item.RestaurantId != dto.RestaurantId)
            {
                var restaurant = await _restaurantRepo.GetByIdAsync(dto.RestaurantId);
                if (restaurant == null) throw new Exception("New restaurant not found");
                item.RestaurantId = dto.RestaurantId;
            }

            item.Name = dto.Name;
            item.Price = dto.Price;

            await _menuItemRepo.UpdateAsync(item);
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _menuItemRepo.GetByIdAsync(id);
            if (item != null)
            {
                await _menuItemRepo.DeleteAsync(item);
            }
        }

        private static MenuItemDto MapToDto(MenuItem m) => new MenuItemDto
        {
            Id = m.Id,
            Name = m.Name,
            Price = m.Price,
            RestaurantId = m.RestaurantId
        };
    }
}