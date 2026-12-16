using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Interfaces.Repositories
{
    internal class IUniotOFWORK
    {
        public interface IUnitOfWork
        {
            Task<int> 
                GuardarCambiosAsync();

        }
    }
}
