using FoodDelivery.Application.DTOs;
using FoodDelivery.Application.Services;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Interfaces;
using Moq;
using NUnit.Framework;

namespace FoodDelivery.Tests.NUnitTests
{
    [TestFixture]
    public class RestaurantServiceNUnitTests
    {
        private Mock<IRepository<Restaurant>> _mockRepo;
        private RestaurantService _service;

        [SetUp]  
        public void Setup()
        {
            _mockRepo = new Mock<IRepository<Restaurant>>();
            _service = new RestaurantService(_mockRepo.Object);
        }

        /// <summary>
        /// Перевіряє, що створення валідного ресторану повертає DTO з встановленим ID.
        /// </summary>
        [Test]
        public async Task Create_ValidRestaurant_ReturnsDtoWithId()
        {
            var dto = new CreateRestaurantDto { Name = "Burger King" };

            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Restaurant>()))
                .Callback<Restaurant>(r => r.Id = 10);

            var result = await _service.CreateAsync(dto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.Not.EqualTo(0)); 
            Assert.That(result.Name, Is.EqualTo("Burger King"));
        }

        /// <summary>
        /// Перевіряє, що при спробі оновлення неіснуючого ресторану викидається виключення.
        /// </summary>
        [Test]
        public void Update_WhenRestaurantNotFound_ThrowsException()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Restaurant?)null);

            var ex = Assert.ThrowsAsync<Exception>(() =>
                _service.UpdateAsync(99, new CreateRestaurantDto()));

            Assert.That(ex.Message, Is.EqualTo("Restaurant not found"));

            _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Restaurant>()), Times.Never);
        }

        /// <summary>
        /// Перевіряє, що метод повертає порожній список, якщо ресторанів не знайдено.
        /// </summary>
        [Test]
        public async Task GetAll_WhenNoRestaurants_ReturnsEmptyList()
        {
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Restaurant>());

            var result = await _service.GetAllAsync();

            Assert.That(result, Is.Empty);
        }

        /// <summary>
        /// Перевіряє, що метод повертає коректно змаплені DTO ресторанів.
        /// </summary>
        [Test]
        public async Task GetAll_ReturnsMappedDtos()
        {

            var restaurants = new List<Restaurant>
            {
                new Restaurant { Id = 1, Name = "Rest A" },
                new Restaurant { Id = 2, Name = "Rest B" }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(restaurants);

            var result = await _service.GetAllAsync();

            Assert.That(result, Is.Not.Empty);

            Assert.That(result, Has.Some.Matches<RestaurantDto>(r => r.Name == "Rest A"));
            Assert.That(result, Has.Some.Matches<RestaurantDto>(r => r.Name == "Rest B"));
        }
    }
}