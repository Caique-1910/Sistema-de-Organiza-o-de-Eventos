using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SistemaEventos.Domains;

namespace SistemaEventos.Contexts;

public partial class SistemaEventosContext : DbContext
{
    public SistemaEventosContext()
    {
    }

    public SistemaEventosContext(DbContextOptions<SistemaEventosContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Evento> Evento { get; set; }

    public virtual DbSet<Inscricao> Inscricao { get; set; }

    public virtual DbSet<Log_AlteracaoEvento> Log_AlteracaoEvento { get; set; }

    public virtual DbSet<Palestrante> Palestrante { get; set; }

    public virtual DbSet<Participante> Participante { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=D12S31-1362957\\SQLEXPRESS;Database=SistemaEventos;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Evento>(entity =>
        {
            entity.HasKey(e => e.EventoID).HasName("PK__Evento__1EEB5901B51EA6DD");

            entity.ToTable(tb => tb.HasTrigger("TR_LogAlteracaoEvento"));

            entity.Property(e => e.Local).HasMaxLength(45);
            entity.Property(e => e.Nome)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Inscricao>(entity =>
        {
            entity.HasKey(e => e.InscricaoID).HasName("PK__Inscrica__CD089C4E72F7BA62");

            entity.HasIndex(e => new { e.IdParticipante, e.IdEvento }, "UQ_Inscricao").IsUnique();

            entity.HasOne(d => d.IdEventoNavigation).WithMany(p => p.Inscricao)
                .HasForeignKey(d => d.IdEvento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inscricao_Evento");

            entity.HasOne(d => d.IdParticipanteNavigation).WithMany(p => p.Inscricao)
                .HasForeignKey(d => d.IdParticipante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inscricao_Participante");
        });

        modelBuilder.Entity<Log_AlteracaoEvento>(entity =>
        {
            entity.HasKey(e => e.LogAlteracaoEvento).HasName("PK__Log_Alte__E775D1C838DF7142");

            entity.Property(e => e.LocalAnterior)
                .HasMaxLength(45)
                .IsUnicode(false);

            entity.HasOne(d => d.IdEventoNavigation).WithMany(p => p.Log_AlteracaoEvento)
                .HasForeignKey(d => d.IdEvento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LogEvento_Evento");
        });

        modelBuilder.Entity<Palestrante>(entity =>
        {
            entity.HasKey(e => e.PalestranteID).HasName("PK__Palestra__404E96B683B47A5E");

            entity.Property(e => e.Especialidade)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasMany(d => d.Evento).WithMany(p => p.Palestrante)
                .UsingEntity<Dictionary<string, object>>(
                    "PalestranteEvento",
                    r => r.HasOne<Evento>().WithMany()
                        .HasForeignKey("EventoID")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PalestranteEvento_Evento"),
                    l => l.HasOne<Palestrante>().WithMany()
                        .HasForeignKey("PalestranteID")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PalestranteEvento_Palestrante"),
                    j =>
                    {
                        j.HasKey("PalestranteID", "EventoID").HasName("PK__Palestra__41A0232645CE65F6");
                    });
        });

        modelBuilder.Entity<Participante>(entity =>
        {
            entity.HasKey(e => e.ParticipanteID).HasName("PK__Particip__E6DEAC3F5E4B74B8");

            entity.HasIndex(e => e.Email, "UQ__Particip__A9D1053412DAD629").IsUnique();

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
