using PuntoVenta.Domain.Entities;

namespace puntoVenta.Application.Services
{
    public class ProductoService
    {
        private List<Producto> productos = new List<Producto>();

        public void AgregarProducto(Producto producto)
        {
            productos.Add(producto);
        }

        public List<Producto> ObtenerProductos()
        {
            return productos;
        }

        public Producto? BuscarProducto(int id)
        {
            return productos.FirstOrDefault(p => p.Id == id);
        }

        public void EliminarProducto(int id)
        {
            Producto? producto = BuscarProducto(id);

            if (producto != null)
            {
                productos.Remove(producto);
            }
        }
    }
}
