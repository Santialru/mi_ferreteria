using System.Collections.Generic;

namespace Mi_ferreteria.Models;

public class Cliente
{
    public long IdCliente { get; set; }
    public string? NombreRazon { get; set; }
    public string? DocTipo { get; set; }
    public string? DocNro { get; set; }
    public string? Email { get; set; }
    public string? CatIva { get; set; }
    public string? LimiteCredito { get; set; }
    public decimal? SaldoInicialCc { get; set; }

    public List<Venta> Ventas { get; set; } = new();
    public List<MovimientoCuentaCorriente> MovimientosCuentaCorriente { get; set; } = new();
}

