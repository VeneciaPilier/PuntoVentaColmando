using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces.Repositories
{
    public interface IProductoRepository
    {
        Task<List<Producto>> ObtenerTodosAsync();

        Task<Producto?> ObtenerPorIdAsync(int id);

        Task AgregarAsync(Producto producto);

        Task ActualizarAsync(Producto producto);

        Task EliminarAsync(Producto producto);

        Task<bool> ExisteEnVentaAsync(int productoId);
    }
}