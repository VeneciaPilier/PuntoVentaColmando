using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Entities
{
    public class Factura
    {
        public int Id { get; set; }

        /*Por qué Numero es string?

        Porque el número de factura no contiene solamente números.También tiene letras y guiones.*/
        public string Numero { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int VentaId { get; set; }
        public decimal Total { get; set; }
        public Venta? Venta { get; set; }


    }
}
