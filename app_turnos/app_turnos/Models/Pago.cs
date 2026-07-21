using System;
using System.Collections.Generic;

namespace app_turnos.Models;

public partial class Pago
{
    public Guid IdPago { get; set; }

    public Guid IdTurno { get; set; }

    public decimal Monto { get; set; }

    public string MetodoPago { get; set; } = null!;

    public string TipoPago { get; set; } = null!;

    public string EstadoPago { get; set; } = null!;

    public string? ReferenciaMercadoPago { get; set; }

    public DateTime? FechaPago { get; set; }

    public virtual Turno IdTurnoNavigation { get; set; } = null!;
}
