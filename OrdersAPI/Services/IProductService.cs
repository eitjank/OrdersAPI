using OrdersAPI.DTOs;
using OrdersAPI.Models;

namespace OrdersAPI.Services
{
    public interface IProductService
    {
        Task<ProductDto> CreateAsync(ProductCreateDto dto, CancellationToken ct = default);
        Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<ProductDto>> GetAllAsync(CancellationToken ct = default);
        Task<List<ProductDto>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
