using System;
using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Venta
{
    public long IdVenta { get; set; }
    public DateTime? Fecha { get; set; }
    public long? IdCliente { get; set; }
    public long? IdSucursal { get; set; }
    public string? NroComprobante { get; set; }
    public decimal? Total { get; set; }
    public string? Estado { get; set; }
    public string? Forma { get; set; }

    public Cliente? Cliente { get; set; }
    public Sucursal? Sucursal { get; set; }
    public List<VentaDetalle> Detalles { get; set; } = new();
    public List<PagoRecibo> Pagos { get; set; } = new();
}

