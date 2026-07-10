using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace app_turnos.Models;

[Table("pago")]
[Index("ReferenciaMercadoPago", Name = "idx_pago_ref_mp")]
public partial class Pago
{
    [Key]
    [Column("id_pago")]
    public Guid IdPago { get; set; }

    [Column("id_turno")]
    public Guid IdTurno { get; set; }

    [Column("monto")]
    [Precision(10, 2)]
    public decimal Monto { get; set; }

    [Column("metodo_pago")]
    [StringLength(50)]
    public string MetodoPago { get; set; } = null!;

    [Column("tipo_pago")]
    [StringLength(30)]
    public string TipoPago { get; set; } = null!;

    [Column("estado_pago")]
    [StringLength(30)]
    public string EstadoPago { get; set; } = null!;

    [Column("referencia_mercado_pago")]
    [StringLength(255)]
    public string? ReferenciaMercadoPago { get; set; }

    [Column("fecha_pago")]
    public DateTime? FechaPago { get; set; }

    [ForeignKey("IdTurno")]
    [InverseProperty("Pago")]
    public virtual Turno IdTurnoNavigation { get; set; } = null!;
}
