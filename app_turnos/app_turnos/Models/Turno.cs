using System;
using System.Collections.Generic;

namespace app_turnos.Models;

public partial class Turno
{
    public Guid IdTurno { get; set; }

    public Guid IdRecurso { get; set; }

    public Guid IdCliente { get; set; }

    public Guid? IdUsuarioCreador { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public string EstadoTurno { get; set; } = null!;

    public DateTime? FechaRegistro { get; set; }

    public decimal PrecioTurno { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Recurso IdRecursoNavigation { get; set; } = null!;

    public virtual Usuario? IdUsuarioCreadorNavigation { get; set; }

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
