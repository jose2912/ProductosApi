using MediatR;
using ProductosApi.Application.DTOs;
using ProductosApi.Application.Queries;
using ProductosApi.Domain.Interfaces;

namespace ProductosApi.Application.Handlers
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductoDto?>
    {
        private readonly IProductRepository _repository;

        public GetProductByIdQueryHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductoDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id);

            if (product == null) return null;

            return new ProductoDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Status = product.Status,
                Stock = product.Stock,
                Description = product.Description,
                Price = product.Price
            };
        }
    }
}
