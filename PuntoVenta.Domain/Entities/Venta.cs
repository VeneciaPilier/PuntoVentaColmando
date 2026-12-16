using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Entities
{
    public class Venta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }
        public decimal Total { get; set; }

        public Cliente? Cliente { get; set; }
        /*ICollection:
        /*Es una colección que nos permite almacenar varios elementos.

        // este caso, permite que una venta tenga varios detalles.

        Por ejemplo, una venta puede contener:
 Detalle 1: Leche.
 Detalle 2: Pan.
Detalle 3: Jugo.

new List<DetalleVenta>() inicializa esa colección vacía para poder agregar detalles posteriormente.*/

        public ICollection<DetalleVenta> DetalleVenta { get; set; }
            = new List<DetalleVenta>();

        public Factura? Factura { get; set; }
    }
}
