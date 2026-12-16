using System.Collections.Generic;
using System.Linq;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Application.Services
{
    public class CategoriaService
    {
        private List<Categoria> categorias = new List<Categoria>();

        public void AgregarCategoria(Categoria categoria)
        {
            categorias.Add(categoria);
        }

        public List<Categoria> ObtenerCategorias()
        {
            return categorias;
        }

        public Categoria? BuscarCategoria(int id)
        { 
            return categorias.FirstOrDefault(c => c.Id == id);
        }

        public void EliminarCategoria(int id)
        {
            Categoria? categoria = BuscarCategoria(id);

            if (categoria != null)
            {
                categorias.Remove(categoria);
            }
        }
    }
}
