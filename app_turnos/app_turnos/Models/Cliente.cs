using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace app_turnos.Models;

[Table("cliente")]
[Index("Telefono", Name = "idx_cliente_tel")]
[Index("IdComercio", "Telefono", Name = "unique_cliente_por_comercio", IsUnique = true)]
public partial class Cliente
{
    [Key]
    [Column("id_cliente")]
    public Guid IdCliente { get; set; }

    [Column("id_comercio")]
    public Guid IdComercio { get; set; }

    [Column("nombre_cliente")]
    [StringLength(150)]
    public string? NombreCliente { get; set; }

    [Column("telefono")]
    [StringLength(20)]
    public string Telefono { get; set; } = null!;

    [Column("fecha_registro")]
    public DateTime? FechaRegistro { get; set; }

    [ForeignKey("IdComercio")]
    [InverseProperty("Cliente")]
    public virtual Comercio IdComercioNavigation { get; set; } = null!;

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Turno> Turno { get; set; } = new List<Turno>();
}
