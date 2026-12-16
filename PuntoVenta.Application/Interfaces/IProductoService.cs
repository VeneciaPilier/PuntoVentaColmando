using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Application.Interfaces
{
    public interface IProductoService
    {
        Task<List<Producto>> ObtenerTodosAsync(string? buscar = null);
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Producto producto);
        Task ActualizarAsync(Producto producto);
        Task EliminarAsync(int id);
    }
}