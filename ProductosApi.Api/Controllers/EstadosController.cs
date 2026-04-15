using Microsoft.AspNetCore.Mvc;
using ProductosApi.Application.Interfaces;

namespace ProductosApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadosController : ControllerBase
    {
        private readonly IEstadoCacheService _estadoCache;

        public EstadosController(IEstadoCacheService estadoCache)
        {
            _estadoCache = estadoCache;
        }

        // GET api/estados
        [HttpGet]
        public IActionResult GetEstados()
        {
            var estados = _estadoCache.GetEstados();
            return Ok(estados);
        }
    }
}
