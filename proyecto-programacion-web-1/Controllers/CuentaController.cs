using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Controlador de autenticación por cookies, registro de postulantes/empresas y cierre de sesión.
/// </summary>
public class CuentaController : Controller
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IEmpresaRepository _empresaRepository;
    private readonly IPostulanteRepository _postulanteRepository;

    public CuentaController(
        IUsuarioRepository usuarioRepository,
        IEmpresaRepository empresaRepository,
        IPostulanteRepository postulanteRepository)
    {
        _usuarioRepository = usuarioRepository;
        _empresaRepository = empresaRepository;
        _postulanteRepository = postulanteRepository;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var emailNormalizado = model.Email.Trim().ToLowerInvariant();
        Usuario? usuario;
        try
        {
            usuario = await _usuarioRepository.GetByEmailConRolAsync(emailNormalizado);
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty,
                "No se pudo conectar a PostgreSQL. Verifica tu contraseña en appsettings.json o appsettings.Development.json.");
            return View(model);
        }

        if (usuario is null || !usuario.Activo || usuario.Rol is null)
        {
            ModelState.AddModelError(string.Empty, "Credenciales inválidas o cuenta inactiva.");
            return View(model);
        }

        var hasher = new PasswordHasher<Usuario>();
        var verificacion = hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, model.Password);
        if (verificacion == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Credenciales inválidas o cuenta inactiva.");
            return View(model);
        }

        await IniciarSesionCookieAsync(usuario, usuario.Rol.Nombre, model.Recordarme);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Registro()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegistroViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(RegistroViewModel model)
    {
        if (model.TipoCuenta != "Postulante" && model.TipoCuenta != "Reclutador")
        {
            ModelState.AddModelError(nameof(model.TipoCuenta), "Tipo de cuenta inválido.");
        }

        if (model.TipoCuenta == "Reclutador" && string.IsNullOrWhiteSpace(model.RazonSocial))
        {
            ModelState.AddModelError(nameof(model.RazonSocial), "Ingrese la razón social de la empresa.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var emailNormalizado = model.Email.Trim().ToLowerInvariant();
        if (await _usuarioRepository.ExisteEmailAsync(emailNormalizado))
        {
            ModelState.AddModelError(nameof(model.Email), "Ya existe una cuenta registrada con ese correo.");
            return View(model);
        }

        var rol = await _usuarioRepository.GetRolPorNombreAsync(model.TipoCuenta);
        if (rol is null)
        {
            ModelState.AddModelError(string.Empty, "Los roles del sistema aún no están inicializados.");
            return View(model);
        }

        var hasher = new PasswordHasher<Usuario>();
        var usuario = new Usuario
        {
            NombreCompleto = model.NombreCompleto.Trim(),
            Email = emailNormalizado,
            RolId = rol.Id,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };
        usuario.PasswordHash = hasher.HashPassword(usuario, model.Password);

        await _usuarioRepository.AddAsync(usuario);
        await _usuarioRepository.SaveChangesAsync();

        if (model.TipoCuenta == "Reclutador")
        {
            await _empresaRepository.AddAsync(new Empresa
            {
                UsuarioId = usuario.Id,
                RazonSocial = model.RazonSocial!.Trim(),
                Sector = string.IsNullOrWhiteSpace(model.Sector) ? "Comercio y Servicios" : model.Sector.Trim(),
                Verificada = true,
                Activo = true
            });
            await _empresaRepository.SaveChangesAsync();
        }
        else
        {
            await _postulanteRepository.AddAsync(new Postulante
            {
                UsuarioId = usuario.Id,
                TituloProfesional = "Postulante TarijaEmplea",
                AniosExperiencia = 0,
                Activo = true
            });
            await _postulanteRepository.SaveChangesAsync();
        }

        await IniciarSesionCookieAsync(usuario, rol.Nombre, isPersistent: false);

        TempData["Success"] = "¡Cuenta creada! Bienvenido a TarijaEmplea.";
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccesoDenegado() => View();

    private async Task IniciarSesionCookieAsync(Usuario usuario, string nombreRol, bool isPersistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.NombreCompleto),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Role, nombreRol)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = isPersistent });
    }
}
