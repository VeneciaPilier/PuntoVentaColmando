using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces.Repositories
{
    public interface IDetalleVentaRepository
    {
        Task AgregarVariosAsync(List<DetalleVenta> detalles);

        Task<List<DetalleVenta>> ObtenerPorVentaAsync(int ventaId);
    }
}