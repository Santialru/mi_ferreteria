using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Proveedor
{
    public long IdProveedor { get; set; }
    public string? Nombre { get; set; }
    public string? Cuit { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }

    public List<Compra> Compras { get; set; } = new();
}

