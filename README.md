# Sistema de Punto de Venta - Colmado

## Descripción
Sistema de punto de venta desarrollado para facilitar la administración y el control de las operaciones de un colmado. Permite gestionar productos, clientes, categorías, ventas y facturación.

## Tecnologías utilizadas
- C#
- .NET 10
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- Bootstrap
- Visual Studio Code

## Arquitectura del proyecto

El proyecto está organizado en cuatro capas:

- **PuntoVenta.Domain:** contiene las entidades y las interfaces de los repositorios.
- **PuntoVenta.Application:** contiene la capa de aplicación.
- **PuntoVenta.Infrastructure:** administra la conexión con la base de datos y los repositorios.
- **PuntoVenta.Web:** contiene los controladores y las vistas del sistema.

## Funcionalidades del sistema

### Categorías
- Administración de categorías de productos.
- Organización de productos según su categoría.

### Productos
- Registrar productos.
- Consultar y listar productos.
- Buscar productos por nombre.
- Editar productos.
- Asignar categorías.
- Evitar eliminar productos asociados a ventas.

### Clientes
- Registrar clientes.
- Consultar y listar clientes.
- Editar información de clientes.
- Gestionar cédula/RNC, teléfono y correo electrónico.
- Evitar eliminar clientes que tengan ventas registradas.

### Ventas
- Gestión de ventas.
- Asociación de ventas con clientes.
- Registro de detalles de venta.
- Control de cantidades y precios.

### Facturación
- Gestión de facturas relacionadas con las ventas.

### Base de datos
- Conexión con SQL Server.
- Uso de Entity Framework Core.
- Administración de relaciones entre las entidades.

## Requisitos
- .NET 10 SDK.
- SQL Server.
- Git.
- Visual Studio Code.

## Instalación y ejecución

1. Clonar el repositorio:

   ```bash
   git clone https://github.com/VeneciaPilier/PuntoVentaColmando.git
   ```

2. Entrar en la carpeta:

   ```bash
   cd PuntoVentaColmando
   ```

3. Configurar la conexión a SQL Server siguiendo las instrucciones de `CONFIGURACION.md`.

4. Restaurar los paquetes:

   ```bash
   dotnet restore PuntoVenta1.slnx
   ```

5. Actualizar la base de datos, si corresponde:

   ```bash
   dotnet ef database update --project PuntoVenta.Infrastructure --startup-project PuntoVenta.Web
   ```

6. Ejecutar el proyecto:

   ```bash
   dotnet run --project PuntoVenta.Web
   ```

## Autoría
Proyecto académico desarrollado en equipo.