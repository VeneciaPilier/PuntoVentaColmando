
using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Services;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;
using PuntoVenta.Application.Interfaces;
namespace PuntoVenta.Web.Controllers
{
    public class VentaController : Controller
    {
        private readonly IVentaService _ventaService;
        private readonly IClienteRepository _clienteRepository;
        private readonly IProductoRepository _productoRepository;

        public VentaController(
            IVentaService ventaService,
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

                return RedirectToAction("Factura", "Ventas",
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

        
    }
}