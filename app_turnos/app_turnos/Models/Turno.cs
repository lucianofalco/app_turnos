using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace app_turnos.Models;

[Table("turno")]
[Index("FechaInicio", "FechaFin", Name = "idx_turno_fechas")]
public partial class Turno
{
    [Key]
    [Column("id_turno")]
    public Guid IdTurno { get; set; }

    [Column("id_recurso")]
    public Guid IdRecurso { get; set; }

    [Column("id_cliente")]
    public Guid IdCliente { get; set; }

    [Column("id_usuario_creador")]
    public Guid? IdUsuarioCreador { get; set; }

    [Column("fecha_inicio")]
    public DateTime FechaInicio { get; set; }

    [Column("fecha_fin")]
    public DateTime FechaFin { get; set; }

    [Column("estado_turno")]
    [StringLength(30)]
    public string EstadoTurno { get; set; } = null!;

    [Column("fecha_registro")]
    public DateTime? FechaRegistro { get; set; }

    [ForeignKey("IdCliente")]
    [InverseProperty("Turno")]
    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    [ForeignKey("IdRecurso")]
    [InverseProperty("Turno")]
    public virtual Recurso IdRecursoNavigation { get; set; } = null!;

    [ForeignKey("IdUsuarioCreador")]
    [InverseProperty("Turno")]
    public virtual Usuario? IdUsuarioCreadorNavigation { get; set; }

    [InverseProperty("IdTurnoNavigation")]
    public virtual ICollection<Pago> Pago { get; set; } = new List<Pago>();

    [Column("precio_turno")]
    [Precision(10, 2)]
    public decimal PrecioTurno { get; set; }
}
