using MediatR;
using ProductosApi.Application.Commands;
using ProductosApi.Application.DTOs;
using ProductosApi.Domain.Entities;
using ProductosApi.Infrastructure.Data;
using System;

namespace ProductosApi.Application.Handlers
{
    public class InsertProductCommandHandler : IRequestHandler<InsertProductCommand, ProductoDto>
    {
        private readonly AppDbContext _context;

        public InsertProductCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductoDto> Handle(InsertProductCommand request, CancellationToken cancellationToken)
        {
            var entity = new Product
            {
                Name = request.Producto.Name,
                Status = request.Producto.Status,
                Stock = request.Producto.Stock,
                Description = request.Producto.Description,
                Price = request.Producto.Price
            };

            _context.Products.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            request.Producto.ProductId = entity.ProductId;
            return request.Producto;
        }
    }
}
