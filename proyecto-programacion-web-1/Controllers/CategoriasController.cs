using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using proyecto_programacion_web_1.Data;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// CRUD de categorías profesionales gestionado por el Administrador.
/// </summary>
[Authorize(Roles = "Administrador")]
public class CategoriasController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoriasController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var lista = await _context.Categorias
            .Include(c => c.Ofertas)
            .OrderBy(c => c.Nombre)
            .ToListAsync();
        return View(lista);
    }

    public IActionResult Create() => View(new Categoria { Activo = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Categoria categoria)
    {
        var nombre = categoria.Nombre.Trim();
        if (await _context.Categorias.AnyAsync(c => c.Nombre.ToLower() == nombre.ToLower()))
        {
            ModelState.AddModelError(nameof(categoria.Nombre), "Ya existe una categoría con ese nombre.");
        }

        if (!ModelState.IsValid) return View(categoria);

        categoria.Nombre = nombre;
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Categoría creada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria is null) return NotFound();
        return View(categoria);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Categoria categoria)
    {
        if (id != categoria.Id) return BadRequest();

        var nombre = categoria.Nombre.Trim();
        if (await _context.Categorias.AnyAsync(c => c.Id != id && c.Nombre.ToLower() == nombre.ToLower()))
        {
            ModelState.AddModelError(nameof(categoria.Nombre), "Ya existe otra categoría con ese nombre.");
        }

        if (!ModelState.IsValid) return View(categoria);

        categoria.Nombre = nombre;
        _context.Update(categoria);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Categoría actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria is null) return NotFound();

        categoria.Activo = !categoria.Activo;
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Estado de '{categoria.Nombre}' actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
