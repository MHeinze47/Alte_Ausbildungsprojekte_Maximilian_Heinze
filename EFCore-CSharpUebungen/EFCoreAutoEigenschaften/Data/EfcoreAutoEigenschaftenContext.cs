using System;
using System.Collections.Generic;
using EFCoreAutoEigenschaften.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreAutoEigenschaften.Data;

public partial class EfcoreAutoEigenschaftenContext : DbContext
{
    public EfcoreAutoEigenschaftenContext()
    {
    }

    public EfcoreAutoEigenschaftenContext(DbContextOptions<EfcoreAutoEigenschaftenContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Auto> Autos { get; set; }

    public virtual DbSet<Farbe> Farbes { get; set; }

    public virtual DbSet<Marke> Markes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EFCoreAutoEigenschaften;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auto>(entity =>
        {
            entity.HasKey(e => e.AutoId).HasName("PK__Auto__F35A3E58712FD3F0");

            entity.ToTable("Auto");

            entity.Property(e => e.AutoId)
                .ValueGeneratedNever()
                .HasColumnName("AutoID");
            entity.Property(e => e.FarbeId).HasColumnName("FarbeID");
            entity.Property(e => e.MarkeId).HasColumnName("MarkeID");
            entity.Property(e => e.Ps).HasColumnName("PS");

            entity.HasOne(d => d.Farbe).WithMany(p => p.Autos)
                .HasForeignKey(d => d.FarbeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Auto__FarbeID__286302EC");

            entity.HasOne(d => d.Marke).WithMany(p => p.Autos)
                .HasForeignKey(d => d.MarkeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Auto__MarkeID__276EDEB3");
        });

        modelBuilder.Entity<Farbe>(entity =>
        {
            entity.HasKey(e => e.FarbeId).HasName("PK__Farbe__7790E0C0C4DFDBDD");

            entity.ToTable("Farbe");

            entity.Property(e => e.FarbeId)
                .ValueGeneratedNever()
                .HasColumnName("FarbeID");
            entity.Property(e => e.Bezeichnung)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.HexCode)
                .HasMaxLength(7)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Marke>(entity =>
        {
            entity.HasKey(e => e.MarkeId).HasName("PK__Marke__37C1F1E17CEA4423");

            entity.ToTable("Marke");

            entity.Property(e => e.MarkeId)
                .ValueGeneratedNever()
                .HasColumnName("MarkeID");
            entity.Property(e => e.Bezeichnung)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
