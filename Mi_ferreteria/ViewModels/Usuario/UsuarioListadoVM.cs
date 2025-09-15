namespace Mi_ferreteria.ViewModels.UsuarioVMs;

public class UsuarioListadoVM
{
    public long IdUsuario { get; set; }
    public string? Nombre { get; set; }
    public string? Email { get; set; }
    public bool? Activo { get; set; }
    public string Roles { get; set; } = string.Empty;
    public List<string> RoleNames { get; set; } = new();
}

