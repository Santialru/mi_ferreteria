namespace Mi_ferreteria.Models;

public class CompraDetalle
{
    public long IdCompra { get; set; }
    public string Renglon { get; set; } = string.Empty;
    public long? IdProducto { get; set; }
    public decimal? Cantidad { get; set; }
    public decimal? CostoUnitario { get; set; }
    public string? Bonif { get; set; }

    public Compra? Compra { get; set; }
    public Producto? Producto { get; set; }
}

