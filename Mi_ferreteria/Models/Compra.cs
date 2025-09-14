using System;
using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Compra
{
    public long IdCompra { get; set; }
    public DateTime? Fecha { get; set; }
    public long? IdProveedor { get; set; }
    public long? IdSucursal { get; set; }
    public string? NroComprobante { get; set; }
    public decimal? Total { get; set; }
    public string? Estado { get; set; }

    public Proveedor? Proveedor { get; set; }
    public Sucursal? Sucursal { get; set; }
    public List<CompraDetalle> Detalles { get; set; } = new();
}

