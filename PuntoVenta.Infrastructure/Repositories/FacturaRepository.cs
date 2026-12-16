using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories
{
    public class FacturaRepository : IFacturaRepository
    {
        private readonly AppDbContext _context;

        public FacturaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Factura factura)
        {
            await _context.Facturas.AddAsync(factura);
        }

        public async Task<Factura?> ObtenerPorIdAsync(int id)
        {
            return await _context.Facturas
                .Include(f => f.Venta)
                .ThenInclude(v => v!.Cliente)
                .Include(f => f.Venta)
                .ThenInclude(v => v!.DetalleVenta)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<string> ObtenerUltimoNumeroAsync()
        {
            var ultimaFactura = await _context.Facturas
                .OrderByDescending(f => f.Id)
                .FirstOrDefaultAsync();

            return ultimaFactura?.Numero ?? "FAC-000000";
        }
    }
}