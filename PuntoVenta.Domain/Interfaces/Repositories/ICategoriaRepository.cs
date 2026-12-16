using PuntoVenta.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Interfaces.Repositories
{
    public interface ICategoriaRepository
    {
        Task<List<Categoria>> ObtenerTodosAsync();

        /*ignifica que queremos buscar una categoría utilizando su identificador.
        //Por ejemplo, imaginemos que tenemos:
        Id Nombre
        1   Bebidas
        2	Snacks
        3	Lácteos
        Cuando llamemos al método:ObtenerPorIdAsync(2);
        Estaremos solicitando la categoría cuyo identificador es 2.

        el signo ? es orque:uede ocurrir que busquemos un identificador que no exista.
        Por ejemplo, si buscamos la categoría 10 y no está registrada, el método puede devolver null.
        Es decir, no encontró ninguna categoría.
        
        
        */

        Task<Categoria?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Categoria categoria);
        Task ActualizarAsync(Categoria categoria);
        Task EliminarAsync(Categoria categoria);
        Task<bool> TieneProductosAsync(int id);




    }
}
