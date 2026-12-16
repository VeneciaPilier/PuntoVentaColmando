using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces.Repositories
{
    public interface IFacturaRepository
    {
        Task AgregarAsync(Factura factura);

        Task<Factura?> ObtenerPorIdAsync(int id);

        Task<string> ObtenerUltimoNumeroAsync();
    }
}
