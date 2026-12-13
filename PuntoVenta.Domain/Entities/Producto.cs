using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Entities
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get;  set; } = string.Empty;
        public decimal Precio { get; set; }
        public int stock { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? categoria { get; set;  }

    }
}
