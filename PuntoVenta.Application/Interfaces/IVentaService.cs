using PuntoVenta.Domain.Entities;


namespace PuntoVenta.Application.Interfaces
{
    public interface IVentaService
    {
        Task AnularVentaAsync(int id);
        Task<List<Venta>> ObtenerTodosAsync();

        Task<Venta?> ObtenerPorIdAsync(int id);

        Task<Factura?> ObtenerFacturaAsync(int id);

        Task<Factura> RegistrarVentaAsync(
            int clienteId,
            List<DetalleVenta> detalles);
    }
}