using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// Controlador de autenticación con ASP.NET Core Identity (UserManager, SignInManager y RoleManager).
/// </summary>
public class CuentaController : Controller
{
    private readonly UserManager<Usuario> _userManager;
    private readonly SignInManager<Usuario> _signInManager;
    private readonly RoleManager<IdentityRole<int>> _roleManager;
    private readonly IEmpresaRepository _empresaRepository;
    private readonly IPostulanteRepository _postulanteRepository;

    public CuentaController(
        UserManager<Usuario> userManager,
        SignInManager<Usuario> signInManager,
        RoleManager<IdentityRole<int>> roleManager,
        IEmpresaRepository empresaRepository,
        IPostulanteRepository postulanteRepository)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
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
            usuario = await _userManager.FindByEmailAsync(emailNormalizado);
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty,
                "No se pudo conectar a PostgreSQL. Verifica tu contraseña en appsettings.json o appsettings.Development.json.");
            return View(model);
        }

        if (usuario is null || !usuario.Activo)
        {
            ModelState.AddModelError(string.Empty, "Credenciales inválidas o cuenta inactiva.");
            return View(model);
        }

        var verificacion = await _signInManager.CheckPasswordSignInAsync(usuario, model.Password, lockoutOnFailure: false);
        if (!verificacion.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Credenciales inválidas o cuenta inactiva.");
            return View(model);
        }

        await _signInManager.SignInWithClaimsAsync(
            usuario,
            isPersistent: model.Recordarme,
            additionalClaims: new[] { new Claim("NombreCompleto", usuario.NombreCompleto) });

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
        if (await _userManager.FindByEmailAsync(emailNormalizado) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "Ya existe una cuenta registrada con ese correo.");
            return View(model);
        }

        if (!await _roleManager.RoleExistsAsync(model.TipoCuenta))
        {
            ModelState.AddModelError(string.Empty, "Los roles del sistema aún no están inicializados.");
            return View(model);
        }

        var usuario = new Usuario
        {
            NombreCompleto = model.NombreCompleto.Trim(),
            UserName = emailNormalizado,
            Email = emailNormalizado,
            EmailConfirmed = true,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };

        var resultado = await _userManager.CreateAsync(usuario, model.Password);
        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        await _userManager.AddToRoleAsync(usuario, model.TipoCuenta);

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

        await _signInManager.SignInWithClaimsAsync(
            usuario,
            isPersistent: false,
            additionalClaims: new[] { new Claim("NombreCompleto", usuario.NombreCompleto) });

        TempData["Success"] = "¡Cuenta creada! Bienvenido a TarijaEmplea.";
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccesoDenegado() => View();
}
