using FoodDelivery.Application.DTOs;
using FoodDelivery.Application.Services;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Enums;
using FoodDelivery.Core.Interfaces;
using Moq;
using NUnit.Framework;

namespace FoodDelivery.Tests.NUnitTests
{
    [TestFixture]
    public class OrderServuceNUnitTests
    {
        private Mock<IRepository<Restaurant>> _mockRestaurantRepo;
        private Mock<IRepository<MenuItem>> _mockMenuRepo;
        private Mock<IRepository<Order>> _mockOrderRepo;
        private Mock<IDateTimeProvider> _mockTimeProvider;
        private OrderService _service;

        [SetUp]
        public void Setup()
        {
            _mockRestaurantRepo = new Mock<IRepository<Restaurant>>();
            _mockMenuRepo = new Mock<IRepository<MenuItem>>();
            _mockOrderRepo = new Mock<IRepository<Order>>();
            _mockTimeProvider = new Mock<IDateTimeProvider>();

            _service = new OrderService(
                _mockRestaurantRepo.Object,
                _mockMenuRepo.Object,
                _mockOrderRepo.Object,
                _mockTimeProvider.Object
            );
        }

        /// <summary>
        /// Перевіряє коректність розрахунку вартості доставки.
        /// </summary>
        [TestCase(501, 0)]
        [TestCase(499, 50)]
        public async Task CreateOrder_DeliveryFee_CalculatesCorrectly(decimal price, decimal expectedFee)
        {
            SetupRestaurantAndMenu(price);
            var result = await _service.CreateOrderAsync(new CreateOrderDto { RestaurantId = 1, MenuItemIds = new List<int> { 1 } });

            Assert.That(result.DeliveryFee, Is.EqualTo(expectedFee));
        }

        /// <summary>
        /// Перевіряє, що при спробі замовлення в неробочий час викидається виключення.
        /// </summary>
        [Test]
        public void CreateOrder_WhenRestaurantClosed_ThrowsException()
        {
            var restaurant = new Restaurant { Id = 1, OpenTime = new TimeSpan(10, 0, 0), CloseTime = new TimeSpan(20, 0, 0) };
            _mockRestaurantRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(restaurant);
            _mockTimeProvider.Setup(t => t.UtcNow).Returns(new DateTime(2025, 1, 1, 23, 0, 0));

            Assert.ThrowsAsync<Exception>(() =>
                _service.CreateOrderAsync(new CreateOrderDto { RestaurantId = 1 }));

            _mockOrderRepo.Verify(x => x.AddAsync(It.IsAny<Order>()), Times.Never);
        }

        /// <summary>
        /// Перевіряє успішне скасування замовлення за валідним ID.
        /// </summary>
        [Test]
        public async Task CancelOrder_ValidId_ReturnsTrue()
        {
            var order = new Order { Id = 10, Status = OrderStatus.Created };
            _mockOrderRepo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(order);

            var result = await _service.CancelOrderAsync(10);

            Assert.That(result, Is.True);
            _mockOrderRepo.Verify(x => x.UpdateAsync(order), Times.Once);
        }

        /// <summary>
        /// Перевіряє, що неможливо скасувати замовлення, яке вже доставлено.
        /// </summary>
        [Test]
        public async Task CancelOrder_WhenAlreadyDelivered_ReturnsFalse()
        {
            var order = new Order { Id = 10, Status = OrderStatus.Delivered };
            _mockOrderRepo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(order);

            var result = await _service.CancelOrderAsync(10);

            Assert.That(result, Is.False);
            Assert.That(order.Status, Is.Not.EqualTo(OrderStatus.Cancelled));
        }

        /// <summary>
        /// Перевіряє, що метод повертає null, якщо замовлення не знайдено.
        /// </summary>
        [Test]
        public async Task GetOrderById_WhenNotFound_ReturnsNull()
        {
            _mockOrderRepo.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Order?)null);
            var result = await _service.GetOrderByIdAsync(999);

            Assert.That(result, Is.Null);
        }

        /// <summary>
        /// Перевіряє, що метод повертає DTO, якщо замовлення знайдено.
        /// </summary>
        [Test]
        public async Task GetOrderById_WhenFound_ReturnsDto()
        {
            _mockOrderRepo.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(new Order { Id = 1 });
            var result = await _service.GetOrderByIdAsync(1);

            Assert.That(result, Is.Not.Null);
        }

        /// <summary>
        /// Перевіряє, що повертається непорожній список замовлень користувача.
        /// </summary>
        [Test]
        public async Task GetUserOrders_ReturnsOrders_ListNotEmpty()
        {
            var orders = new List<Order> { new Order { Id = 1, CustomerId = 100 } };
            _mockOrderRepo.Setup(x => x.GetAllAsync()).ReturnsAsync(orders);

            var result = await _service.GetUserOrdersAsync(100);

            Assert.That(result, Is.Not.Empty);
            Assert.That(result, Has.Some.Property("Id").EqualTo(1));
        }

        /// <summary>
        /// Перевіряє, що повертається порожній список, якщо замовлень немає.
        /// </summary>
        [Test]
        public async Task GetUserOrders_WhenNoOrders_ReturnsEmpty()
        {
            _mockOrderRepo.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<Order>());
            var result = await _service.GetUserOrdersAsync(100);
            Assert.That(result, Is.Empty);
        }

        /// <summary>
        /// Перевіряє збереження коректних даних замовлення.
        /// </summary>
        [Test]
        public async Task CreateOrder_SavesCorrectData()
        {
            SetupRestaurantAndMenu(100);
            await _service.CreateOrderAsync(new CreateOrderDto { CustomerId = 777, RestaurantId = 1, MenuItemIds = new List<int> { 1 } });

            _mockOrderRepo.Verify(x => x.AddAsync(It.Is<Order>(o => o.CustomerId == 777)), Times.Once);
        }

        private void SetupRestaurantAndMenu(decimal itemPrice)
        {
            var restaurant = new Restaurant { Id = 1, MinOrderAmount = 0, OpenTime = TimeSpan.Zero, CloseTime = new TimeSpan(23, 59, 59) };
            var menuItem = new MenuItem { Id = 1, Price = itemPrice };
            _mockRestaurantRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(restaurant);
            _mockMenuRepo.Setup(m => m.GetByIdAsync(1)).ReturnsAsync(menuItem);
            _mockTimeProvider.Setup(t => t.UtcNow).Returns(new DateTime(2025, 1, 1, 12, 0, 0));
        }
    }
}