using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Web.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        // Mostrar todos los clientes.
        public async Task<IActionResult> Index()
        {
            var clientes = await _clienteService.ObtenerTodosAsync();

            return View(clientes);
        }

        // Mostrar los detalles de un cliente.
        public async Task<IActionResult> Details(int id)
        {
            var cliente = await _clienteService.ObtenerPorIdAsync(id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // Mostrar el formulario de creación.
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Registrar un nuevo cliente.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            if (!ModelState.IsValid)
                return View(cliente);

            cliente.Id = 0;

            try
            {
                await _clienteService.AgregarAsync(cliente);

                TempData["Mensaje"] =
                    "Cliente registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                MostrarErrorValidacion(ex.Message);

                return View(cliente);
            }
        }

        // Mostrar el formulario de edición.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var cliente = await _clienteService.ObtenerPorIdAsync(id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // Guardar los cambios del cliente.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Cliente cliente)
        {
            if (id != cliente.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(cliente);

            try
            {
                await _clienteService.ActualizarAsync(cliente);

                TempData["Mensaje"] =
                    "Cliente actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                MostrarErrorValidacion(ex.Message);

                return View(cliente);
            }
        }

        // Mostrar el error debajo del campo correspondiente.
        private void MostrarErrorValidacion(string mensaje)
        {
            if (mensaje.Contains("cédula/RNC"))
            {
                ModelState.AddModelError(
                    nameof(Cliente.CedulaRnc), mensaje);
            }
            else if (mensaje.Contains("teléfono"))
            {
                ModelState.AddModelError(
                    nameof(Cliente.Telefono), mensaje);
            }
            else
            {
                ModelState.AddModelError("", mensaje);
            }
        }

        // Eliminar un cliente.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _clienteService.EliminarAsync(id);

                TempData["Mensaje"] =
                    "Cliente eliminado correctamente.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}