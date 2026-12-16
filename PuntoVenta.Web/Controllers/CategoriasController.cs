using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Web.Views.ViewModels;

namespace PuntoVenta.Web.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly ICategoriaService _service;

        public CategoriasController(ICategoriaService service)
        {
            _service = service;
        }

        // Mostrar todas las categorías.
        public async Task<IActionResult> Index()
        {
            var categorias = await _service.ObtenerTodosAsync();

            return View(categorias);
        }

        // Mostrar los detalles de una categoría.
        public async Task<IActionResult> Details(int id)
        {
            var categoria = await _service.ObtenerPorIdAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoriaViewModel model)
        {
            if (ModelState.IsValid)
            {
                return View(model);
            }
            var categoria = new Categoria
            {

                Nombre = model.Nombre,
                Descripcion = model.Descripcion
            };
            await _service.AgregarAsync(categoria);
            TempData["Exito"] = "Categoría creada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var categoria = await _service.ObtenerPorIdAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            var model = new CategoriaViewModel
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoriaViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var categoria = await _service.ObtenerPorIdAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            categoria.Nombre = model.Nombre;
            categoria.Descripcion = model.Descripcion;
            await _service.ActualizarAsync(categoria);
            TempData["Exito"] = "Categoría actualizada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _service.ObtenerPorIdAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return View(categoria);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _service.EliminarAsync(id);
                TempData["Exito"] = "Categoría eliminada exitosamente.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));

        }
    }
}

    
