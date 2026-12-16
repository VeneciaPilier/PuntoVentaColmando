using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PuntoVenta.Infrastructure.Data;
using PuntoVenta.Infrastructure.Repositories;
using PuntoVenta.Domain.Interfaces.Repositories;

namespace PuntoVenta.Infrastructure
{
    public static class DependencyInjection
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

            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<IProductoRepository, ProductoRepository>();
            services.AddScoped<IClienteRepository, ClienteRepository>();

            services.AddScoped<IVentaRepository, VentaRepository>();
            services.AddScoped<IDetalleVentaRepository, DetalleVentaRepository>();
            services.AddScoped<IFacturaRepository, FacturaRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}