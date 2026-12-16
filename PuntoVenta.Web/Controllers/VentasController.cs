using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Web.Controllers
{
    public class VentasController : Controller
    {
        private readonly AppDbContext _context;

        public VentasController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.DetalleVenta)
                .ThenInclude(d => d.Producto)
                .ToListAsync();

            return View(ventas);
        }

        public IActionResult Detalle(int id)
        {
            var venta = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.DetalleVenta)
                .ThenInclude(d => d.Producto)
                .FirstOrDefault(v => v.Id == id);

            if (venta == null)
                return NotFound();

            return View(venta);
        }
    }
}

