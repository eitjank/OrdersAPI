using OrdersAPI.DTOs;
using OrdersAPI.Models;

namespace OrdersAPI.Mappings
{
    public static class OrderMappings
    {
        public static Order ToEntity(this OrderCreateDto dto)
        {
            return new Order
            {
                CustomerName = dto.CustomerName.Trim(),
                CreatedAt = DateTime.UtcNow,
                Items = dto.Items
                    .Select(i => new OrderItem
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity
                    })
                    .ToList()
            };
        }

        public static OrderDto ToDto(this Order order, IEnumerable<ProductDto> products)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                CreatedAt = order.CreatedAt,
                TotalPrice = order.TotalPrice,
                Items = order.Items.Select(i =>
                {
                    var product = products.First(p => p.Id == i.ProductId);
                    return new OrderItemDetailsDto
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        ProductName = product.Name,
                        ProductPrice = product.Price
                    };
                }).ToList()
            };
        }
    }

}
