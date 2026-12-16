using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories
{
    public class DetalleVentaRepository : IDetalleVentaRepository
    {
        private readonly AppDbContext _context;

        public DetalleVentaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarVariosAsync(List<DetalleVenta> detalles)
        {
            await _context.DetalleVentas.AddRangeAsync(detalles);
        }

        public async Task<List<DetalleVenta>> ObtenerPorVentaAsync(int ventaId)
        {
            return await _context.DetalleVentas
                .Include(d => d.Producto)
                .Where(d => d.VentaId == ventaId)
                .ToListAsync();
        }
    }
}