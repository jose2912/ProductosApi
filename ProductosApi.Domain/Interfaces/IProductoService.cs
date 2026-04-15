using ProductosApi.Domain.Entities;

namespace ProductosApi.Domain.Interfaces
{
    public interface IProductoService
    {
        Task<Product?> GetByIdAsync(int id);
        Task<Product> InsertAsync(Product producto);
        Task<Product?> UpdateAsync(int id, Product producto);
    }
}
