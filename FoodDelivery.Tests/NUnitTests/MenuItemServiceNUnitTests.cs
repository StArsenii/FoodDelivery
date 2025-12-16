using FoodDelivery.Application.DTOs;
using FoodDelivery.Application.Services;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Interfaces;
using Moq;
using NUnit.Framework;

namespace FoodDelivery.Tests.NUnitTests
{
    [TestFixture]
    public class MenuItemServiceNUnitTests
    {
        private Mock<IRepository<MenuItem>> _mockMenuRepo;
        private Mock<IRepository<Restaurant>> _mockRestaurantRepo;
        private MenuItemService _service;

        [SetUp]
        public void Setup()
        {
            _mockMenuRepo = new Mock<IRepository<MenuItem>>();
            _mockRestaurantRepo = new Mock<IRepository<Restaurant>>();
            _service = new MenuItemService(_mockMenuRepo.Object, _mockRestaurantRepo.Object);
        }

        /// <summary>
        /// Перевіряє, що метод викидає виключення при спробі створення страви для неіснуючого ресторану.
        /// </summary>
        [Test]
        public void Create_WhenRestaurantDoesNotExist_ThrowsException()
        {
            var dto = new CreateMenuItemDto { RestaurantId = 999, Name = "Pizza" };
            _mockRestaurantRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Restaurant?)null);

            var ex = Assert.ThrowsAsync<Exception>(() => _service.CreateAsync(dto));

            Assert.That(ex.Message, Does.Contain("Restaurant not found"));
        }

        /// <summary>
        /// Перевіряє збереження страви з коректною ціною (параметризований тест).
        /// </summary>
        [TestCase(100)]
        [TestCase(999.99)]
        public async Task Create_ValidData_SavesItemWithCorrectPrice(decimal price)
        {
            _mockRestaurantRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Restaurant());
            var dto = new CreateMenuItemDto { RestaurantId = 1, Name = "Sushi", Price = price };

            await _service.CreateAsync(dto);

            _mockMenuRepo.Verify(m => m.AddAsync(It.Is<MenuItem>(x => x.Price == price)), Times.Once);
        }

        /// <summary>
        /// Перевіряє, що повертається null для невідомого ID.
        /// </summary>
        [Test]
        public async Task GetById_UnknownId_ReturnsNull()
        {
            _mockMenuRepo.Setup(m => m.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((MenuItem?)null);

            var result = await _service.GetByIdAsync(55);

            Assert.That(result, Is.Null);
        }

        /// <summary>
        /// Перевіряє, що при оновленні валідної страви викликається метод оновлення в репозиторії.
        /// </summary>
        [Test]
        public async Task Update_ValidItem_CallsRepositoryUpdate()
        {
            var existingItem = new MenuItem { Id = 5, Name = "Old Name", Price = 50, RestaurantId = 1 };
            var updateDto = new CreateMenuItemDto { Name = "New Name", Price = 60, RestaurantId = 1 };

            _mockMenuRepo.Setup(m => m.GetByIdAsync(5)).ReturnsAsync(existingItem);

            await _service.UpdateAsync(5, updateDto);

            Assert.That(existingItem.Name, Is.EqualTo("New Name")); // Об'єкт в пам'яті оновився
            _mockMenuRepo.Verify(m => m.UpdateAsync(existingItem), Times.Once);
        }

        /// <summary>
        /// Перевіряє, що повертаються лише страви вказаного ресторану та їх кількість.
        /// </summary>
        [Test]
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

            Assert.That(result, Has.Count.EqualTo(2));

            Assert.Multiple(() =>
            {
                Assert.That(result[0].Name, Is.EqualTo("Item 1"));
                Assert.That(result[1].Name, Is.EqualTo("Item 2"));
            });
        }
    }
}