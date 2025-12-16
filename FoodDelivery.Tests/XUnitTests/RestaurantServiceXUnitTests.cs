using FoodDelivery.Application.DTOs;
using FoodDelivery.Application.Services;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Interfaces;
using Moq;
using Assert = Xunit.Assert;
using Xunit;

namespace FoodDelivery.Tests.XUnitTests
{
    public class RestaurantServiceXUnitTests
    {
        private readonly Mock<IRepository<Restaurant>> _mockRepo;
        private readonly RestaurantService _service;

        public RestaurantServiceXUnitTests()
        {
            _mockRepo = new Mock<IRepository<Restaurant>>();
            _service = new RestaurantService(_mockRepo.Object);
        }

        /// <summary>
        /// Перевіряє, що при створенні валідного ресторану повертається DTO з присвоєним ID.
        /// </summary>
        [Fact]
        public async Task Create_ValidRestaurant_ReturnsDtoWithId()
        {
            var dto = new CreateRestaurantDto { Name = "Burger King" };

            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Restaurant>()))
                .Callback<Restaurant>(r => r.Id = 10);

            var result = await _service.CreateAsync(dto);

            Assert.NotNull(result);
            Assert.NotEqual(0, result.Id); 
            Assert.Equal("Burger King", result.Name);
        }

        /// <summary>
        /// Перевіряє, що при спробі оновити неіснуючий ресторан викидається виключення.
        /// </summary>
        [Fact]
        public async Task Update_WhenRestaurantNotFound_ThrowsException()
        {

            _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Restaurant?)null);

            var ex = await Assert.ThrowsAsync<Exception>(() =>
                _service.UpdateAsync(99, new CreateRestaurantDto()));

            Assert.Equal("Restaurant not found", ex.Message);

            _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Restaurant>()), Times.Never);
        }

        /// <summary>
        /// Перевіряє, що повертається порожній список, якщо ресторанів немає в базі.
        /// </summary>
        [Fact]
        public async Task GetAll_WhenNoRestaurants_ReturnsEmptyList()
        {
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Restaurant>());

            var result = await _service.GetAllAsync();

            Assert.Empty(result);
        }

        /// <summary>
        /// Перевіряє, що повертається список DTO, який містить очікувані імена ресторанів.
        /// </summary>
        [Fact]
        public async Task GetAll_ReturnsMappedDtos()
        {
            var restaurants = new List<Restaurant>
            {
                new Restaurant { Id = 1, Name = "Rest A" },
                new Restaurant { Id = 2, Name = "Rest B" }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(restaurants);

            var result = await _service.GetAllAsync();

            Assert.NotEmpty(result);
            Assert.Contains(result, r => r.Name == "Rest A");
            Assert.Contains(result, r => r.Name == "Rest B");
        }
    }
}