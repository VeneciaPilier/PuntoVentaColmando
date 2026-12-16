using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;
using PuntoVenta.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure.Repositories
{
    /*Este repositorio permitirá:
- Consultar todas las categorías.
- Buscar una categoría por su ID.
- Registrar una categoría.
- Actualizar una categoría.
- Eliminar una categoría.
     * 
     */

    //Esto significa que nuestra clase implementa la interfaz ICategoriaRepository.
    public class CategoriaRepository : ICategoriaRepository
    {

        //Con esto tenemos acceso al contexto de Entity Framework para trabajar con las categorías.
        private readonly AppDbContext _context;

        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> ObtenerTodosAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Categoria?> ObtenerPorIdAsync(int id)
        {
            return await _context.Categorias
                // FirstOrDefaultAsync Busca la primera categoría que coincida con el ID proporcionado o devuelve null si no se encuentra ninguna.
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AgregarAsync(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();
        }


        //no pdemos eliminar una categoría si hay productos asociados a ella.
        public async Task EliminarAsync(Categoria categoria)
        {

            //Primero indicamos que queremos eliminar la categoría y después guardamos los cambios.
            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
        }
            // Comprueba si una categoría tiene productos asociados.
public async Task<bool> TieneProductosAsync(int id)
        {
            return await _context.Productos
                .AnyAsync(p => p.CategoriaId == id);
        }
    }
}