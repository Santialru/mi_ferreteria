using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class ListaPrecio
{
    public long IdLista { get; set; }
    public string? Nombre { get; set; }
    public string? Moneda { get; set; }

    public List<PrecioProducto> Precios { get; set; } = new();
}

