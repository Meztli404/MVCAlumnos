using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVCAlumnos.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Connection string 'Default' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// CONFIGURACI�N DE IDENTITY (Agregamos Roles y UI)
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>() // Activamos el manejo de Roles
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
// Se requiere para las vistas predeterminadas de Login/Registro de Identity
builder.Services.AddRazorPages();

var app = builder.Build();

// EJECUTAR NUESTRO GENERADOR DE ROLES (SeedDb) AL INICIAR
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await SeedDb.InitializeAsync(services);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ocurri� un error inicializando los roles de Identity: " + ex.Message);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// CR�TICO: El orden es muy importante. Authentication SIEMPRE va antes que Authorization.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Habilitar las rutas de /Identity/Account/Login
app.MapRazorPages();

app.Run();