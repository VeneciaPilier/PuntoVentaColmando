using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Web.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IProductoService _productoService;
        private readonly ICategoriaService _categoriaService;

        public ProductosController(
            IProductoService productoService,
            ICategoriaService categoriaService)
        {
            _productoService = productoService;
            _categoriaService = categoriaService;
        }

        public async Task<IActionResult> Index(string? buscar)
        {
            var productos = await _productoService.ObtenerTodosAsync(buscar);

            ViewBag.Buscar = buscar;

            return View(productos);
        }

        public async Task<IActionResult> Details(int id)
        {
            var producto = await _productoService.ObtenerPorIdAsync(id);

            if (producto == null)
                return NotFound();

            var categoria = await _categoriaService
                .ObtenerPorIdAsync(producto.CategoriaId);

            ViewBag.NombreCategoria = categoria?.Nombre ?? "Sin categoría";

            return View(producto);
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
                await _productoService.AgregarAsync(producto);

                TempData["Mensaje"] = "Producto registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            await CargarCategorias();

            return View(producto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var producto = await _productoService.ObtenerPorIdAsync(id);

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
                await _productoService.ActualizarAsync(producto);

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
            try
            {
                await _productoService.EliminarAsync(id);

                TempData["Mensaje"] = "Producto eliminado correctamente.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCategorias()
        {
            var categorias = await _categoriaService.ObtenerTodosAsync();

            ViewBag.Categorias = new SelectList(
                categorias,
                "Id",
                "Nombre");
        }
    }
}