using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;

namespace PuntoVenta.Application.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Categoria>> ObtenerTodosAsync()
        {
            return await _repository.ObtenerTodosAsync();
        }

        public async Task<Categoria?> ObtenerPorIdAsync(int id)
        {
            return await _repository.ObtenerPorIdAsync(id);
        }

        public async Task AgregarAsync(Categoria categoria)
        {
            categoria.Nombre = categoria.Nombre.Trim();

            var categorias = await _repository.ObtenerTodosAsync();

            bool existe = categorias.Any(c =>
                string.Equals(
                    c.Nombre.Trim(),
                    categoria.Nombre,
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
            {
                throw new InvalidOperationException(
                    "Ya existe una categoría con ese nombre.");
            }

            await _repository.AgregarAsync(categoria);
        }

        public async Task ActualizarAsync(Categoria categoria)
        {
            categoria.Nombre = categoria.Nombre.Trim();

            var categorias = await _repository.ObtenerTodosAsync();

            bool existe = categorias.Any(c =>
                c.Id != categoria.Id &&
                string.Equals(
                    c.Nombre.Trim(),
                    categoria.Nombre,
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
            {
                throw new InvalidOperationException(
                    "Ya existe una categoría con ese nombre.");
            }

            await _repository.ActualizarAsync(categoria);
        }

        public async Task EliminarAsync(int id)
        {
            var categoria = await _repository.ObtenerPorIdAsync(id);

            if (categoria == null)
            {
                throw new InvalidOperationException(
                    "La categoría no existe.");
            }

            if (await _repository.TieneProductosAsync(id))
            {
                throw new InvalidOperationException(
                    "No se puede eliminar la categoría porque tiene productos asociados.");
            }

            await _repository.EliminarAsync(categoria);
        }
    }
}