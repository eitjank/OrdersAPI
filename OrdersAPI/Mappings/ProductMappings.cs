using OrdersAPI.DTOs;
using OrdersAPI.Models;

namespace OrdersAPI.Mappings
{
    public static class ProductMappings
    {
        public static ProductDto ToDto(this Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };
        }

        public static Product ToEntity(this ProductCreateDto dto)
        {
            return new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };
        }
    }
}
