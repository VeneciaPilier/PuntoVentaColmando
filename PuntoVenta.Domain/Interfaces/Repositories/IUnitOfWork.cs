using System.Threading.Tasks;

namespace PuntoVenta.Domain.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        Task<int> GuardarCambiosAsync();

        Task IniciarTransaccionAsync();

        Task ConfirmarTransaccionAsync();

        Task RevertirTransaccionAsync();
    }
}