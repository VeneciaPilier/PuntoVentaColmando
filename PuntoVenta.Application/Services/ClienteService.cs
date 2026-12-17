using System.Linq;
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
            await ValidarDuplicadosAsync(cliente);

            await _clienteRepository.AgregarAsync(cliente);
        }

        public async Task ActualizarAsync(Cliente cliente)
        {
            await ValidarDuplicadosAsync(cliente);

            await _clienteRepository.ActualizarAsync(cliente);
        }

        // Eliminar espacios, guiones y paréntesis para comparar.
        private string Normalizar(string valor)
        {
            return new string(valor
                .Where(c => !char.IsWhiteSpace(c) &&
                            c != '-' &&
                            c != '(' &&
                            c != ')')
                .ToArray());
        }

        // Comprobar que la cédula y el teléfono no estén repetidos.
        private async Task ValidarDuplicadosAsync(Cliente cliente)
        {
            cliente.CedulaRnc = cliente.CedulaRnc.Trim();
            cliente.Telefono = cliente.Telefono.Trim();

            var clientes = await _clienteRepository.ObtenerTodosAsync();

            bool cedulaExiste = clientes.Any(c =>
                c.Id != cliente.Id &&
                Normalizar(c.CedulaRnc) ==
                Normalizar(cliente.CedulaRnc));

            if (cedulaExiste)
            {
                throw new InvalidOperationException(
                    "Ya existe un cliente registrado con esta cédula/RNC.");
            }

            bool telefonoExiste = clientes.Any(c =>
                c.Id != cliente.Id &&
                Normalizar(c.Telefono) ==
                Normalizar(cliente.Telefono));

            if (telefonoExiste)
            {
                throw new InvalidOperationException(
                    "Este número de teléfono ya está registrado.");
            }
        }

        public async Task EliminarAsync(int id)
        {
            var cliente = await _clienteRepository.ObtenerPorIdAsync(id);

            if (cliente == null)
                throw new InvalidOperationException(
                    "El cliente no existe.");

            if (await _clienteRepository.ExisteEnVentaAsync(id))
                throw new InvalidOperationException(
                    "No se puede eliminar este cliente porque tiene ventas registradas.");

            await _clienteRepository.EliminarAsync(cliente);
        }
    }
}