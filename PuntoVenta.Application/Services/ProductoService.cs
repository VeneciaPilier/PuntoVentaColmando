using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;

namespace PuntoVenta.Application.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public async Task<List<Producto>> ObtenerTodosAsync(string? buscar = null)
        {
            var productos = await _productoRepository.ObtenerTodosAsync();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                productos = productos
                    .Where(p => p.Nombre.Contains(
                        buscar,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return productos;
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _productoRepository.ObtenerPorIdAsync(id);
        }

        public async Task AgregarAsync(Producto producto)
        {
            await _productoRepository.AgregarAsync(producto);
        }

        public async Task ActualizarAsync(Producto producto)
        {
            await _productoRepository.ActualizarAsync(producto);
        }

        public async Task EliminarAsync(int id)
        {
            var producto = await _productoRepository.ObtenerPorIdAsync(id);

            if (producto == null)
                throw new InvalidOperationException(
                    "El producto no existe.");

            if (await _productoRepository.ExisteEnVentaAsync(id))
                throw new InvalidOperationException(
                    "No se puede eliminar este producto porque ya está asociado a una venta.");

            await _productoRepository.EliminarAsync(producto);
        }
    }
}