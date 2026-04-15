using MediatR;
using ProductosApi.Application.DTOs;

namespace ProductosApi.Application.Commands
{
    public record InsertProductCommand(ProductoDto Producto) : IRequest<ProductoDto>;
}
