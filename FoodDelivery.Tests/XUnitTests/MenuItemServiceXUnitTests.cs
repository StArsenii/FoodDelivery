using FoodDelivery.Application.DTOs;
using FoodDelivery.Application.Services;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Interfaces;
using Moq;
using Assert = Xunit.Assert;
using TheoryAttribute = Xunit.TheoryAttribute;
using Xunit;

namespace FoodDelivery.Tests.XUnitTests
{
    public class MenuItemServiceXUnitTests
    {
        private readonly Mock<IRepository<MenuItem>> _mockMenuRepo;
        private readonly Mock<IRepository<Restaurant>> _mockRestaurantRepo;
        private readonly MenuItemService _service;

        public MenuItemServiceXUnitTests()
        {
            _mockMenuRepo = new Mock<IRepository<MenuItem>>();
            _mockRestaurantRepo = new Mock<IRepository<Restaurant>>();
            _service = new MenuItemService(_mockMenuRepo.Object, _mockRestaurantRepo.Object);
        }

        /// <summary>
        /// Перевіряє, що метод викидає виключення, якщо ресторан із заданим ID не існує (Валідація зовнішнього ключа).
        /// </summary>
        [Fact]
        public async Task Create_WhenRestaurantDoesNotExist_ThrowsException()
        {
         
            var dto = new CreateMenuItemDto { RestaurantId = 999, Name = "Pizza" };
 
            _mockRestaurantRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Restaurant?)null);
 
            var ex = await Assert.ThrowsAsync<Exception>(() => _service.CreateAsync(dto));

            Assert.Contains("Restaurant not found", ex.Message);
        }

        /// <summary>
        /// Перевіряє збереження страви з коректною ціною, використовуючи різні вхідні параметри.
        /// </summary>
        [Theory]
        [InlineData(100)]
        [InlineData(999.99)]
        public async Task Create_ValidData_SavesItemWithCorrectPrice(decimal price)
        {
 
            _mockRestaurantRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Restaurant());
            var dto = new CreateMenuItemDto { RestaurantId = 1, Name = "Sushi", Price = price };
 
            await _service.CreateAsync(dto);
 
            _mockMenuRepo.Verify(m => m.AddAsync(It.Is<MenuItem>(x => x.Price == price)), Times.Once);
        }

        /// <summary>
        /// Перевіряє, що метод повертає null, якщо страву за ID не знайдено.
        /// </summary>
        [Fact]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            _mockMenuRepo.Setup(m => m.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((MenuItem?)null);

            var result = await _service.GetByIdAsync(55);

            Assert.Null(result);
        }

        /// <summary>
        /// Перевіряє логіку оновлення: об'єкт в пам'яті змінюється і викликається метод репозиторію.
        /// </summary>
        [Fact]
        public async Task Update_ValidItem_CallsRepositoryUpdate()
        {
  
            var existingItem = new MenuItem { Id = 5, Name = "Old Name", Price = 50, RestaurantId = 1 };
            var updateDto = new CreateMenuItemDto { Name = "New Name", Price = 60, RestaurantId = 1 };

            _mockMenuRepo.Setup(m => m.GetByIdAsync(5)).ReturnsAsync(existingItem);

         
            await _service.UpdateAsync(5, updateDto);

      
            Assert.Equal("New Name", existingItem.Name); // Об'єкт в пам'яті оновився
            _mockMenuRepo.Verify(m => m.UpdateAsync(existingItem), Times.Once);
        }

        /// <summary>
        /// Перевіряє точну відповідність списку страв конкретного ресторану.
        /// </summary>
        [Fact]
        public async Task GetByRestaurantId_ReturnsSpecificItems()
        {
       
            var allItems = new List<MenuItem>
            {
                new MenuItem { Id = 1, RestaurantId = 10, Name = "Item 1" },
                new MenuItem { Id = 2, RestaurantId = 10, Name = "Item 2" },
                new MenuItem { Id = 3, RestaurantId = 20, Name = "Other Rest Item" }  
            };

            _mockMenuRepo.Setup(m => m.GetAllAsync()).ReturnsAsync(allItems);

     
            var result = (await _service.GetByRestaurantIdAsync(10)).ToList();
 
            Assert.Equal(2, result.Count);
       
            Assert.Collection(result,
                item1 => Assert.Equal("Item 1", item1.Name),
                item2 => Assert.Equal("Item 2", item2.Name)
            );
        }
    }
}