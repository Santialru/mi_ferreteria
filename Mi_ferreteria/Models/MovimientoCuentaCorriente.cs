using System;

namespace Mi_ferreteria.Models;

public class MovimientoCuentaCorriente
{
    public long IdMovCc { get; set; }
    public long? IdCliente { get; set; }
    public DateTime? Fecha { get; set; }
    public string? Tipo { get; set; }
    public string? ReferenciaDoc { get; set; }
    public decimal? Debe { get; set; }
    public decimal? Haber { get; set; }
    public decimal? Saldo { get; set; }

    public Cliente? Cliente { get; set; }
}

