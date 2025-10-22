using Microsoft.EntityFrameworkCore;
using SimulacroPrueba.Data;

var builder = WebApplication.CreateBuilder(args);

// Configuración de servicios del contenedor
builder.Services.AddControllersWithViews();

// Configuración de la cadena de conexión a MySQL
var cadenaConexion = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(cadenaConexion))
{
    throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no está configurada.");
}

// Registro del contexto de base de datos
builder.Services.AddDbContext<AppDbContext>(opciones =>
{
    opciones.UseMySql(cadenaConexion, ServerVersion.AutoDetect(cadenaConexion));
    opciones.EnableSensitiveDataLogging(builder.Environment.IsDevelopment());
});

var app = builder.Build();

// Configuración del pipeline de solicitudes HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Configuración de rutas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
