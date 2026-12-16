using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Web.Models;
using PuntoVenta.Application.Interfaces;
using System.Diagnostics;

namespace PuntoVenta.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IReporteService _reporteService;

        public HomeController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }

        public async Task<IActionResult> Panel(
            DateTime? desde, DateTime? hasta)
        {
            DateTime fechaDesde = desde ?? DateTime.Today;
            DateTime fechaHasta = hasta ?? DateTime.Today;

            if (fechaDesde.Date > fechaHasta.Date)
            {
                ViewBag.Error =
                    "La fecha inicial no puede ser mayor que la final.";
            }

            var ventas = await _reporteService
                .VentasPorFechaAsync(fechaDesde, fechaHasta);

            ViewBag.Desde = fechaDesde.ToString("yyyy-MM-dd");
            ViewBag.Hasta = fechaHasta.ToString("yyyy-MM-dd");

            ViewBag.Ventas = ventas;
            ViewBag.TotalVentas = ventas.Count;
            ViewBag.TotalVendido = ventas.Sum(v => v.Total);

            ViewBag.PocoStock = await _reporteService
                .ProductosConPocoStockAsync();

            ViewBag.MasVendidos = await _reporteService
                .ProductosMasVendidosAsync();

            return View();
        }
    }
}