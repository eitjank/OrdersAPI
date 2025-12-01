using Microsoft.EntityFrameworkCore;
using OrdersAPI.Data;
using OrdersAPI.DTOs;
using OrdersAPI.Mappings;
using OrdersAPI.Models;

namespace OrdersAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _db;
        private readonly IProductService _productService;

        public OrderService(AppDbContext db, IProductService productService)
        {
            _db = db;
            _productService = productService;
        }

        public async Task<(Order? Order, List<int> MissingProductIds)> CreateAsync(OrderCreateDto dto, CancellationToken ct = default)
        {
            var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _productService.GetByIdsAsync(productIds, ct);

            var missing = productIds.Except(products.Select(p => p.Id)).ToList();
            if (missing.Any()) return (null, missing);

            decimal total = 0m;
            var items = new List<OrderItem>();
            foreach (var it in dto.Items)
            {
                var product = products.First(p => p.Id == it.ProductId);
                total += product.Price * it.Quantity;

                items.Add(new OrderItem { ProductId = it.ProductId, Quantity = it.Quantity });
            }

            var order = new Order
            {
                CustomerName = dto.CustomerName.Trim(),
                CreatedAt = DateTime.UtcNow,
                Items = items,
                TotalPrice = total
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync(ct);

            return (order, new List<int>());
        }

        public async Task<List<OrderDto>> GetAllAsync(CancellationToken ct)
        {
            var orders = await _db.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync(ct);

            var allProductIds = orders
                .SelectMany(o => o.Items.Select(i => i.ProductId))
                .Distinct()
                .ToList();

            var products = await _productService.GetByIdsAsync(allProductIds, ct);

            return orders.Select(o => o.ToDto(products)).ToList();
        }

        public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken ct)
        {
            var order = await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id, ct);

            if (order == null) return null;

            var productIds = order.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _productService.GetByIdsAsync(productIds, ct);

            return order.ToDto(products);
        }
    }
}
