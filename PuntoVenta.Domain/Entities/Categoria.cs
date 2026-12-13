using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Entities
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty; //String.Empty es una cadena vacía, un texto sin contenido, porque no le hemos asignado un noombre , por eso le asignamos un valor por defecto, para que no sea nulo

        public string? Descripcion { get; set; }//almacena texto, pero puede ser nulo, por eso el signo de interrogación



    }
}
