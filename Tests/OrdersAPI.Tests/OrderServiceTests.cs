using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Moq;
using OrdersAPI.Data;
using OrdersAPI.DTOs;
using OrdersAPI.Models;
using OrdersAPI.Services;
using Xunit;

namespace Tests.OrdersAPI.Tests
{
    public class OrderServiceTests
    {
        private static AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateAsync_ReturnsMissingProductIds_WhenProductsMissing()
        {
            using var db = CreateDbContext();

            var dto = new OrderCreateDto
            {
                CustomerName = "ACME",
                Items = new List<OrderItemDto>
                {
                    new() { ProductId = 1, Quantity = 1 },
                    new() { ProductId = 2, Quantity = 2 }
                }
            };

            var mockProductService = new Mock<IProductService>();
            mockProductService
                .Setup(s => s.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ProductDto>
                {
                    new ProductDto { Id = 1, Name = "P1", Price = 10m }
                });

            var svc = new OrderService(db, mockProductService.Object);

            var (order, missing) = await svc.CreateAsync(dto, CancellationToken.None);

            Assert.Null(order);
            Assert.Single(missing);
            Assert.Contains(2, missing);
        }

        [Fact]
        public async Task CreateAsync_CalculatesTotal_AndPersistsOrder()
        {
            using var db = CreateDbContext();

            var dto = new OrderCreateDto
            {
                CustomerName = "Contoso",
                Items = new List<OrderItemDto>
                {
                    new() { ProductId = 1, Quantity = 2 }
                }
            };

            var mockProductService = new Mock<IProductService>();
            mockProductService
                .Setup(s => s.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ProductDto>
                {
                    new ProductDto { Id = 1, Name = "Widget", Price = 5.0m }
                });

            var svc = new OrderService(db, mockProductService.Object);

            var (order, missing) = await svc.CreateAsync(dto, CancellationToken.None);

            Assert.Empty(missing);
            Assert.NotNull(order);
            Assert.Equal(10.0m, order!.TotalPrice);

            var persisted = await db.Orders.Include(o => o.Items).FirstOrDefaultAsync();
            Assert.NotNull(persisted);
            Assert.Equal(order.Id, persisted!.Id);
            Assert.Equal(10.0m, persisted.TotalPrice);
        }

        [Fact]
        public async Task CreateAsync_WithDuplicateProductIds_SumsQuantitiesCorrectly()
        {
            using var db = CreateDbContext();

            var dto = new OrderCreateDto
            {
                CustomerName = "DupTest",
                Items = new List<OrderItemDto>
                {
                    new() { ProductId = 1, Quantity = 1 },
                    new() { ProductId = 1, Quantity = 3 }
                }
            };

            var mockProductService = new Mock<IProductService>();
            mockProductService
                .Setup(s => s.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ProductDto>
                {
                    new ProductDto { Id = 1, Name = "Multi", Price = 2.0m }
                });

            var svc = new OrderService(db, mockProductService.Object);

            var (order, missing) = await svc.CreateAsync(dto, CancellationToken.None);

            Assert.Empty(missing);
            Assert.NotNull(order);
            Assert.Equal(8.0m, order!.TotalPrice);

            var persisted = await db.Orders.Include(o => o.Items).FirstOrDefaultAsync();
            Assert.NotNull(persisted);

            Assert.Equal(2, persisted!.Items.Count);
        }

        [Fact]
        public async Task CreateAsync_TrimsCustomerName_BeforePersist()
        {
            using var db = CreateDbContext();

            var dto = new OrderCreateDto
            {
                CustomerName = "  TrimMe  ",
                Items = new List<OrderItemDto>
                {
                    new() { ProductId = 1, Quantity = 1 }
                }
            };

            var mockProductService = new Mock<IProductService>();
            mockProductService
                .Setup(s => s.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ProductDto>
                {
                    new ProductDto { Id = 1, Name = "Whatever", Price = 1.0m }
                });

            var svc = new OrderService(db, mockProductService.Object);

            var (order, missing) = await svc.CreateAsync(dto, CancellationToken.None);

            Assert.Empty(missing);
            Assert.NotNull(order);
            Assert.Equal("TrimMe", order!.CustomerName);

            var persisted = await db.Orders.FirstOrDefaultAsync();
            Assert.NotNull(persisted);
            Assert.Equal("TrimMe", persisted!.CustomerName);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsOrders_InDescendingCreatedAtOrder()
        {
            using var db = CreateDbContext();

            var older = new Order
            {
                CustomerName = "Old",
                CreatedAt = DateTime.UtcNow.AddHours(-1),
                Items = new List<OrderItem> { new() { ProductId = 1, Quantity = 1 } },
                TotalPrice = 1m
            };

            var newer = new Order
            {
                CustomerName = "New",
                CreatedAt = DateTime.UtcNow,
                Items = new List<OrderItem> { new() { ProductId = 1, Quantity = 2 } },
                TotalPrice = 2m
            };

            db.Orders.AddRange(older, newer);
            await db.SaveChangesAsync();

            var mockProductService = new Mock<IProductService>();
            mockProductService
                .Setup(s => s.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ProductDto>
                {
                    new ProductDto { Id = 1, Name = "Product1", Price = 1m }
                });

            var svc = new OrderService(db, mockProductService.Object);

            var list = await svc.GetAllAsync(CancellationToken.None);

            Assert.Equal(2, list.Count);
            Assert.Equal("New", list[0].CustomerName);
            Assert.Equal("Old", list[1].CustomerName);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsOrder_WhenExists()
        {
            using var db = CreateDbContext();

            var order = new Order
            {
                CustomerName = "FindMe",
                CreatedAt = DateTime.UtcNow,
                Items = new List<OrderItem> { new() { ProductId = 1, Quantity = 1 } },
                TotalPrice = 5m
            };

            db.Orders.Add(order);
            await db.SaveChangesAsync();

            var mockProductService = new Mock<IProductService>();
            mockProductService
                .Setup(s => s.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ProductDto>
                {
                    new ProductDto { Id = 1, Name = "Product1", Price = 5m }
                });

            var svc = new OrderService(db, mockProductService.Object);

            var found = await svc.GetByIdAsync(order.Id, CancellationToken.None);

            Assert.NotNull(found);
            Assert.Equal("FindMe", found!.CustomerName);
            Assert.Equal(order.Id, found.Id);
        }
    }
}