using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Interfaces.Repositories;

namespace PuntoVenta.Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<List<Cliente>> ObtenerTodosAsync()
        {
            return await _clienteRepository.ObtenerTodosAsync();
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            return await _clienteRepository.ObtenerPorIdAsync(id);
        }

        public async Task AgregarAsync(Cliente cliente)
        {
            await _clienteRepository.AgregarAsync(cliente);
        }

        public async Task ActualizarAsync(Cliente cliente)
        {
            await _clienteRepository.ActualizarAsync(cliente);
        }

        public async Task EliminarAsync(int id)
        {
            var cliente = await _clienteRepository.ObtenerPorIdAsync(id);

            if (cliente == null)
                throw new InvalidOperationException("El cliente no existe.");

            if (await _clienteRepository.ExisteEnVentaAsync(id))
                throw new InvalidOperationException(
                    "No se puede eliminar este cliente porque tiene ventas registradas.");

            await _clienteRepository.EliminarAsync(cliente);
        }
    }
}