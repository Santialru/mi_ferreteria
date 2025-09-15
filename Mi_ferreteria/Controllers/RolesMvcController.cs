using Microsoft.AspNetCore.Mvc;
using Mi_ferreteria.Models;
using Mi_ferreteria.Repository;
using Mi_ferreteria.ViewModels.RolVMs;

namespace Mi_ferreteria.Controllers;

public class RolesMvcController : Controller
{
    private readonly IRolRepository _rolRepo;

    public RolesMvcController(IRolRepository rolRepo)
    {
        _rolRepo = rolRepo;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var roles = _rolRepo.ListarRoles();
        return View(roles);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new RolCreateVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(RolCreateVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var rol = new Rol { Nombre = vm.Nombre, Descripcion = vm.Descripcion };
        var ok = _rolRepo.CrearRol(rol);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "No se pudo crear el rol.");
            return View(vm);
        }

        TempData["Success"] = $"Rol creado con Id {rol.IdRol}";
        return RedirectToAction(nameof(Create));
    }

    [HttpGet]
    public IActionResult Edit(long id)
    {
        var rol = _rolRepo.ObtenerPorId(id);
        if (rol is null) return NotFound();
        var vm = new RolUpdateVM { Nombre = rol.Nombre, Descripcion = rol.Descripcion };
        ViewBag.IdRol = id;
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(long id, RolUpdateVM vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.IdRol = id; return View(vm);
        }
        var rol = new Rol { IdRol = id, Nombre = vm.Nombre, Descripcion = vm.Descripcion };
        var ok = _rolRepo.ActualizarRol(rol);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "No se pudo actualizar el rol.");
            ViewBag.IdRol = id; return View(vm);
        }
        TempData["Success"] = "Rol actualizado";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(long id)
    {
        var ok = _rolRepo.EliminarRol(id);
        TempData["Success"] = ok ? "Rol eliminado" : "No se pudo eliminar el rol";
        return RedirectToAction(nameof(Index));
    }
}
