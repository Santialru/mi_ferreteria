using System.ComponentModel.DataAnnotations;
using Mi_ferreteria.Models;

namespace Mi_ferreteria.ViewModels.UsuarioVMs;

public class UsuarioCreateVM
{
    [StringLength(120, ErrorMessage = "Nombre no puede superar 120 caracteres")]
    public string? Nombre { get; set; }

    [StringLength(120, ErrorMessage = "Email no puede superar 120 caracteres")]
    [EmailAddress(ErrorMessage = "Email no tiene un formato válido")]
    public string? Email { get; set; }

    public bool? Activo { get; set; }
}

public class UsuarioUpdateVM
{
    [StringLength(120, ErrorMessage = "Nombre no puede superar 120 caracteres")]
    public string? Nombre { get; set; }

    [StringLength(120, ErrorMessage = "Email no puede superar 120 caracteres")]
    [EmailAddress(ErrorMessage = "Email no tiene un formato válido")]
    public string? Email { get; set; }

    public bool? Activo { get; set; }
}

public class UsuarioVM
{
    public long IdUsuario { get; set; }
    public string? Nombre { get; set; }
    public string? Email { get; set; }
    public bool? Activo { get; set; }
}

public static class UsuarioVMMapper
{
    public static UsuarioVM ToVM(Usuario u) => new()
    {
        IdUsuario = u.IdUsuario,
        Nombre = u.Nombre,
        Email = u.Email,
        Activo = u.Activo
    };

    public static Usuario ToEntity(UsuarioCreateVM vm) => new()
    {
        Nombre = vm.Nombre,
        Email = vm.Email,
        Activo = vm.Activo
    };

    public static void ApplyToEntity(UsuarioUpdateVM vm, Usuario entity)
    {
        entity.Nombre = vm.Nombre;
        entity.Email = vm.Email;
        entity.Activo = vm.Activo;
    }
}

