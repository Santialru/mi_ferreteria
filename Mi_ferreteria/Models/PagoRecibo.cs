using System;

namespace Mi_ferreteria.Models;

public class PagoRecibo
{
    public long IdPago { get; set; }
    public long? IdVenta { get; set; }
    public long? IdMedioPago { get; set; }
    public DateTime? Fecha { get; set; }
    public decimal? Importe { get; set; }

    public Venta? Venta { get; set; }
    public MedioPago? MedioPago { get; set; }
}

