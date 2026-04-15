using Microsoft.Extensions.Caching.Memory;

namespace ProductosApi.Infrastructure.Services
{
    public interface IProductStatusCache
    {
        string GetStatusName(int status);
    }

    public class ProductStatusCache : IProductStatusCache
    {
        private readonly IMemoryCache _cache;

        public ProductStatusCache(IMemoryCache cache)
        {
            _cache = cache;
        }

        public string GetStatusName(int status)
        {
            var dict = _cache.GetOrCreate("ProductStatuses", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return new Dictionary<int, string>
                {
                    { 1, "Active" },
                    { 0, "Inactive" }
                };
            });

            return dict.TryGetValue(status, out var name) ? name : "Unknown";
        }
    }
}
