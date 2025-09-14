namespace Mi_ferreteria.Models;

public class CodigoBarra
{
    public long IdCodBarra { get; set; }
    public long? IdProducto { get; set; }
    public string? Codigo { get; set; }
    public string? Tipo { get; set; }

    public Producto? Producto { get; set; }
}

