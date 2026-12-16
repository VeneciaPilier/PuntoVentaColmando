# Sistema de Punto de Venta - Colmado La Esquina

## Descripción

Sistema de punto de venta desarrollado para facilitar la administración y el control de las operaciones de un colmado.

La aplicación permite gestionar categorías, productos, clientes, inventario, ventas y facturación desde una interfaz sencilla y con una identidad visual dominicana.

Su objetivo es facilitar el registro de las operaciones comerciales, mantener actualizado el inventario y permitir la consulta de información relacionada con las ventas del negocio.

## Tecnologías utilizadas

- C#
- .NET 10
- ASP.NET Core MVC
- Razor
- Entity Framework Core
- SQL Server
- Docker
- Bootstrap
- HTML y CSS
- JavaScript
- Visual Studio
- Git y GitHub

## Arquitectura del proyecto

El proyecto utiliza la arquitectura Onion, organizada en cuatro capas:

- **PuntoVenta.Domain:** contiene las entidades del negocio y las interfaces de los repositorios.

- **PuntoVenta.Application:** contiene los servicios, las validaciones y la lógica de negocio.

- **PuntoVenta.Infrastructure:** administra el acceso a la base de datos, la implementación de los repositorios, las migraciones y las transacciones.

- **PuntoVenta.Web:** contiene los controladores, las vistas y la interfaz de usuario del sistema.

Se utiliza la inyección de dependencias para facilitar la comunicación entre las capas y mantener una estructura organizada.

## Funcionalidades del sistema

### Categorías

- Registrar categorías.
- Listar y consultar categorías.
- Visualizar los detalles de una categoría.
- Editar categorías.
- Eliminar categorías.
- Impedir la eliminación de categorías con productos asociados.

### Productos

- Registrar productos.
- Consultar y listar productos.
- Buscar productos por nombre.
- Editar productos.
- Asignar categorías.
- Controlar precios y cantidades disponibles.
- Impedir la eliminación de productos asociados a ventas.

### Clientes

- Registrar clientes.
- Consultar y listar clientes.
- Editar información de clientes.
- Gestionar cédula/RNC, teléfono y correo electrónico.
- Impedir la eliminación de clientes con ventas registradas.

### Ventas

- Registrar ventas con múltiples productos.
- Asociar las ventas con clientes.
- Validar las cantidades solicitadas.
- Comprobar la disponibilidad de inventario.
- Calcular automáticamente subtotales y totales.
- Descontar automáticamente las cantidades vendidas del inventario.
- Consultar el historial y los detalles de las ventas.

### Facturación

- Generar facturas relacionadas con las ventas.
- Generar números consecutivos de factura.
- Consultar facturas desde el listado de ventas.
- Visualizar los productos, cantidades, precios y totales.
- Imprimir facturas.

### Anulación de ventas

- Anular ventas registradas.
- Devolver automáticamente los productos al inventario.
- Impedir que una venta sea anulada más de una vez.
- Conservar la factura original marcada como anulada.
- Registrar la fecha de anulación.

### Reportes

El panel principal permite consultar:

- Ventas por rango de fechas.
- Cantidad de ventas realizadas.
- Total de ingresos por ventas.
- Productos con poco stock.
- Productos más vendidos.

Las ventas anuladas no se incluyen en los cálculos de ingresos ni de productos vendidos.

### Base de datos

- SQL Server mediante Docker.
- Entity Framework Core con enfoque Code First.
- Migraciones para la creación y actualización de la base de datos.
- Datos iniciales mediante Seed Data.
- Relaciones entre las entidades.
- Transacciones para el registro y la anulación de ventas.

## Requisitos previos

- SDK de .NET 10.
- Visual Studio compatible con .NET 10.
- Docker Desktop.
- Git.
- Entity Framework Core CLI.

## Instalación y ejecución

### 1. Clonar el repositorio

```powershell
git clone https://github.com/VeneciaPilier/PuntoVentaColmando.git
```

Entrar en la carpeta del proyecto:

```powershell
cd PuntoVentaColmando
```

### 2. Instalar Entity Framework Core CLI

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

Si ya está instalado, verificar su versión:

```powershell
dotnet ef --version
```

### 3. Configurar las variables de entorno

Crear una copia del archivo `.env.example`:

```powershell
Copy-Item .env.example .env
```

Abrir el archivo `.env` y establecer una contraseña segura para SQL Server.

```env
MSSQL_SA_PASSWORD=TuContraseñaSegura123!
```

La contraseña mostrada es únicamente un ejemplo.

### 4. Iniciar SQL Server

Abrir Docker Desktop y ejecutar:

```powershell
docker compose up -d
```

Verificar el estado del contenedor:

```powershell
docker compose ps
```

Esperar a que SQL Server termine de inicializarse.

### 5. Configurar la cadena de conexión

En Visual Studio, hacer clic derecho sobre `PuntoVenta.Web` y seleccionar **Manage User Secrets**.

Agregar:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1,1433;Database=PuntoVentaDB;User Id=sa;Password=TU_CONTRASEÑA;TrustServerCertificate=True;"
  }
}
```

Reemplazar `TU_CONTRASEÑA` por la misma contraseña configurada en `.env`.

También se puede configurar desde la terminal:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1,1433;Database=PuntoVentaDB;User Id=sa;Password=TU_CONTRASEÑA;TrustServerCertificate=True;" --project PuntoVenta.Web
```

### 6. Restaurar los paquetes

```powershell
dotnet restore PuntoVenta1.slnx
```

### 7. Compilar el proyecto

```powershell
dotnet build PuntoVenta1.slnx
```

### 8. Aplicar las migraciones

```powershell
dotnet ef database update --project PuntoVenta.Infrastructure --startup-project PuntoVenta.Web -- --environment Development
```

No es necesario generar nuevas migraciones, ya que están incluidas en el repositorio.

### 9. Ejecutar el proyecto

```powershell
dotnet run --project PuntoVenta.Web -- --environment Development
```

Abrir en el navegador la dirección que aparece en la terminal.

También se puede ejecutar desde Visual Studio, seleccionando `PuntoVenta.Web` como proyecto de inicio.

## Configuración adicional

Para obtener instrucciones detalladas sobre la configuración de SQL Server, Docker, User Secrets y DBeaver, consultar la siguiente guía:

[Guía de instalación y configuración](CONFIGURACION.md)

## Seguridad

Las credenciales de la base de datos se administran mediante variables de entorno y User Secrets.

El archivo `.env` y las contraseñas reales no deben incluirse en el repositorio.

## Autoría

Proyecto académico desarrollado en equipo.