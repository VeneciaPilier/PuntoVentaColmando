using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Interfaces;

namespace PuntoVenta.Web.Controllers
{
    public class VentasController : Controller
    {
        private readonly IVentaService _ventaService;

        public VentasController(IVentaService ventaService)
        {
            _ventaService = ventaService;
        }

        public async Task<IActionResult> Index()
        {
            var ventas = await _ventaService.ObtenerTodosAsync();

            return View(ventas);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var venta = await _ventaService.ObtenerPorIdAsync(id);

            if (venta == null)
                return NotFound();

            return View(venta);
        }

        public async Task<IActionResult> Factura(int id)
        {
            var factura = await _ventaService.ObtenerFacturaAsync(id);

            if (factura == null)
                return NotFound();

            return View(factura);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(int id)
        {
            try
            {
                await _ventaService.AnularVentaAsync(id);

                TempData["Exito"] =
                    "Venta anulada correctamente. El stock fue devuelto.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo anular la venta.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}