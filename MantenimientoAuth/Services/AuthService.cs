using MantenimientoAuth.Data;
using Microsoft.AspNetCore.Identity;

namespace MantenimientoAuth.Services;

public class AuthService
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthService(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    public Task<SignInResult> LoginAsync(string email, string password, bool rememberMe)
        => _signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: true);

    public Task LogoutAsync() => _signInManager.SignOutAsync();

    public async Task<IdentityResult> RegisterAsync(string nombre, string email, string password, string rol)
    {
        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, NombreCompleto = nombre, Activo = true };
        var result = await _userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await _userManager.AddToRoleAsync(user, string.IsNullOrWhiteSpace(rol) ? "Cliente" : rol);
        return result;
    }
}
