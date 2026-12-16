# Guía de instalación y configuración

Esta guía explica cómo configurar el entorno de desarrollo y la base de datos del sistema PuntoVenta para el Colmado La Esquina.

## 1. Requisitos previos

- Visual Studio compatible con .NET 10.
- SDK de .NET 10.
- Docker Desktop.
- Git.
- Entity Framework Core CLI.
- DBeaver (opcional, para visualizar la base de datos).

Para instalar la herramienta de Entity Framework Core, ejecutar:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

Si ya está instalada, verificar su versión:

```powershell
dotnet ef --version
```

## 2. Configurar las variables de entorno

Desde la carpeta raíz del proyecto, crear una copia del archivo `.env.example` y nombrarla `.env`.

```powershell
Copy-Item .env.example .env
```

Abrir el archivo `.env` y establecer una contraseña segura:

```env
MSSQL_SA_PASSWORD=TuContraseñaSegura123!
```

La contraseña mostrada es únicamente un ejemplo. Se recomienda utilizar una contraseña propia que contenga mayúsculas, minúsculas, números y caracteres especiales.

El archivo `.env` no debe subirse a GitHub.

## 3. Iniciar SQL Server con Docker

Abrir Docker Desktop y ejecutar desde la carpeta raíz del proyecto:

```powershell
docker compose up -d
```

Verificar que el contenedor esté funcionando:

```powershell
docker compose ps
```

Esperar a que SQL Server termine de inicializarse antes de continuar.

## 4. Configurar la cadena de conexión

En Visual Studio, hacer clic derecho sobre el proyecto `PuntoVenta.Web` y seleccionar **Administrar secretos de usuario (Manage User Secrets)**.

Agregar la siguiente configuración:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1,1433;Database=PuntoVentaDB;User Id=sa;Password=TU_CONTRASEÑA;TrustServerCertificate=True;"
  }
}
```

Reemplazar `TU_CONTRASEÑA` por la misma contraseña establecida en el archivo `.env`.

También se puede realizar esta configuración desde la terminal:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1,1433;Database=PuntoVentaDB;User Id=sa;Password=TU_CONTRASEÑA;TrustServerCertificate=True;" --project PuntoVenta.Web
```

No es necesario colocar la contraseña real en `appsettings.json`, ya que User Secrets permite almacenarla localmente sin incluirla en el repositorio.

## 5. Restaurar los paquetes y compilar

Desde la carpeta raíz del proyecto, ejecutar:

```powershell
dotnet restore PuntoVenta1.slnx
```

Verificar que el proyecto compile correctamente:

```powershell
dotnet build PuntoVenta1.slnx
```

## 6. Crear la base de datos

Aplicar las migraciones existentes mediante el siguiente comando:

```powershell
dotnet ef database update --project PuntoVenta.Infrastructure --startup-project PuntoVenta.Web -- --environment Development
```

Entity Framework Core creará automáticamente la base de datos, las tablas, sus relaciones y los datos iniciales.

No es necesario generar nuevas migraciones, ya que estas se encuentran incluidas en el repositorio.

## 7. Conectar DBeaver (opcional)

Crear una conexión de Microsoft SQL Server utilizando los siguientes datos:

| Parámetro | Valor |
|---|---|
| Host | 127.0.0.1 |
| Puerto | 1433 |
| Base de datos | PuntoVentaDB |
| Autenticación | SQL Server Authentication |
| Usuario | sa |
| Contraseña | La configurada en .env |
| Trust Server Certificate | True |

Presionar **Test Connection** para verificar la conexión.

## 8. Ejecutar el proyecto

Desde la terminal, ejecutar:

```powershell
dotnet run --project PuntoVenta.Web -- --environment Development
```

Abrir en el navegador la dirección que aparece en la terminal.

También se puede ejecutar desde Visual Studio, estableciendo `PuntoVenta.Web` como proyecto de inicio y presionando F5 o Ctrl + F5.

## 9. Detener la base de datos

Para detener SQL Server sin eliminar los datos:

```powershell
docker compose stop
```

Para iniciarlo nuevamente:

```powershell
docker compose up -d
```

## 10. Solución de problemas frecuentes

### El comando dotnet ef no se reconoce

Instalar la herramienta:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

Si es necesario, cerrar y volver a abrir la terminal.

### Error de conexión con SQL Server

Verificar que:

- Docker Desktop esté ejecutándose.
- El contenedor de SQL Server esté activo.
- El puerto 1433 esté disponible.
- SQL Server haya terminado de inicializarse.
- La contraseña de User Secrets coincida con la configurada en `.env` al inicializar SQL Server.
- Las migraciones hayan sido aplicadas.

Si se utiliza un volumen de Docker existente, cambiar la contraseña en `.env` no modifica automáticamente la contraseña almacenada en SQL Server.

## 11. Consideraciones de seguridad

- No subir el archivo `.env` al repositorio.
- No colocar contraseñas reales en `appsettings.json`.
- Utilizar User Secrets para almacenar la cadena de conexión.
- Cambiar cualquier contraseña que haya sido expuesta públicamente.
- No eliminar los volúmenes de Docker si se desea conservar los datos.
- Esta configuración está destinada al entorno de desarrollo local.