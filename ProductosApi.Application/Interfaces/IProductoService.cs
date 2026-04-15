using ProductosApi.Application.DTOs;

namespace ProductosApi.Application.Interfaces
{
    public interface IProductoService
    {
        Task<ProductoDto> CreateAsync(ProductoDto producto);
        Task<ProductoDto?> UpdateAsync(int id, ProductoDto producto);
        Task<ProductoDto?> GetByIdAsync(int id);
    }
}
