using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;

namespace PuntoVenta.Application.Services
{
    public class ReporteService : IReporteService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IProductoRepository _productoRepository;

        public ReporteService(
            IVentaRepository ventaRepository,
            IProductoRepository productoRepository)
        {
            _ventaRepository = ventaRepository;
            _productoRepository = productoRepository;
        }

        // Ventas por rango de fechas
        public async Task<List<Venta>> VentasPorFechaAsync(
            DateTime desde, DateTime hasta)
        {
            var ventas = await _ventaRepository.ObtenerTodosAsync();

            return ventas
                .Where(v => !v.Anulada &&
                    v.Fecha.Date >= desde.Date &&
                    v.Fecha.Date <= hasta.Date)
                .OrderByDescending(v => v.Fecha)
                .ToList();
        }

        // Productos con 5 unidades o menos
        public async Task<List<Producto>> ProductosConPocoStockAsync()
        {
            var productos = await _productoRepository.ObtenerTodosAsync();

            return productos
                .Where(p => p.Stock <= 5)
                .OrderBy(p => p.Stock)
                .ToList();
        }

        // Productos más vendidos
        public async Task<List<(string Nombre, int Cantidad)>>
            ProductosMasVendidosAsync()
        {
            var ventas = await _ventaRepository.ObtenerTodosAsync();

            var productos = await _productoRepository.ObtenerTodosAsync();

            return ventas
                .Where(v => !v.Anulada)
                .SelectMany(v => v.DetalleVenta)
                .GroupBy(d => d.ProductoId)
                .Select(g => (
                    Nombre: productos
                        .FirstOrDefault(p => p.Id == g.Key)?.Nombre
                        ?? "Producto desconocido",
                    Cantidad: g.Sum(d => d.Cantidad)
                ))
                .OrderByDescending(p => p.Cantidad)
                .Take(5)
                .ToList();
        }
    }
}