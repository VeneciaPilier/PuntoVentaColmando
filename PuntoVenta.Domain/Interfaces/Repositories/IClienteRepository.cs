using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Interfaces.Repositories
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> ObtenerTodosAsync();

        Task<Cliente?> ObtenerPorIdAsync(int id);

        Task AgregarAsync(Cliente cliente);

        Task ActualizarAsync(Cliente cliente);

        Task EliminarAsync(Cliente cliente);

        Task<bool> ExisteEnVentaAsync(int clienteId);
    }
}