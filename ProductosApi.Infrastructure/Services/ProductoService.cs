using Microsoft.EntityFrameworkCore;
using ProductosApi.Domain.Entities;
using ProductosApi.Infrastructure.Data;
using ProductosApi.Domain.Interfaces;

namespace ProductosApi.Infrastructure.Services
{
    public class ProductoService : IProductoService
    {
        private readonly AppDbContext _context;

        public ProductoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product> InsertAsync(Product producto)
        {
            var entity = new Product
            {
                Name = producto.Name,
                Status = producto.Status,
                Stock = producto.Stock,
                Description = producto.Description,
                Price = producto.Price
            };

            _context.Products.Add(entity);
            await _context.SaveChangesAsync();

            producto.ProductId = entity.ProductId;
            return producto;
        }

        public async Task<Product?> UpdateAsync(int id, Product producto)
        {
            var entity = await _context.Products.FindAsync(id);
            if (entity == null) return null;

            entity.Name = producto.Name;
            entity.Status = producto.Status;
            entity.Stock = producto.Stock;
            entity.Description = producto.Description;
            entity.Price = producto.Price;

            await _context.SaveChangesAsync();

            producto.ProductId = entity.ProductId;
            return producto;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var entity = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id);
            if (entity == null) return null;

            return new Product
            {
                ProductId = entity.ProductId,
                Name = entity.Name,
                Status = entity.Status,
                Stock = entity.Stock,
                Description = entity.Description,
                Price = entity.Price
            };
        }
    }
}
