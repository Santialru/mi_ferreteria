namespace Mi_ferreteria.Models;

public class Existencia
{
    public long IdAlmacen { get; set; }
    public long IdProducto { get; set; }
    public long IdUbicacion { get; set; }
    public decimal? CantidadActual { get; set; }
    public string? StockMin { get; set; }
    public string? StockMax { get; set; }

    public Sector? Almacen { get; set; }
    public Producto? Producto { get; set; }
    public Ubicacion? Ubicacion { get; set; }
}

