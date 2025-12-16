using FoodDelivery.Application.DTOs;
using FoodDelivery.Application.Services;
using FoodDelivery.Core.Entities;
using FoodDelivery.Core.Enums;
using FoodDelivery.Core.Interfaces;
using Moq;
using Assert = Xunit.Assert;
using TheoryAttribute = Xunit.TheoryAttribute;
using Xunit;

namespace FoodDelivery.Tests.XUnitTests
{
    public class OrderServiceXUnitTests
    {
        private readonly Mock<IRepository<Restaurant>> _mockRestaurantRepo;
        private readonly Mock<IRepository<MenuItem>> _mockMenuRepo;
        private readonly Mock<IRepository<Order>> _mockOrderRepo;
        private readonly Mock<IDateTimeProvider> _mockTimeProvider;
        private readonly OrderService _service;

        public OrderServiceXUnitTests()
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
        /// Перевіряє коректність розрахунку вартості доставки для різних сум замовлення.
        /// </summary>
        [Theory]
        [InlineData(501, 0)]   
        [InlineData(499, 50)]  
        public async Task CreateOrder_DeliveryFee_CalculatesCorrectly(decimal price, decimal expectedFee)
        {
            SetupRestaurantAndMenu(price);

            var result = await _service.CreateOrderAsync(new CreateOrderDto { RestaurantId = 1, MenuItemIds = new List<int> { 1 } });

            Assert.Equal(expectedFee, result.DeliveryFee);
        }

        /// <summary>
        /// Перевіряє, що при спробі замовлення в закритому ресторані викидається виключення і дані не зберігаються.
        /// </summary>
        [Fact]
        public async Task CreateOrder_WhenRestaurantClosed_ThrowsException_AndNeverSaves()
        {
            var restaurant = new Restaurant { Id = 1, OpenTime = new TimeSpan(10, 0, 0), CloseTime = new TimeSpan(20, 0, 0) };
            _mockRestaurantRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(restaurant);
            _mockTimeProvider.Setup(t => t.UtcNow).Returns(new DateTime(2025, 1, 1, 23, 0, 0)); // 23:00 - закрито

            await Assert.ThrowsAsync<Exception>(() =>
                _service.CreateOrderAsync(new CreateOrderDto { RestaurantId = 1 }));

            _mockOrderRepo.Verify(x => x.AddAsync(It.IsAny<Order>()), Times.Never);
        }

        /// <summary>
        /// Перевіряє успішне скасування замовлення за валідним ID.
        /// </summary>
        [Fact]
        public async Task CancelOrder_ValidId_ReturnsTrue()
        {

            var order = new Order { Id = 10, Status = OrderStatus.Created };
            _mockOrderRepo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(order);

            var result = await _service.CancelOrderAsync(10);

            Assert.True(result); 
            _mockOrderRepo.Verify(x => x.UpdateAsync(order), Times.Once);
        }

        /// <summary>
        /// Перевіряє, що неможливо скасувати замовлення, яке вже було доставлено.
        /// </summary>
        [Fact]
        public async Task CancelOrder_WhenAlreadyDelivered_ReturnsFalse()
        {
            var order = new Order { Id = 10, Status = OrderStatus.Delivered };
            _mockOrderRepo.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(order);

            var result = await _service.CancelOrderAsync(10);

            Assert.False(result);

            Assert.NotEqual(OrderStatus.Cancelled, order.Status);
        }

        /// <summary>
        /// Перевіряє, що метод повертає null, якщо замовлення не знайдено.
        /// </summary>
        [Fact]
        public async Task GetOrderById_WhenNotFound_ReturnsNull()
        {
            _mockOrderRepo.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Order?)null);

            var result = await _service.GetOrderByIdAsync(999);

            Assert.Null(result);
        }

        /// <summary>
        /// Перевіряє, що метод повертає DTO, якщо замовлення знайдено.
        /// </summary>
        [Fact]
        public async Task GetOrderById_WhenFound_ReturnsDto()
        {
            _mockOrderRepo.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(new Order { Id = 1 });

            var result = await _service.GetOrderByIdAsync(1);

            Assert.NotNull(result);
        }

        /// <summary>
        /// Перевіряє, що метод повертає непорожній список замовлень користувача.
        /// </summary>
        [Fact]
        public async Task GetUserOrders_ReturnsOrders_ListNotEmpty()
        {
            var orders = new List<Order>
            {
                new Order { Id = 1, CustomerId = 100 },
                new Order { Id = 2, CustomerId = 100 }
            };
            _mockOrderRepo.Setup(x => x.GetAllAsync()).ReturnsAsync(orders);

            var result = await _service.GetUserOrdersAsync(100);

            Assert.NotEmpty(result);
            Assert.Contains(result, o => o.Id == 1);
        }

        /// <summary>
        /// Перевіряє, що метод повертає порожній список, якщо замовлень немає.
        /// </summary>
        [Fact]
        public async Task GetUserOrders_WhenNoOrders_ReturnsEmpty()
        {
            _mockOrderRepo.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<Order>());

            var result = await _service.GetUserOrdersAsync(100);

            Assert.Empty(result);
        }

        /// <summary>
        /// Перевіряє, що при створенні замовлення в репозиторій передаються коректні дані.
        /// </summary>
        [Fact]
        public async Task CreateOrder_SavesCorrectData()
        {
            SetupRestaurantAndMenu(100);
            var customerId = 777;

            await _service.CreateOrderAsync(new CreateOrderDto
            {
                CustomerId = customerId,
                RestaurantId = 1,
                MenuItemIds = new List<int> { 1 }
            });

            _mockOrderRepo.Verify(x => x.AddAsync(It.Is<Order>(o => o.CustomerId == customerId)), Times.Once);
            _mockRestaurantRepo.Verify(x => x.GetByIdAsync(It.IsAny<int>()));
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