namespace Mi_ferreteria.Models;

public class VentaDetalle
{
    public long IdVenta { get; set; }
    public string Renglon { get; set; } = string.Empty;
    public long? IdProducto { get; set; }
    public decimal? Cantidad { get; set; }
    public decimal? PrecioUnit { get; set; }
    public string? Bonif { get; set; }

    public Venta? Venta { get; set; }
    public Producto? Producto { get; set; }
}

