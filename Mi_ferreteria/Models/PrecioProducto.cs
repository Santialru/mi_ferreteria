using System;

namespace Mi_ferreteria.Models;

public class PrecioProducto
{
    public long IdLista { get; set; }
    public long IdProducto { get; set; }
    public DateTime FechaDesde { get; set; }
    public decimal? Precio { get; set; }

    public ListaPrecio? ListaPrecio { get; set; }
    public Producto? Producto { get; set; }
}

