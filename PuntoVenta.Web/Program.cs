using Microsoft.EntityFrameworkCore;
using PuntoVenta.Infrastructure.Data;


var builder = WebApplication.CreateBuilder(args);

// Registrar los servicios de MVC.
builder.Services.AddControllersWithViews();


// Configurar la conexión con MySQL.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("No se encontró la cadena de conexión.")
    ));
var app = builder.Build();

// Maneja los errores inesperados mediante una página de error.

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // Indica al navegador que debe utilizar HTTPS
    // para proteger la comunicación con la aplicación.
 
    app.UseHsts();
}
//Redirige al usuario de HTTP a HTTPS para que la comunicación con nuestra aplicación sea segura.
app.UseHttpsRedirection();

//Permite identificar a qué parte del sistema quiere acceder el usuario mediante la URL.
app.UseRouting();

//Permite comprobar si un usuario tiene permiso para acceder a determinadas funcionalidades, cuando configuremos las reglas de autorización.
app.UseAuthorization();

/*Permite servir archivos como:
- CSS: diseño del sistema.
- JavaScript: funcionalidades e interacciones.
- Imágenes: logotipos, fotografías de productos, etc.
 */
app.MapStaticAssets();

//Establece cómo se interpretan las direcciones de nuestra aplicación.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.Run();
