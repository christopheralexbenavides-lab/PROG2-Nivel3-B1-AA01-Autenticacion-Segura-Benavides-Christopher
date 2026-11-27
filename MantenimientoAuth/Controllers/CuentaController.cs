using MantenimientoAuth.Services;
using MantenimientoAuth.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MantenimientoAuth.Controllers;

public class CuentaController : Controller
{
    private readonly AuthService _authService;

    public CuentaController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var res = await _authService.LoginAsync(model.Email, model.Password, model.RememberMe);
        if (res.Succeeded) return RedirectToAction("Index", "Home");
        if (res.IsLockedOut) ModelState.AddModelError(string.Empty, "Cuenta bloqueada temporalmente.");
        else ModelState.AddModelError(string.Empty, "Credenciales inválidas.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        return RedirectToAction(nameof(Login));
    }
}
