using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;

namespace proyecto_programacion_web_1.Controllers;


[Authorize(Roles = "Administrador")]
public class CategoriasController : Controller
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriasController(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var lista = await _categoriaRepository.GetAllConOfertasAsync();
        return View(lista);
    }

    [HttpGet]
    public IActionResult Create() => View(new Categoria { Activo = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Categoria categoria)
    {
        var nombre = categoria.Nombre.Trim();
        if (await _categoriaRepository.ExisteNombreAsync(nombre))
        {
            ModelState.AddModelError(nameof(categoria.Nombre), "Ya existe una categoría con ese nombre.");
        }

        if (!ModelState.IsValid) return View(categoria);

        categoria.Nombre = nombre;
        await _categoriaRepository.AddAsync(categoria);
        await _categoriaRepository.SaveChangesAsync();

        TempData["Success"] = "Categoría creada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id);
        if (categoria is null) return NotFound();
        return View(categoria);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Categoria categoria)
    {
        if (id != categoria.Id) return BadRequest();

        var nombre = categoria.Nombre.Trim();
        if (await _categoriaRepository.ExisteNombreAsync(nombre, id))
        {
            ModelState.AddModelError(nameof(categoria.Nombre), "Ya existe otra categoría con ese nombre.");
        }

        if (!ModelState.IsValid) return View(categoria);

        categoria.Nombre = nombre;
        _categoriaRepository.Update(categoria);
        await _categoriaRepository.SaveChangesAsync();

        TempData["Success"] = "Categoría actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEstado(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id);
        if (categoria is null) return NotFound();

        categoria.Activo = !categoria.Activo;
        _categoriaRepository.Update(categoria);
        await _categoriaRepository.SaveChangesAsync();

        TempData["Success"] = $"Estado de '{categoria.Nombre}' actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
