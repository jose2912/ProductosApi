using MediatR;
using ProductosApi.Application.DTOs;

namespace ProductosApi.Application.Queries
{
    // Este query representa la acción de obtener un producto por su Id
    public record GetProductByIdQuery(int Id) : IRequest<ProductoDto?>;
}
