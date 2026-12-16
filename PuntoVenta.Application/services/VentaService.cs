using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;

namespace PuntoVenta.Application.Services
{
    public class VentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IDetalleVentaRepository _detalleRepository;
        private readonly IFacturaRepository _facturaRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly unitOfWork _unitOfWork;

        public VentaService(
            IVentaRepository ventaRepository,
            IDetalleVentaRepository detalleRepository,
            IFacturaRepository facturaRepository,
            IProductoRepository productoRepository,
            UnitOfWork unitOfWork)
        {
            _ventaRepository = ventaRepository;
            _detalleRepository = detalleRepository;
            _facturaRepository = facturaRepository;
            _productoRepository = productoRepository;
            _unitOfWork = unitOfWork;
        }

        // Validaciones y cálculos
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

                // Calcular los detalles y el total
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

                // Crear la venta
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

        private class unitOfWork
        {
            internal async Task ConfirmarTransaccionAsync()
            {
                throw new NotImplementedException();
            }

            internal async Task GuardarCambiosAsync()
            {
                throw new NotImplementedException();
            }

            internal async Task IniciarTransaccionAsync()
            {
                throw new NotImplementedException();
            }

            internal async Task RevertirTransaccionAsync()
            {
                throw new NotImplementedException();
            }

            public static implicit operator unitOfWork(UnitOfWork v)
            {
                throw new NotImplementedException();
            }
        }
    }
}