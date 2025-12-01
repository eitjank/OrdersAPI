using OrdersAPI.DTOs;
using OrdersAPI.Models;

namespace OrdersAPI.Services
{
    public interface IOrderService
    {
        Task<(Order? Order, List<int> MissingProductIds)> CreateAsync(OrderCreateDto dto, CancellationToken ct = default);

        Task<List<OrderDto>> GetAllAsync(CancellationToken ct = default);
        Task<OrderDto?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
