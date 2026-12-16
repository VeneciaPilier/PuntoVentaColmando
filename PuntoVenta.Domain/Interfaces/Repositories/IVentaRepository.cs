using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces.Repositories
{
    public interface IVentaRepository
    {
        Task AgregarAsync(Venta venta);

        Task<Venta?> ObtenerPorIdAsync(int id);

        Task<List<Venta>> ObtenerTodosAsync();
    }
}