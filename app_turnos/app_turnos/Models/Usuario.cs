using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace app_turnos.Models;

[Table("usuario")]
[Index("Email", Name = "usuario_email_key", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("id_usuario")]
    public Guid IdUsuario { get; set; }

    [Column("id_comercio")]
    public Guid IdComercio { get; set; }

    [Column("email")]
    [StringLength(150)]
    public string Email { get; set; } = null!;

    [Column("password_hash")]
    [StringLength(255)]
    public string PasswordHash { get; set; } = null!;

    [Column("rol")]
    [StringLength(30)]
    public string Rol { get; set; } = null!;

    [Column("nombre_usuario")]
    [StringLength(100)]
    public string NombreUsuario { get; set; } = null!;

    [Column("fecha_registro")]
    public DateTime? FechaRegistro { get; set; }

    [ForeignKey("IdComercio")]
    [InverseProperty("Usuario")]
    public virtual Comercio IdComercioNavigation { get; set; } = null!;

    [InverseProperty("IdUsuarioCreadorNavigation")]
    public virtual ICollection<Turno> Turno { get; set; } = new List<Turno>();
}
