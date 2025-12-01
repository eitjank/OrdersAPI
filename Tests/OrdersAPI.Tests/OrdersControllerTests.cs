using Microsoft.AspNetCore.Mvc;
using Moq;
using OrdersAPI.Controllers;
using OrdersAPI.DTOs;
using OrdersAPI.Models;
using OrdersAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.OrdersAPI.Tests
{
    public class OrdersControllerTests
    {

        [Fact]
        public async Task Create_ReturnsCreated_WhenSuccessful()
        {
            var mockOrderService = new Mock<IOrderService>();
            var dto = new OrderCreateDto { CustomerName = "C", Items = new List<OrderItemDto> { new() { ProductId = 1, Quantity = 2 } } };

            var createdOrder = new Order { Id = 42, CustomerName = "C", TotalPrice = 10m };
            var orderDto = new OrderDto
            {
                Id = 42,
                CustomerName = "C",
                TotalPrice = 10m,
                CreatedAt = DateTime.UtcNow,
                Items = new List<OrderItemDetailsDto>()
            };

            mockOrderService
                .Setup(s => s.CreateAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync((createdOrder, new List<int>()));

            mockOrderService
                .Setup(s => s.GetByIdAsync(42, It.IsAny<CancellationToken>()))
                .ReturnsAsync(orderDto);

            var controller = new OrdersController(mockOrderService.Object);

            var result = await controller.Create(dto, CancellationToken.None);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.GetById), created.ActionName);
            var returnedDto = Assert.IsType<OrderDto>(created.Value);
            Assert.Equal(42, returnedDto.Id);
            Assert.Equal("C", returnedDto.CustomerName);
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_WhenModelInvalid()
        {
            var mockOrderService = new Mock<IOrderService>();
            var dto = new OrderCreateDto { CustomerName = "", Items = new List<OrderItemDto>() };
            var controller = new OrdersController(mockOrderService.Object);
            controller.ModelState.AddModelError("CustomerName", "Required");

            var result = await controller.Create(dto, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_WhenProductsMissing()
        {
            var mockOrderService = new Mock<IOrderService>();
            var dto = new OrderCreateDto { CustomerName = "C", Items = new List<OrderItemDto> { new() { ProductId = 99, Quantity = 1 } } };

            mockOrderService
                .Setup(s => s.CreateAsync(dto, It.IsAny<CancellationToken>()))
                .ReturnsAsync((null, new List<int> { 99 }));

            var controller = new OrdersController(mockOrderService.Object);

            var result = await controller.Create(dto, CancellationToken.None);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenOrderDoesNotExist()
        {
            var mockOrderService = new Mock<IOrderService>();
            mockOrderService
                .Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((OrderDto?)null);

            var controller = new OrdersController(mockOrderService.Object);

            var result = await controller.GetById(1, CancellationToken.None);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithOrders()
        {
            var orders = new List<OrderDto>
            {
                new OrderDto { Id = 1, CustomerName = "A", TotalPrice = 10, CreatedAt = DateTime.UtcNow, Items = new List<OrderItemDetailsDto>() },
                new OrderDto { Id = 2, CustomerName = "B", TotalPrice = 20, CreatedAt = DateTime.UtcNow, Items = new List<OrderItemDetailsDto>() }
            };

            var mockOrderService = new Mock<IOrderService>();
            mockOrderService.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(orders);

            var controller = new OrdersController(mockOrderService.Object);

            var result = await controller.GetAll(CancellationToken.None);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedOrders = Assert.IsAssignableFrom<List<OrderDto>>(okResult.Value);
            Assert.Equal(2, returnedOrders.Count);
        }

    }
}