using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PuntoVenta.Domain.Interfaces.Repositories;
using PuntoVenta.Infrastructure.Data;
using PuntoVenta.Infrastructure.Repositories;

namespace PuntoVenta.Infrastructure
{
    public static class DependencyInjectionHelpers
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException(
                        "No se encontró la cadena de conexión.")
                ));

            // Registro de repositorios
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<IProductoRepository, ProductoRepository>();
            services.AddScoped<IClienteRepository, ClienteRepository>();

            // Repositorios de ventas y facturas
            services.AddScoped<IVentaRepository, VentaRepository>();
            services.AddScoped<IDetalleVentaRepository, DetalleVentaRepository>();
            services.AddScoped<IFacturaRepository, FacturaRepository>();

            // Unidad de trabajo para las transacciones
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}