using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mi_ferreteria.Models;
using Mi_ferreteria.Repository;
using Mi_ferreteria.ViewModels.UsuarioVMs;

namespace Mi_ferreteria.Controllers;

public class UsuariosMvcController : Controller
{
    private readonly IUsuarioRepository _usuarioRepo;
    private readonly IRolRepository _rolRepo;
    private readonly IUsuarioRolRepository _usuarioRolRepo;

    public UsuariosMvcController(IUsuarioRepository usuarioRepo, IRolRepository rolRepo, IUsuarioRolRepository usuarioRolRepo)
    {
        _usuarioRepo = usuarioRepo;
        _rolRepo = rolRepo;
        _usuarioRolRepo = usuarioRolRepo;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var usuarios = _usuarioRepo.ListarUsuarios();
        return View(usuarios);
    }

    [HttpGet]
    public IActionResult Create()
    {
        CargarRoles();
        return View(new UsuarioCreateWithRolVM { Activo = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(UsuarioCreateWithRolVM vm)
    {
        CargarRoles();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var usuario = new Usuario
        {
            Nombre = vm.Nombre,
            Email = vm.Email,
            Activo = vm.Activo
        };

        var ok = _usuarioRepo.CrearUsuario(usuario);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "No se pudo crear el usuario.");
            return View(vm);
        }

        if (vm.RolId.HasValue)
        {
            _usuarioRolRepo.AsignarRol(usuario.IdUsuario, vm.RolId.Value);
        }

        TempData["Success"] = $"Usuario creado con Id {usuario.IdUsuario}";
        return RedirectToAction(nameof(Create));
    }

    [HttpGet]
    public IActionResult Edit(long id)
    {
        var usuario = _usuarioRepo.ObtenerPorId(id);
        if (usuario is null) return NotFound();
        var vm = new UsuarioUpdateVM
        {
            Nombre = usuario.Nombre,
            Email = usuario.Email,
            Activo = usuario.Activo
        };
        ViewBag.IdUsuario = id;
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(long id, UsuarioUpdateVM vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.IdUsuario = id;
            return View(vm);
        }
        var usuario = new Usuario { IdUsuario = id, Nombre = vm.Nombre, Email = vm.Email, Activo = vm.Activo };
        var ok = _usuarioRepo.ActualizarUsuario(usuario);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "No se pudo actualizar el usuario.");
            ViewBag.IdUsuario = id;
            return View(vm);
        }
        TempData["Success"] = "Usuario actualizado";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(long id)
    {
        var ok = _usuarioRepo.EliminarUsuario(id);
        TempData["Success"] = ok ? "Usuario eliminado" : "No se pudo eliminar el usuario";
        return RedirectToAction(nameof(Index));
    }

    private void CargarRoles()
    {
        var roles = _rolRepo.ListarRoles()
            .Select(r => new SelectListItem { Value = r.IdRol.ToString(), Text = r.Nombre ?? $"Rol {r.IdRol}" })
            .ToList();
        ViewBag.Roles = roles;
    }
}
