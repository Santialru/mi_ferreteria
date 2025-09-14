using System;

namespace Mi_ferreteria.Models;

public class MovimientoStock
{
    public long IdMov { get; set; }
    public DateTimeOffset? FechaHora { get; set; }
    public string? Tipo { get; set; }
    public string? Motivo { get; set; }
    public long? IdProducto { get; set; }
    public long? IdAlmacenOrigen { get; set; }
    public long? IdAlmacenDestino { get; set; }
    public decimal? Cantidad { get; set; }
    public string? DocTipo { get; set; }
    public string? DocId { get; set; }
    public string? Observacion { get; set; }

    public Producto? Producto { get; set; }
    public Sector? AlmacenOrigen { get; set; }
    public Sector? AlmacenDestino { get; set; }
}

