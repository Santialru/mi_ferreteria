using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Producto
{
    public long IdProducto { get; set; }
    public string? Sku { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public long? IdMarca { get; set; }
    public long? IdCategoria { get; set; }
    public bool? Activo { get; set; }

    public Marca? Marca { get; set; }
    public Categoria? Categoria { get; set; }
    public List<CodigoBarra> CodigosBarra { get; set; } = new();
    public List<PrecioProducto> Precios { get; set; } = new();
    public List<Existencia> Existencias { get; set; } = new();
    public List<VentaDetalle> VentaDetalles { get; set; } = new();
    public List<CompraDetalle> CompraDetalles { get; set; } = new();
}

