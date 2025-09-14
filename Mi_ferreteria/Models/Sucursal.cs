using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Sucursal
{
    public long IdSucursal { get; set; }
    public string? Nombre { get; set; }
    public string? Direccion { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }

    public List<Sector> Sectores { get; set; } = new();
    public List<Venta> Ventas { get; set; } = new();
    public List<Compra> Compras { get; set; } = new();
}

