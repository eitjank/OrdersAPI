using Microsoft.EntityFrameworkCore;
using OrdersAPI.Data;
using OrdersAPI.DTOs;
using OrdersAPI.Mappings;

namespace OrdersAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;
        public ProductService(AppDbContext db) => _db = db;

        public async Task<ProductDto> CreateAsync(ProductCreateDto dto, CancellationToken ct = default)
        {
            var entity = dto.ToEntity();

            _db.Products.Add(entity);
            await _db.SaveChangesAsync(ct);

            return entity.ToDto();
        }

        public async Task<List<ProductDto>> GetAllAsync(CancellationToken ct = default)
        {
            return await _db.Products
                .Select(p => p.ToDto())
                .ToListAsync(ct);
        }

        public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var entity = await _db.Products.FindAsync(new object[] { id }, ct);
            return entity?.ToDto();
        }

        public async Task<List<ProductDto>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
        {
            return await _db.Products
                .Where(p => ids.Contains(p.Id))
                .Select(p => p.ToDto())
                .ToListAsync(ct);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var p = await _db.Products.FindAsync(new object[] { id }, ct);
            if (p == null) return false;

            _db.Products.Remove(p);
            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}
