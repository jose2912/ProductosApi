using MediatR;
using ProductosApi.Application.DTOs;

namespace ProductosApi.Application.Commands
{
    // Este comando representa la acción de actualizar un producto
    public record UpdateProductCommand(int Id, ProductoDto Producto) : IRequest<ProductoDto?>;
}
