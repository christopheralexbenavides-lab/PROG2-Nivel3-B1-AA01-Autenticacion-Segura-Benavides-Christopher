using Microsoft.AspNetCore.Identity;

namespace MantenimientoAuth.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        string[] roles = ["Admin", "Mecanico", "Cliente"];
        foreach (var r in roles)
        {
            if (!await roleManager.RoleExistsAsync(r))
                await roleManager.CreateAsync(new IdentityRole(r));
        }
        var email = config["SeedAdmin:Email"] ?? "admin.taller@demo-automotriz.local";
        var pass = config["SeedAdmin:Password"] ?? "ChangeMe123!";
        var nombre = config["SeedAdmin:NombreCompleto"] ?? "Administrador Taller Demo";
        if (await userManager.FindByEmailAsync(email) == null)
        {
            var u = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, NombreCompleto = nombre, Activo = true };
            var res = await userManager.CreateAsync(u, pass);
            if (res.Succeeded) await userManager.AddToRoleAsync(u, "Admin");
        }
    }
}
