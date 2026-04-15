namespace ProductosApi.Application.Interfaces
{
    public interface IEstadoCacheService
    {
        Dictionary<int, string> GetEstados();
    }
}
