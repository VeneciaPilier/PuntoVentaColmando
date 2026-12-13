# Guía de instalación y configuración

Esta guía explica cómo configurar el entorno de desarrollo y la base de datos del proyecto PuntoVenta.

## 1. Requisitos previos

- Visual Studio compatible con .NET 10.
- SDK de .NET 10.
- Docker Desktop.
- Git.
- DBeaver (opcional, para visualizar la base de datos).

## 2. Configurar las variables de entorno

En la carpeta raíz del proyecto, crear una copia del archivo `.env.example` y nombrarla `.env`.

Desde PowerShell:

```powershell
Copy-Item .env.example .env
```

Abrir el archivo `.env` y establecer una contraseña segura:

```env
MSSQL_SA_PASSWORD=TuContraseñaSegura123!
```

La contraseña debe contener mayúsculas, minúsculas, números y caracteres especiales.

El archivo `.env` no debe subirse a GitHub.

## 3. Iniciar SQL Server con Docker

Abrir Docker Desktop y ejecutar desde la raíz del proyecto:

```powershell
docker compose up -d
```

Verificar que el contenedor esté funcionando:

```powershell
docker compose ps
```

Esperar a que SQL Server termine de inicializarse antes de continuar.

## 4. Configurar la cadena de conexión

En Visual Studio, hacer clic derecho sobre `PuntoVenta.Web` y seleccionar **Administrar secretos de usuario**.

Agregar la siguiente configuración:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1,1433;Database=PuntoVentaDB;User Id=sa;Password=TU_CONTRASEÑA;TrustServerCertificate=True;"
  }
}
```

Reemplazar `TU_CONTRASEÑA` por la contraseña establecida en el archivo `.env`.

## 5. Crear la base de datos

Abrir la consola del Administrador de paquetes NuGet en Visual Studio y ejecutar:

```powershell
Update-Database -Project PuntoVenta.Infrastructure -StartupProject PuntoVenta.Web
```

Entity Framework Core creará automáticamente la base de datos, las tablas, sus relaciones y los datos iniciales.

No es necesario generar una nueva migración, ya que las migraciones están incluidas en el repositorio.

## 6. Conectar DBeaver (opcional)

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

## 7. Ejecutar el proyecto

Establecer `PuntoVenta.Web` como proyecto de inicio en Visual Studio y presionar `F5` o `Ctrl + F5`.

## 8. Detener la base de datos

Para detener SQL Server sin eliminar los datos:

```powershell
docker compose stop
```

Para iniciarlo nuevamente:

```powershell
docker compose up -d
```

## 9. Consideraciones de seguridad

- No subir el archivo `.env` al repositorio.
- No colocar contraseñas reales en `appsettings.json`.
- Utilizar User Secrets para almacenar la cadena de conexión.
- No eliminar los volúmenes de Docker si se desea conservar los datos.
- Esta configuración está destinada al entorno de desarrollo local.