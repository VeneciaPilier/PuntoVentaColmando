using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;

namespace PuntoVenta.Web.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;

        public ProductosController(
            IProductoRepository productoRepository,
            ICategoriaRepository categoriaRepository)
        {
            _productoRepository = productoRepository;
            _categoriaRepository = categoriaRepository;
        }

        public async Task<IActionResult> Index(string? buscar)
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

            ViewBag.Buscar = buscar;

            return View(productos);
        }

        public async Task<IActionResult> Create()
        {
            await CargarCategorias();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                await _productoRepository.AgregarAsync(producto);

                TempData["Mensaje"] = "Producto registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            await CargarCategorias();
            return View(producto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var producto = await _productoRepository.ObtenerPorIdAsync(id);

            if (producto == null)
                return NotFound();

            await CargarCategorias();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _productoRepository.ActualizarAsync(producto);

                TempData["Mensaje"] = "Producto actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            await CargarCategorias();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _productoRepository.ObtenerPorIdAsync(id);

            if (producto == null)
                return NotFound();

            if (await _productoRepository.ExisteEnVentaAsync(id))
            {
                TempData["Error"] =
                    "No se puede eliminar este producto porque ya está asociado a una venta.";

                return RedirectToAction(nameof(Index));
            }

            await _productoRepository.EliminarAsync(producto);

            TempData["Mensaje"] = "Producto eliminado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCategorias()
        {
            var categorias = await _categoriaRepository.ObtenerTodosAsync();

            ViewBag.Categorias = new SelectList(
                categorias,
                "Id",
                "Nombre");
        }
    }
}