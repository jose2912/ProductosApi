using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductosApi.Application.DTOs;
using ProductosApi.Application.Commands;
using ProductosApi.Application.Queries;

namespace ProductosApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // POST api/productos
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductoDto producto)
        {
            var result = await _mediator.Send(new InsertProductCommand(producto));
            return CreatedAtAction(nameof(GetById), new { id = result.ProductId }, result);
        }

        // PUT api/productos/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductoDto producto)
        {
            var result = await _mediator.Send(new UpdateProductCommand(id, producto));
            if (result == null) return NotFound();
            return Ok(result);
        }

        // GET api/productos/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetProductByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}
