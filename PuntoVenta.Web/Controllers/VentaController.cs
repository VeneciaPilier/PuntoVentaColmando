
using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Services;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;

namespace PuntoVenta.Web.Controllers
{
    public class VentaController : Controller
    {
        private readonly VentaService _ventaService;
        private readonly IClienteRepository _clienteRepository;
        private readonly IProductoRepository _productoRepository;

        public VentaController(
            VentaService ventaService,
            IClienteRepository clienteRepository,
            IProductoRepository productoRepository)
        {
            _ventaService = ventaService;
            _clienteRepository = clienteRepository;
            _productoRepository = productoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarDatos();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Crear(
            int clienteId,
            List<DetalleVenta> detalles)
        {
            try
            {
                var factura = await _ventaService.RegistrarVentaAsync(
                    clienteId, detalles);

                return RedirectToAction("Confirmacion",
                    new { id = factura.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                await CargarDatos();
                return View();
            }
        }

        private async Task CargarDatos()
        {
            ViewBag.Clientes = await _clienteRepository.ObtenerTodosAsync();
            ViewBag.Productos = await _productoRepository.ObtenerTodosAsync();
        }

        public IActionResult Confirmacion(int id)
        {
            return Content($"Venta registrada. Factura: {id}");
        }
    }
}