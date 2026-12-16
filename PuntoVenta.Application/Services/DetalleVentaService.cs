using System.Collections.Generic;
using System.Linq;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Application.Services
{
    public class DetalleVentaService
    {
        private List<DetalleVenta> detalles = new List<DetalleVenta>();

        public void AgregarDetalle(DetalleVenta detalle)
        {
            detalles.Add(detalle);
        }

        public List<DetalleVenta> ObtenerDetalles()
        {
            return detalles;
        }

        public List<DetalleVenta> ObtenerDetallesPorVenta(int ventaId)
        {
            return detalles
                .Where(d => d.VentaId == ventaId)
                .ToList();
        }

        public void EliminarDetalle(int id)
        {
            DetalleVenta? detalle = detalles
                .FirstOrDefault(d => d.Id == id);

            if (detalle != null)
            {
                detalles.Remove(detalle);
            }
        }
    }
}