using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Application.Interfaces
{
    public interface IReporteService
    {
        Task<List<Venta>> VentasPorFechaAsync(
            DateTime desde, DateTime hasta);

        Task<List<Producto>> ProductosConPocoStockAsync();

        Task<List<(string Nombre, int Cantidad)>>
            ProductosMasVendidosAsync();
    }
}