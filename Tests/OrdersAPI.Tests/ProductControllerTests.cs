using Microsoft.AspNetCore.Mvc;
using Moq;
using OrdersAPI.Controllers;
using OrdersAPI.DTOs;
using OrdersAPI.Services;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Tests.OrdersAPI.Tests
{
    public class ProductControllerTests
    {
        [Fact]
        public async Task Create_ReturnsCreated_WhenSuccessful()
        {
            var mock = new Mock<IProductService>();

            var input = new ProductCreateDto { Name = "Test", Price = 10m };
            var output = new ProductDto { Id = 1, Name = "Test", Price = 10m };

            mock.Setup(s => s.CreateAsync(input, It.IsAny<CancellationToken>()))
                .ReturnsAsync(output);

            var controller = new ProductController(mock.Object);

            var result = await controller.Create(input, CancellationToken.None);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(output, created.Value);
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_WhenInvalid()
        {
            var mock = new Mock<IProductService>();
            var controller = new ProductController(mock.Object);

            var bad1 = new ProductCreateDto { Name = "", Price = 10m };
            var bad2 = new ProductCreateDto { Name = "Ok", Price = -5m };

            Assert.IsType<BadRequestObjectResult>((await controller.Create(bad1, CancellationToken.None)).Result);
            Assert.IsType<BadRequestObjectResult>((await controller.Create(bad2, CancellationToken.None)).Result);
        }

        [Fact]
        public async Task GetAll_ReturnsOk()
        {
            var mock = new Mock<IProductService>();
            mock.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ProductDto>
                {
                    new ProductDto{ Id = 1, Name = "A", Price = 1m },
                    new ProductDto{ Id = 2, Name = "B", Price = 2m }
                });

            var controller = new ProductController(mock.Object);
            var result = await controller.GetAll(CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsType<List<ProductDto>>(ok.Value);
            Assert.Equal(2, list.Count);
        }

        [Fact]
        public async Task GetById_WorksCorrectly()
        {
            var mock = new Mock<IProductService>();
            mock.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ProductDto { Id = 1, Name = "Test", Price = 3m });

            mock.Setup(s => s.GetByIdAsync(2, It.IsAny<CancellationToken>()))
                .ReturnsAsync((ProductDto?)null);

            var controller = new ProductController(mock.Object);

            var found = await controller.GetById(1, CancellationToken.None);
            Assert.IsType<OkObjectResult>(found.Result);

            var missing = await controller.GetById(2, CancellationToken.None);
            Assert.IsType<NotFoundResult>(missing.Result);
        }

        [Fact]
        public async Task Delete_ReturnsCorrectStatusCodes()
        {
            var mock = new Mock<IProductService>();
            mock.Setup(s => s.DeleteAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            mock.Setup(s => s.DeleteAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var controller = new ProductController(mock.Object);

            Assert.IsType<NoContentResult>(await controller.Delete(1, CancellationToken.None));
            Assert.IsType<NotFoundResult>(await controller.Delete(2, CancellationToken.None));
        }
    }
}
