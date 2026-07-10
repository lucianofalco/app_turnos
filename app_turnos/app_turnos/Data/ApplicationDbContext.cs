using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using app_turnos.Models;

namespace app_turnos.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Cliente { get; set; }

    public virtual DbSet<Comercio> Comercio { get; set; }

    public virtual DbSet<Pago> Pago { get; set; }

    public virtual DbSet<Recurso> Recurso { get; set; }

    public virtual DbSet<Turno> Turno { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("cliente_pkey");

            entity.Property(e => e.IdCliente).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.IdComercioNavigation).WithMany(p => p.Cliente).HasConstraintName("cliente_id_comercio_fkey");
        });

        modelBuilder.Entity<Comercio>(entity =>
        {
            entity.HasKey(e => e.IdComercio).HasName("comercio_pkey");

            entity.Property(e => e.IdComercio).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.HoraApertura).HasDefaultValueSql("'08:00:00'::time without time zone");
            entity.Property(e => e.HoraCierre).HasDefaultValueSql("'23:00:00'::time without time zone");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("pago_pkey");

            entity.Property(e => e.IdPago).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.EstadoPago).HasDefaultValueSql("'Pendiente'::character varying");
            entity.Property(e => e.FechaPago).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.IdTurnoNavigation).WithMany(p => p.Pago).HasConstraintName("pago_id_turno_fkey");
        });

        modelBuilder.Entity<Recurso>(entity =>
        {
            entity.HasKey(e => e.IdRecurso).HasName("recurso_pkey");

            entity.Property(e => e.IdRecurso).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.EstaActivo).HasDefaultValue(true);
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.PorcentajeSena).HasDefaultValueSql("0.00");
            entity.Property(e => e.PrecioBase).HasDefaultValueSql("0.00");

            entity.HasOne(d => d.IdComercioNavigation).WithMany(p => p.Recurso).HasConstraintName("recurso_id_comercio_fkey");
        });

        modelBuilder.Entity<Turno>(entity =>
        {
            entity.HasKey(e => e.IdTurno).HasName("turno_pkey");

            entity.Property(e => e.IdTurno).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.EstadoTurno).HasDefaultValueSql("'Confirmado'::character varying");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Turno)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("turno_id_cliente_fkey");

            entity.HasOne(d => d.IdRecursoNavigation).WithMany(p => p.Turno).HasConstraintName("turno_id_recurso_fkey");

            entity.HasOne(d => d.IdUsuarioCreadorNavigation).WithMany(p => p.Turno)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("turno_id_usuario_creador_fkey");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("usuario_pkey");

            entity.Property(e => e.IdUsuario).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Rol).HasDefaultValueSql("'Empleado'::character varying");

            entity.HasOne(d => d.IdComercioNavigation).WithMany(p => p.Usuario).HasConstraintName("usuario_id_comercio_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
