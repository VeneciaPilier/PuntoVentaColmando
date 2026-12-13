using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        //no hemos asignado un nombre,ni un apellido, etc por eso le asignamos un valor por defecto con el empty, para que no sea nulo
        //y no obliga al usuario a llenar  esos campos
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string cedulaRnc { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string correo { get; set; } = string.Empty;

  
    }
}
