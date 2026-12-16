using System.Collections.Generic;
using System.Linq;
using PuntoVenta.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace puntoVenta.Application.Services
{
    public class ClienteService
    {
        private List<Cliente> clientes = new List<Cliente>();

        public void AgregarCliente(Cliente cliente)
        {
            clientes.Add(cliente);
        }

        public List<Cliente> ObtenerClientes()
        {
            return clientes;
        }

        public Cliente? BuscarCliente(int id) => clientes.FirstOrDefault(c => c.Id == id);

        public void EliminarCliente(int id)
        {
            Cliente? cliente = BuscarCliente(id);

            if (cliente != null)
            {
                clientes.Remove(cliente);
            }
        }
    }
}
