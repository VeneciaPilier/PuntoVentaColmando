using System.Threading.Tasks;

namespace PuntoVenta.Domain.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        Task IniciarTransaccionAsync();

        Task<int> GuardarCambiosAsync();

        Task ConfirmarTransaccionAsync();

        Task RevertirTransaccionAsync();
    }
}
