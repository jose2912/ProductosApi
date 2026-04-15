using Microsoft.Extensions.Caching.Memory;
using ProductosApi.Domain.Interfaces;

namespace ProductosApi.Infrastructure.Services
{
    public class EstadoCacheService : IEstadoCacheService
    {
        private readonly IMemoryCache _cache;
        private static readonly Dictionary<int, string> _estadosBase = new()
        {
            { 1, "Active" },
            { 0, "Inactive" }
        };

        public EstadoCacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public string GetStatusName(int status)
        {
            // Guardar en caché por 5 minutos
            var estados = _cache.GetOrCreate("EstadosProducto", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return _estadosBase;
            });

            return estados.ContainsKey(status) ? estados[status] : "Unknown";
        }
    }
}
