using System;
using Microsoft.EntityFrameworkCore;
using OrdersAPI.Data;
using OrdersAPI.DTOs;
using OrdersAPI.Services;
using OrdersAPI.Models;
using Xunit;

namespace Tests.OrdersAPI.Tests
{
    public class ProductServiceTests
    {
        private static AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateAsync_AddsProduct_AndReturnsCreatedDto()
        {
            using var db = CreateDbContext();
            var svc = new ProductService(db);

            var dto = new ProductCreateDto { Name = "TestProduct", Price = 12.5m };

            var created = await svc.CreateAsync(dto);

            Assert.NotNull(created);
            Assert.True(created.Id > 0);

            var persisted = await db.Products.FirstOrDefaultAsync(p => p.Id == created.Id);
            Assert.NotNull(persisted);
            Assert.Equal("TestProduct", persisted!.Name);
            Assert.Equal(12.5m, persisted.Price);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsDto_WhenExists()
        {
            using var db = CreateDbContext();

            db.Products.Add(new Product { Name = "Exists", Price = 3.3m });
            await db.SaveChangesAsync();

            var svc = new ProductService(db);
            var found = await svc.GetByIdAsync(1);

            Assert.NotNull(found);
            Assert.Equal("Exists", found!.Name);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllDtos()
        {
            using var db = CreateDbContext();

            db.Products.AddRange(
                new Product { Name = "A", Price = 1m },
                new Product { Name = "B", Price = 2m }
            );
            await db.SaveChangesAsync();

            var svc = new ProductService(db);

            var list = await svc.GetAllAsync();

            Assert.Equal(2, list.Count);
            Assert.Contains(list, p => p.Name == "A");
            Assert.Contains(list, p => p.Name == "B");
        }

        [Fact]
        public async Task DeleteAsync_RemovesProduct_ReturnsTrue()
        {
            using var db = CreateDbContext();
            db.Products.Add(new Product { Name = "ToDelete", Price = 5m });
            await db.SaveChangesAsync();

            var svc = new ProductService(db);
            var result = await svc.DeleteAsync(1);

            Assert.True(result);
            Assert.Null(await db.Products.FindAsync(1));
        }

        [Fact]
        public async Task DeleteAsync_NonExisting_ReturnsFalse()
        {
            using var db = CreateDbContext();
            var svc = new ProductService(db);

            var result = await svc.DeleteAsync(999);

            Assert.False(result);
        }
    }
}
