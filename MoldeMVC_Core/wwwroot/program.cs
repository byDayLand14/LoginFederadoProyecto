//Scalfolding
//0
dotnet new globaljson --sdk --version 9.0.320
//1 (PM)
Scaffold --DbContext "server=.; database=XXX; integrated security=true; TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer --OutputDir Models
//2 - Añadir cadena de conexión
//3 - Añadir el contexto en Program.cs
//4 - Añadir Using XXX.Models; en ApplicationXXXX.cs (carpeta Data)
//5 - Comentar el warning del modelo scaffolding
//6 (PowerShell)
//cd
dotnet aspnet-codegenerator controller -name MedicosController -m Medico -dc UnificadaCoreBdContext -outDir Controllers --useDefaultLayout --referenceScriptLibraries

//Roles
//1 - crear carpeta y archivo de roles
//2
 //******************** Generación y asignación predeterminada de roles ********************

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace MoldeMVC_Core.Roles
{
    public class RolesUsuarios
    {
        /// <summary>
        /// Inicializa roles y usuarios predeterminados en la base de datos de Identity
        /// </summary>
        public static async Task InitializeRoles(IServiceProvider serviceProvider)
        {
            // Resolución de servicios para gestionar roles y usuarios
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Definición de roles base del sistema
            string[] roles = { "View", "Delete", "Edit", "Create" };

            // Creación de roles si no existen previamente
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Definición de usuarios semilla (seed data) con sus respectivos roles
            var users = new[]
            {
                new { Username = "Gerente", Email = "gerente@hotmail.com", Password = "123", Roles = new[] { "View" } },
                new { Username = "Administrador", Email = "admin@hotmail.com", Password = "123", Roles = new[] { "View", "Delete", "Edit" } },
                new { Username = "SuperAdmin", Email = "superadmin@hotmail.com", Password = "123", Roles = new[] { "View", "Delete", "Edit", "Create" } }
            };

            foreach (var userInfo in users)
            {
                // Verificación de existencia del usuario por nombre
                var user = await userManager.FindByNameAsync(userInfo.Username);

                if (user == null)
                {
                    // Creación de nuevo usuario y asignación de roles iniciales
                    user = new IdentityUser
                    {
                        UserName = userInfo.Username,
                        Email = userInfo.Email,
                        EmailConfirmed = true
                    };

                    var result = await userManager.CreateAsync(user, userInfo.Password);
                    if (result.Succeeded)
                    {
                        foreach (var role in userInfo.Roles)
                        {
                            await userManager.AddToRoleAsync(user, role);
                        }
                    }
                }
                else
                {
                    // Sincronización de roles: añade roles faltantes a usuarios ya existentes
                    foreach (var role in userInfo.Roles)
                    {
                        if (!await userManager.IsInRoleAsync(user, role))
                        {
                            await userManager.AddToRoleAsync(user, role);
                        }
                    }
                }
            }
        }
    }
}

//**********************************************************************************************
//3 - habilitar roles en Program.cs (using XXX.Roles y .AddRoles<IdentityRole>())
// Crea un scope temporal para resolver servicios durante el inicio de la app
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    // Ejecuta la semilla de roles y usuarios definida en la clase RolesUsuarios
    await RolesUsuarios.InitializeRoles(services);
}
//4 - crear una vista pepa
@* ******************** Observar el rol actual del usuario ******************** *@

@{
    // Configuración de metadatos de la vista y plantilla de diseño
    ViewData["Title"] = "Mis Roles";
    Layout = "~/Views/Shared/_Layout.cshtml";
}

< div class= "container mt-5 d-flex justify-content-center" >
    < div class= "card shadow-lg rounded-4 text-center p-4" style = "max-width: 500px; width:100%;" >

        @if(!User.IsInRole("View") && !User.IsInRole("Edit") && !User.IsInRole("Create") && !User.IsInRole("Delete"))
        {
            @* Caso por defecto si el usuario está autenticado pero no tiene los roles anteriores *@
            < div class= "text-secondary" >
                < h4 > No tienes un rol asignado</h4>
            </div>
        }
        else
        {
            < h4 > Tu rol te permite:</ h4 >
            @* Verificación de roles mediante el objeto User de ASP.NET Core Identity *@

            @if(User.IsInRole("View"))
            {
                < div class= "text-secondary" >
                    < h1 class= "display-5 fw-bold" > VER </ h1 >
                    < i class= "bi bi-shield-lock-fill" style = "font-size: 60px;" ></ i >
                </ div >
            }
            @if(User.IsInRole("Edit"))
            {
                < div class= "text-primary" >
                    < h1 class= "display-6 fw-bold" > EDITAR </ h1 >
                </ div >
            }
            @if(User.IsInRole("Create"))
            {
                < div class= "text-success" >
                    < h1 class= "display-6 fw-bold" > CREAR </ h1 >
                </ div >
            }
            @if(User.IsInRole("Delete"))
            {
                < div class= "text-danger" >
                    < h1 class= "display-6 fw-bold" > BORRAR </ h1 >
                </ div >
            }   
        }

    </ div >
</ div >

@* //***************************************************************************** *@

//Políticas
//en program.cs
builder.Services.AddAuthorization(options =>
{
    // Define una política de autorización personalizada llamada "SoloUsuariosAdmins"
    options.AddPolicy("SoloUsuariosAdmins", policy =>
        policy.RequireAssertion(context =>
            // Valida que el usuario esté autenticado y que su nombre sea exactamente "Administrador" o "SuperAdmin"
            context.User.Identity != null && (context.User.Identity.Name == "Administrador" || context.User.Identity.Name == "SuperAdmin")
        ));
});