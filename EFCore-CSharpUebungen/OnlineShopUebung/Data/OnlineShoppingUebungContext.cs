using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using OnlineShopUebung.Models;

namespace OnlineShopUebung.Data;

public partial class OnlineShoppingUebungContext : DbContext
{
    public OnlineShoppingUebungContext()
    {
    }

    public OnlineShoppingUebungContext(DbContextOptions<OnlineShoppingUebungContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Artikel> Artikels { get; set; }

    public virtual DbSet<Artikelgruppe> Artikelgruppes { get; set; }

    public virtual DbSet<Bestellung> Bestellungs { get; set; }

    public virtual DbSet<Kunde> Kundes { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=OnlineShoppingUebung;Integrated Security=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artikel>(entity =>
        {
            entity.HasKey(e => e.Artikelnummer).HasName("PK__Artikel__F722E7FBF713B1FE");

            entity.ToTable("Artikel");

            entity.Property(e => e.Artikelnummer).ValueGeneratedNever();
            entity.Property(e => e.Bezeichnung)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.HasOne(d => d.ArtikelgruppennummerNavigation).WithMany(p => p.Artikels)
                .HasForeignKey(d => d.Artikelgruppennummer)
                .HasConstraintName("FK__Artikel__Artikel__2F10007B");
        });

        modelBuilder.Entity<Artikelgruppe>(entity =>
        {
            entity.HasKey(e => e.Artikelgruppennummer).HasName("PK__Artikelg__38322A76178903F1");

            entity.ToTable("Artikelgruppe");

            entity.Property(e => e.Artikelgruppennummer).ValueGeneratedNever();
            entity.Property(e => e.Bezeichnung)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Bestellung>(entity =>
        {
            entity.HasKey(e => e.Bestellnummer).HasName("PK__Bestellu__661AA2E3A2324F1D");

            entity.ToTable("Bestellung");

            entity.Property(e => e.Bestellnummer).ValueGeneratedNever();

            entity.HasOne(d => d.KundennummerNavigation).WithMany(p => p.Bestellungs)
                .HasForeignKey(d => d.Kundennummer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Bestellun__Kunde__2E1BDC42");
        });

        modelBuilder.Entity<Kunde>(entity =>
        {
            entity.HasKey(e => e.Kundennummer).HasName("PK__Kunde__71DE4F1F02BF2172");

            entity.ToTable("Kunde");

            entity.Property(e => e.Kundennummer).ValueGeneratedNever();
            entity.Property(e => e.Nachname)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Ort)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Straße)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Vorname)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => new { e.Bestellnummer, e.Artikelnummer }).HasName("PK__Position__C9688C9C37460D9F");

            entity.ToTable("Position");

            entity.HasOne(d => d.ArtikelnummerNavigation).WithMany(p => p.Positions)
                .HasForeignKey(d => d.Artikelnummer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Position__Artike__30F848ED");

            entity.HasOne(d => d.BestellnummerNavigation).WithMany(p => p.Positions)
                .HasForeignKey(d => d.Bestellnummer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Position__Bestel__300424B4");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
