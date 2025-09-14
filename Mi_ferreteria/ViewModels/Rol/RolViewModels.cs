using System.ComponentModel.DataAnnotations;
using Mi_ferreteria.Models;

namespace Mi_ferreteria.ViewModels.RolVMs;

public class RolCreateVM
{
    [Required(ErrorMessage = "Nombre es obligatorio")]
    [StringLength(120, ErrorMessage = "Nombre no puede superar 120 caracteres")]
    public string? Nombre { get; set; }

    [StringLength(500, ErrorMessage = "Descripción no puede superar 500 caracteres")]
    public string? Descripcion { get; set; }
}

public class RolUpdateVM
{
    [Required(ErrorMessage = "Nombre es obligatorio")]
    [StringLength(120, ErrorMessage = "Nombre no puede superar 120 caracteres")]
    public string? Nombre { get; set; }

    [StringLength(500, ErrorMessage = "Descripción no puede superar 500 caracteres")]
    public string? Descripcion { get; set; }
}

public class RolVM
{
    public long IdRol { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
}

public static class RolVMMapper
{
    public static RolVM ToVM(Rol r) => new()
    {
        IdRol = r.IdRol,
        Nombre = r.Nombre,
        Descripcion = r.Descripcion
    };

    public static Rol ToEntity(RolCreateVM vm) => new()
    {
        Nombre = vm.Nombre,
        Descripcion = vm.Descripcion
    };

    public static void ApplyToEntity(RolUpdateVM vm, Rol entity)
    {
        entity.Nombre = vm.Nombre;
        entity.Descripcion = vm.Descripcion;
    }
}

