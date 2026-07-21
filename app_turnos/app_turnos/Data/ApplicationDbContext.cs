using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using app_turnos.Models;

namespace app_turnos.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Comercio> Comercios { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Recurso> Recursos { get; set; }

    public virtual DbSet<Turno> Turnos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=sistema_de_turnos;Username=postgres;Password=admin");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("cliente_pkey");

            entity.ToTable("cliente");

            entity.HasIndex(e => e.Telefono, "idx_cliente_tel");

            entity.HasIndex(e => new { e.IdComercio, e.Telefono }, "unique_cliente_por_comercio").IsUnique();

            entity.Property(e => e.IdCliente)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id_cliente");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdComercio).HasColumnName("id_comercio");
            entity.Property(e => e.NombreCliente)
                .HasMaxLength(150)
                .HasColumnName("nombre_cliente");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .HasColumnName("telefono");

            entity.HasOne(d => d.IdComercioNavigation).WithMany(p => p.Clientes)
                .HasForeignKey(d => d.IdComercio)
                .HasConstraintName("cliente_id_comercio_fkey");
        });

        modelBuilder.Entity<Comercio>(entity =>
        {
            entity.HasKey(e => e.IdComercio).HasName("comercio_pkey");

            entity.ToTable("comercio");

            entity.HasIndex(e => e.TelefonoWhatsapp, "comercio_telefono_whatsapp_key").IsUnique();

            entity.Property(e => e.IdComercio)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id_comercio");
            entity.Property(e => e.NombreComercio)
                .HasMaxLength(150)
                .HasColumnName("comercio");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.HoraApertura)
                .HasDefaultValueSql("'08:00:00'::time without time zone")
                .HasColumnName("hora_apertura");
            entity.Property(e => e.HoraCierre)
                .HasDefaultValueSql("'23:00:00'::time without time zone")
                .HasColumnName("hora_cierre");
            entity.Property(e => e.TelefonoWhatsapp)
                .HasMaxLength(20)
                .HasColumnName("telefono_whatsapp");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("pago_pkey");

            entity.ToTable("pago");

            entity.HasIndex(e => e.ReferenciaMercadoPago, "idx_pago_ref_mp");

            entity.Property(e => e.IdPago)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id_pago");
            entity.Property(e => e.EstadoPago)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Pendiente'::character varying")
                .HasColumnName("estado_pago");
            entity.Property(e => e.FechaPago)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("fecha_pago");
            entity.Property(e => e.IdTurno).HasColumnName("id_turno");
            entity.Property(e => e.MetodoPago)
                .HasMaxLength(50)
                .HasColumnName("metodo_pago");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasColumnName("monto");
            entity.Property(e => e.ReferenciaMercadoPago)
                .HasMaxLength(255)
                .HasColumnName("referencia_mercado_pago");
            entity.Property(e => e.TipoPago)
                .HasMaxLength(30)
                .HasColumnName("tipo_pago");

            entity.HasOne(d => d.IdTurnoNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdTurno)
                .HasConstraintName("pago_id_turno_fkey");
        });

        modelBuilder.Entity<Recurso>(entity =>
        {
            entity.HasKey(e => e.IdRecurso).HasName("recurso_pkey");

            entity.ToTable("recurso");

            entity.Property(e => e.IdRecurso)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id_recurso");
            entity.Property(e => e.DuracionTurnoMinutos)
                .HasDefaultValue(60)
                .HasColumnName("duracion_turno_minutos");
            entity.Property(e => e.EstaActivo)
                .HasDefaultValue(true)
                .HasColumnName("esta_activo");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdComercio).HasColumnName("id_comercio");
            entity.Property(e => e.PorcentajeSena)
                .HasPrecision(5, 2)
                .HasDefaultValueSql("0.00")
                .HasColumnName("porcentaje_sena");
            entity.Property(e => e.PrecioBase)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0.00")
                .HasColumnName("precio_base");
            entity.Property(e => e.NombreRecurso)
                .HasMaxLength(100)
                .HasColumnName("recurso");
            entity.Property(e => e.TipoRecurso)
                .HasMaxLength(50)
                .HasColumnName("tipo_recurso");

            entity.HasOne(d => d.IdComercioNavigation).WithMany(p => p.Recursos)
                .HasForeignKey(d => d.IdComercio)
                .HasConstraintName("recurso_id_comercio_fkey");
        });

        modelBuilder.Entity<Turno>(entity =>
        {
            entity.HasKey(e => e.IdTurno).HasName("turno_pkey");

            entity.ToTable("turno");

            entity.HasIndex(e => new { e.FechaInicio, e.FechaFin }, "idx_turno_fechas");

            entity.Property(e => e.IdTurno)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id_turno");
            entity.Property(e => e.EstadoTurno)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Confirmado'::character varying")
                .HasColumnName("estado_turno");
            entity.Property(e => e.FechaFin)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecha_inicio");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdCliente).HasColumnName("id_cliente");
            entity.Property(e => e.IdRecurso).HasColumnName("id_recurso");
            entity.Property(e => e.IdUsuarioCreador).HasColumnName("id_usuario_creador");
            entity.Property(e => e.PrecioTurno)
                .HasPrecision(10, 2)
                .HasColumnName("precio_turno");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Turnos)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("turno_id_cliente_fkey");

            entity.HasOne(d => d.IdRecursoNavigation).WithMany(p => p.Turnos)
                .HasForeignKey(d => d.IdRecurso)
                .HasConstraintName("turno_id_recurso_fkey");

            entity.HasOne(d => d.IdUsuarioCreadorNavigation).WithMany(p => p.Turnos)
                .HasForeignKey(d => d.IdUsuarioCreador)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("turno_id_usuario_creador_fkey");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("usuario_pkey");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.Email, "usuario_email_key").IsUnique();

            entity.Property(e => e.IdUsuario)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id_usuario");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdComercio).HasColumnName("id_comercio");
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(100)
                .HasColumnName("nombre_usuario");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.Rol)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Empleado'::character varying")
                .HasColumnName("rol");

            entity.HasOne(d => d.IdComercioNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.IdComercio)
                .HasConstraintName("usuario_id_comercio_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
