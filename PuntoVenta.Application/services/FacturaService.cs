using System.Collections.Generic;
using System.Linq;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Application.Services
{
    public class FacturaService
    {
        private List<Factura> facturas = new List<Factura>();

        public void AgregarFactura(Factura factura)
        {
            facturas.Add(factura);
        }

        public List<Factura> ObtenerFacturas()
        {
            return facturas;
        }

        public Factura? BuscarFactura(int id)
        {
            return facturas.FirstOrDefault(f => f.Id == id);
        }

        public void EliminarFactura(int id)
        {
            Factura? factura = BuscarFactura(id);

            if (factura != null)
            {
                facturas.Remove(factura);
            }
        }

        // Genera el siguiente número consecutivo de factura.
        public string GenerarSiguienteNumero(string ultimoNumero)
        {
            int ultimo = 0;

            if (!string.IsNullOrWhiteSpace(ultimoNumero) &&
                ultimoNumero.StartsWith("FAC-"))
            {
                int.TryParse(ultimoNumero.Substring(4), out ultimo);
            }

            int siguiente = ultimo + 1;

            return $"FAC-{siguiente:D6}";
        }
    }
}