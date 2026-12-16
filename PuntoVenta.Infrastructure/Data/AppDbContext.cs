using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure.Data
{
    //: DbContext
    //gnifica que nuestra clase está heredando de DbContext.Es decir, nuestra clase recibe las funcionalidades que Entity Framework Core proporciona para trabajar con bases de datos.
    public class AppDbContext : DbContext
    {

        //Enviar las opciones de configuración que recibimos a la clase padre (DbContext).
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        // DbSet representa el conjunto de registros de una entidad.
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Producto> Productos => Set<Producto>();
        public DbSet<Venta> Ventas => Set<Venta>();
        public DbSet<DetalleVenta> DetalleVentas => Set<DetalleVenta>();
        public DbSet<Factura> Facturas => Set<Factura>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Venta>()
    .Property(v => v.Anulada)
    .HasDefaultValue(false)
    .IsConcurrencyToken();
            // Configuración del estado de las ventas
            modelBuilder.Entity<Venta>()
                .Property(v => v.Anulada)
                .HasDefaultValue(false)
                .IsConcurrencyToken();

            // Una categoría puede tener muchos productos
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany()
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
            

            // Un cliente puede tener muchas ventas
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany()
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Una venta puede tener muchos detalles
            modelBuilder.Entity<DetalleVenta>()
                .HasOne(d => d.Venta)
                .WithMany(v => v.DetalleVenta)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Un producto puede aparecer en muchos detalles
            modelBuilder.Entity<DetalleVenta>()
                .HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Una venta tiene una factura
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Factura)
                .WithOne(f => f.Venta)
                .HasForeignKey<Factura>(f => f.VentaId)
                .OnDelete(DeleteBehavior.Restrict);

            //«Cuando crees la columna Precio en sql server, utiliza el tipo decimal con precisión 18,2».
            // Entity<Producto>()  Vamos a configurar Producto.
            //Property(p => p.Precio)	Seleccionamos la propiedad Precio.
            //HasPrecision(18, 2)	Establecemos su precisión decimal.


            modelBuilder.Entity<Producto>()
       .Property(p => p.Precio)
       .HasPrecision(18, 2);

            modelBuilder.Entity<Venta>()
                .Property(v => v.Total)
                .HasPrecision(18, 2);

            modelBuilder.Entity<DetalleVenta>()
                .Property(d => d.PrecioUnitario)
                .HasPrecision(18, 2);

            modelBuilder.Entity<DetalleVenta>()
                .Property(d => d.Subtotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Factura>()
                .Property(f => f.Total)
                .HasPrecision(18, 2);

            //HasData:Para definir los registros iniciales de una entidad.
            //Registro de datos iniciales (Seed Data) para la entidad Categoria

            modelBuilder.Entity<Categoria>().HasData(

            new Categoria
            { Id =1,
            Nombre= "Bebidas",
            Descripcion = "Jugos, agua y refrescos"

            },
            new Categoria
            { Id = 2,
            Nombre = "Lácteos",
            Descripcion = "Leche, queso y yogurt"
            },
            new Categoria
            {
                Id = 3,
                Nombre = "Panadería",
                Descripcion = "Pan, bizcochitos y galletas"

            }

            );
            // m: significa que el vaor es decimal. 
            modelBuilder.Entity<Producto>().HasData(
                new Producto
                {
                    Id = 1,
                    Nombre = "Agua",
                    Stock = 50,
                    Precio = 15.50m,
                    CategoriaId = 1
                },
                new Producto
                {
                    Id = 2,
                    Nombre = "Leche",
                    Stock = 30,
                    Precio =70.2m,
                    CategoriaId = 2
                },
                new Producto    
                {
                    Id = 3,
                    Nombre = "Galletica",
                    Stock = 20,
                    Precio = 2.00m,
                    CategoriaId = 3
                }
            );


        }

    }
 
}

