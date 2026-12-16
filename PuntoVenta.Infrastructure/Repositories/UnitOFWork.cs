using Microsoft.EntityFrameworkCore.Storage;
using PuntoVenta.Domain.Interfaces.Repositories;
using PuntoVenta.Infrastructure.Data;
using System.Threading.Tasks;

namespace PuntoVenta.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _transaccion;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public async Task IniciarTransaccionAsync()
        {
            _transaccion = await _context.Database
                .BeginTransactionAsync();
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task ConfirmarTransaccionAsync()
        {
            if (_transaccion != null)
            {
                await _transaccion.CommitAsync();
                await _transaccion.DisposeAsync();
                _transaccion = null;
            }
        }

        public async Task RevertirTransaccionAsync()
        {
            if (_transaccion != null)
            {
                await _transaccion.RollbackAsync();
                await _transaccion.DisposeAsync();
                _transaccion = null;
            }
        }
    }
}