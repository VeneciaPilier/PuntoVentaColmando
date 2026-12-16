using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly AppDbContext _context;

        public VentaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Venta venta)
        {
            await _context.Ventas.AddAsync(venta);
        }

        public async Task<Venta?> ObtenerPorIdAsync(int id)
        {
            return await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Factura)
                .Include(v => v.DetalleVenta)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<List<Venta>> ObtenerTodosAsync()
        {
            return await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Factura)
                .Include(v => v.DetalleVenta)
                .ThenInclude(d => d.Producto)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();
        }
    }
}