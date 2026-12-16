using System;
using System.Collections.Generic;

namespace PuntoVenta.Domain.Entities
{
    public class Venta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }
        public decimal Total { get; set; }

        public bool Anulada { get; set; } = false;
        public DateTime? FechaAnulacion { get; set; }

        public Cliente? Cliente { get; set; }

        public ICollection<DetalleVenta> DetalleVenta { get; set; }
            = new List<DetalleVenta>();

        public Factura? Factura { get; set; }
    }
}