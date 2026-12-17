using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using proyecto_programacion_web_1.Interfaces;
using proyecto_programacion_web_1.Models;
using proyecto_programacion_web_1.ViewModels;

namespace proyecto_programacion_web_1.Controllers;

/// <summary>
/// CRUD de categorías profesionales blindado con CategoriaFormViewModel contra ataques Over-posting.
/// </summary>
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
    public IActionResult Create() => View(new CategoriaFormViewModel { Activo = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoriaFormViewModel vm)
    {
        var nombre = vm.Nombre.Trim();
        if (await _categoriaRepository.ExisteNombreAsync(nombre))
        {
            ModelState.AddModelError(nameof(vm.Nombre), "Ya existe una categoría con ese nombre.");
        }

        if (!ModelState.IsValid) return View(vm);

        // Mapeo manual del ViewModel a la Entidad real (anti Over-posting)
        var nuevaCategoria = new Categoria
        {
            Nombre = nombre,
            Descripcion = string.IsNullOrWhiteSpace(vm.Descripcion) ? null : vm.Descripcion.Trim(),
            Activo = vm.Activo
        };

        await _categoriaRepository.AddAsync(nuevaCategoria);
        await _categoriaRepository.SaveChangesAsync();

        TempData["Success"] = "Categoría creada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var categoria = await _categoriaRepository.GetByIdAsync(id);
        if (categoria is null) return NotFound();

        return View(new CategoriaFormViewModel
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            Descripcion = categoria.Descripcion,
            Activo = categoria.Activo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoriaFormViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        var categoria = await _categoriaRepository.GetByIdAsync(id);
        if (categoria is null) return NotFound();

        var nombre = vm.Nombre.Trim();
        if (await _categoriaRepository.ExisteNombreAsync(nombre, id))
        {
            ModelState.AddModelError(nameof(vm.Nombre), "Ya existe otra categoría con ese nombre.");
        }

        if (!ModelState.IsValid) return View(vm);

        categoria.Nombre = nombre;
        categoria.Descripcion = string.IsNullOrWhiteSpace(vm.Descripcion) ? null : vm.Descripcion.Trim();
        categoria.Activo = vm.Activo;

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
