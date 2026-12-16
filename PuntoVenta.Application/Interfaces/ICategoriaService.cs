using PuntoVenta.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<Categoria>> ObtenerTodosAsync();
        Task<Categoria?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Categoria categoria);
        Task ActualizarAsync(Categoria categoria);
        Task EliminarAsync(int id);
    }
}