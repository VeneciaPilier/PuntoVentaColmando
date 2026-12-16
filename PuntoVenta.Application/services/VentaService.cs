using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;
using PuntoVenta.Application.Interfaces;
namespace PuntoVenta.Application.Services
{
    public class VentaService : IVentaService
    {
        public async Task AnularVentaAsync(int id)
        {
            await _unitOfWork.IniciarTransaccionAsync();

            try
            {
                var venta = await _ventaRepository.ObtenerPorIdAsync(id);

                if (venta == null)
                    throw new InvalidOperationException("La venta no existe.");

                if (venta.Anulada)
                    throw new InvalidOperationException("Esta venta ya fue anulada.");

                venta.Anulada = true;
                venta.FechaAnulacion = DateTime.Now;

                await _unitOfWork.GuardarCambiosAsync();

                foreach (var grupo in venta.DetalleVenta.GroupBy(d => d.ProductoId))
                {
                    var producto = await _productoRepository
                        .ObtenerPorIdAsync(grupo.Key);

                    if (producto == null)
                        throw new InvalidOperationException("El producto no existe.");

                    producto.Stock += grupo.Sum(d => d.Cantidad);

                    await _productoRepository.ActualizarAsync(producto);
                }

                await _unitOfWork.GuardarCambiosAsync();
                await _unitOfWork.ConfirmarTransaccionAsync();
            }
            catch
            {
                await _unitOfWork.RevertirTransaccionAsync();
                throw;
            }
        }
        private readonly IVentaRepository _ventaRepository;
        private readonly IDetalleVentaRepository _detalleRepository;
        private readonly IFacturaRepository _facturaRepository;
        private readonly IProductoRepository _productoRepository;


        private readonly IUnitOfWork _unitOfWork;
        public VentaService(
            IVentaRepository ventaRepository,
            IDetalleVentaRepository detalleRepository,
            IFacturaRepository facturaRepository,
            IProductoRepository productoRepository,
IUnitOfWork unitOfWork)
        {
            _ventaRepository = ventaRepository;
            _detalleRepository = detalleRepository;
            _facturaRepository = facturaRepository;
            _productoRepository = productoRepository;
            _unitOfWork = unitOfWork;
        }
        
        public async Task<List<Venta>> ObtenerTodosAsync()
        {
            return await _ventaRepository.ObtenerTodosAsync();
        }

        public async Task<Venta?> ObtenerPorIdAsync(int id)
        {
            return await _ventaRepository.ObtenerPorIdAsync(id);
        }

        public async Task<Factura?> ObtenerFacturaAsync(int id)
        {
            return await _facturaRepository.ObtenerPorIdAsync(id);
        }

        public bool TieneProductos(int cantidadProductos)
        {
            return cantidadProductos > 0;
        }

        public bool CantidadValida(int cantidad)
        {
            return cantidad > 0;
        }

        public bool HayStock(int cantidadSolicitada, int stockDisponible)
        {
            return cantidadSolicitada > 0 &&
                   cantidadSolicitada <= stockDisponible;
        }

        public decimal CalcularSubtotal(decimal precio, int cantidad)
        {
            return precio * cantidad;
        }

        public decimal CalcularTotal(List<decimal> subtotales)
        {
            return subtotales.Sum();
        }

        // Registrar una venta completa
        public async Task<Factura> RegistrarVentaAsync(
            int clienteId,
            List<DetalleVenta> detalles)
        {
            if (clienteId <= 0)
                throw new Exception("Debe seleccionar un cliente.");

            if (!TieneProductos(detalles.Count))
                throw new Exception("Debe agregar al menos un producto.");

            if (detalles.Any(d => d.Cantidad <= 0))
                throw new Exception("La cantidad de cada producto debe ser mayor que cero.");

            await _unitOfWork.IniciarTransaccionAsync();

            try
            {
                var productos = new Dictionary<int, Producto>();

                // Comprobar el inventario
                foreach (var grupo in detalles.GroupBy(d => d.ProductoId))
                {
                    int cantidadTotal = grupo.Sum(d => d.Cantidad);

                    if (!CantidadValida(cantidadTotal))
                        throw new Exception("La cantidad debe ser mayor que cero.");

                    var producto = await _productoRepository
                        .ObtenerPorIdAsync(grupo.Key);

                    if (producto == null)
                        throw new Exception("Uno de los productos no existe.");

                    if (!HayStock(cantidadTotal, producto.Stock))
                        throw new Exception(
                            $"No hay suficiente inventario de {producto.Nombre}.");

                    productos.Add(producto.Id, producto);
                }

                foreach (var detalle in detalles)
                {
                    var producto = productos[detalle.ProductoId];

                    detalle.PrecioUnitario = producto.Precio;

                    detalle.Subtotal = CalcularSubtotal(
                        producto.Precio,
                        detalle.Cantidad);
                }

                decimal total = CalcularTotal(
                    detalles.Select(d => d.Subtotal).ToList());

                var venta = new Venta
                {
                    Fecha = DateTime.Now,
                    ClienteId = clienteId,
                    Total = total
                };

                await _ventaRepository.AgregarAsync(venta);

                // Guardar para obtener el Id de la venta
                await _unitOfWork.GuardarCambiosAsync();

                // Asociar los detalles a la venta
                foreach (var detalle in detalles)
                {
                    detalle.VentaId = venta.Id;
                }

                await _detalleRepository.AgregarVariosAsync(detalles);

                // Descontar el inventario
                foreach (var grupo in detalles.GroupBy(d => d.ProductoId))
                {
                    var producto = productos[grupo.Key];

                    producto.Stock -= grupo.Sum(d => d.Cantidad);

                    await _productoRepository.ActualizarAsync(producto);
                }

                // Generar el número consecutivo de factura
                string ultimoNumero =
                    await _facturaRepository.ObtenerUltimoNumeroAsync();

                int.TryParse(
                    ultimoNumero.Replace("FAC-", ""),
                    out int ultimo);

                string nuevoNumero = $"FAC-{ultimo + 1:D6}";

                // Crear la factura
                var factura = new Factura
                {
                    Numero = nuevoNumero,
                    Fecha = DateTime.Now,
                    VentaId = venta.Id,
                    Total = total
                };

                await _facturaRepository.AgregarAsync(factura);

                // Guardar y confirmar toda la operación
                await _unitOfWork.GuardarCambiosAsync();

                await _unitOfWork.ConfirmarTransaccionAsync();

                return factura;
            }
            catch
            {
                await _unitOfWork.RevertirTransaccionAsync();
                throw;
            }
        }


    }
}