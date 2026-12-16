using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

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
            await _repository.AgregarAsync(categoria);
        }
        public async Task ActualizarAsync(Categoria categoria)
        {
            await _repository.ActualizarAsync(categoria);
        }
        public async Task EliminarAsync(int id)
        {
            var categoria = await _repository.ObtenerPorIdAsync(id);
            if (categoria == null)
            {
              throw new InvalidOperationException("La categoría no existe.");
            }
            if (await _repository.TieneProductosAsync(id))
            {
                throw new InvalidOperationException("No se puede eliminar la categoría porque tiene productos asociados.");
            }
            await _repository.EliminarAsync(categoria);
        }

    }
}
