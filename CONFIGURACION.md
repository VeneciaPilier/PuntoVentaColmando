# Guía de instalación y configuración de PuntoVenta

Esta guía tiene como finalidad facilitar la configuración del entorno de desarrollo para todos los integrantes del equipo.

## 1. Requisitos previos

Antes de comenzar, deben tener instalado:

- Visual Studio con soporte para .NET 10.
- Docker Desktop.
- Git.
- DBeaver (opcional, para visualizar la base de datos).

## 2. Actualizar el proyecto

Si ya tienen el repositorio clonado, deben realizar un Pull para obtener los últimos cambios.

Si todavía no lo tienen, deben clonar el repositorio desde GitHub.

## 3. Configurar las variables de entorno

En la carpeta principal del proyecto encontrarán un archivo llamado `.env.example`.

Deben crear una copia de este archivo y renombrarla como `.env`.

Dentro del archivo, deben colocar sus propias contraseñas:

```dotenv
MYSQL_ROOT_PASSWORD=TU_CONTRASENA_ROOT
MYSQL_PASSWORD=TU_CONTRASENA_MYSQL
```

**Importante:** el archivo `.env` es privado y no debe subirse a GitHub.

## 4. Iniciar MySQL con Docker

Abrir Docker Desktop y esperar a que termine de iniciar.

Después, abrir PowerShell desde la carpeta principal del proyecto y ejecutar:

```powershell
docker compose up -d
```

Para verificar que el contenedor esté funcionando, ejecutar:

```powershell
docker compose ps
```

El contenedor `puntoventa-mysql` debe aparecer con el estado `Up`.

Esperar unos segundos para que MySQL termine de inicializarse.

## 5. Configurar la conexión con MySQL

Abrir la solución `PuntoVenta1.slnx` en Visual Studio.

En el Explorador de soluciones:

1. Hacer clic derecho sobre `PuntoVenta.Web`.
2. Seleccionar **Administrar secretos de usuario (Manage User Secrets)**.
3. Agregar la siguiente configuración en el archivo `secrets.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1;Port=3307;Database=PuntoVentaDB;User=puntoventa;Password=TU_CONTRASENA_MYSQL;"
  }
}
```

Reemplazar `TU_CONTRASENA_MYSQL` por la contraseña establecida en `MYSQL_PASSWORD` del archivo `.env`.

Los secretos de usuario se almacenan localmente y no se comparten mediante GitHub.

## 6. Compilar la solución

Presionar `Ctrl + Shift + B` en Visual Studio para comprobar que el proyecto compile correctamente.

Los paquetes NuGet necesarios deberían restaurarse automáticamente.

## 7. Crear las tablas de la base de datos

En Visual Studio, dirigirse a:

**Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes.**

Seleccionar `PuntoVenta.Infrastructure` como proyecto predeterminado y ejecutar:

```powershell
Update-Database -Project PuntoVenta.Infrastructure -StartupProject PuntoVenta.Web
```

Este comando creará automáticamente:

- Las tablas de la base de datos.
- Las claves primarias y foráneas.
- Las relaciones entre las tablas.
- Los productos y categorías iniciales.

No es necesario ejecutar `Add-Migration InitialCreate`, porque la migración inicial ya está incluida en el repositorio.

## 8. Conectar la base de datos con DBeaver (opcional)

Abrir DBeaver y crear una nueva conexión de tipo MySQL utilizando los siguientes datos:

| Campo | Valor |
| --- | --- |
| Host | 127.0.0.1 |
| Puerto | 3307 |
| Base de datos | PuntoVentaDB |
| Usuario | puntoventa |
| Contraseña | La establecida en MYSQL_PASSWORD |

Si aparece el error `Public Key Retrieval is not allowed`, dirigirse a las propiedades del controlador y configurar:

- `allowPublicKeyRetrieval`: `true`
- `sslMode`: `DISABLED`

Estas opciones son únicamente para el entorno de desarrollo local.

Presionar **Test Connection** para verificar la conexión.

## 9. Ejecutar el proyecto

Establecer `PuntoVenta.Web` como proyecto de inicio en Visual Studio y ejecutar la aplicación.

## 10. Posibles errores

### Unable to connect to any of the specified MySQL hosts

Verificar que Docker Desktop esté abierto y que el contenedor de MySQL esté funcionando.

### Access denied for user

Verificar que el usuario sea `puntoventa` y que la contraseña coincida con la configurada en el archivo `.env`.

Si el contenedor ya fue inicializado anteriormente, cambiar el archivo `.env` no modifica automáticamente la contraseña existente en MySQL.

### No se encontró la cadena de conexión

Verificar que el archivo `secrets.json` esté configurado correctamente y que la conexión tenga el nombre `DefaultConnection`.

### El puerto 3307 está ocupado

Verificar que no exista otro servicio utilizando ese puerto. Si es necesario cambiarlo, también se debe actualizar la cadena de conexión y la configuración de DBeaver.

## 11. Consideraciones importantes

- Cada integrante tendrá su propia base de datos local.
- Todos tendrán la misma estructura gracias a las migraciones.
- Los registros agregados por un integrante no aparecerán automáticamente en las bases de datos de los demás.
- Docker Desktop debe estar funcionando cuando se trabaje con la base de datos.
- No se deben subir contraseñas al repositorio.
- Cuando otro integrante agregue una migración, realizar Pull y ejecutar Update-Database con los parámetros indicados en el paso 7.
- No eliminar los volúmenes de Docker, ya que contienen los datos almacenados.