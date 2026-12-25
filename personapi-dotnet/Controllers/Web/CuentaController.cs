using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using personapi_dotnet.Auth;
using personapi_dotnet.Contracts;

namespace personapi_dotnet.Controllers.Web;

[AllowAnonymous]
public class CuentaController(SignInManager<IdentityUser> signIn) : WebControllerBase
{
    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [EnableRateLimiting(AuthSetup.LoginRateLimit)]
    public async Task<IActionResult> Login(LoginDto dto, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var result = await signIn.PasswordSignInAsync(dto.Usuario, dto.Clave, isPersistent: false, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
            return View(dto);
        }

        // Solo rutas propias: un returnUrl externo serviría para engañar al usuario tras entrar.
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Denegado()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }
}
