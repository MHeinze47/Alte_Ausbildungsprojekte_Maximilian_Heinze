using EFCoreDB_Schulnoten.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace EFCoreDB_Schulnoten.Data
{
    public class EFCoreDB_SchulnotenContext : DbContext
    {
        public DbSet<Klasse> Klasse { get; set; } = null!;
        public DbSet<Prozentwert> Prozentwert { get; set; } = null!;
        public DbSet<Lehrer> Lehrer { get; set; } = null!;
        public DbSet<Schueler> Schueler { get; set; } = null!;
        public DbSet<Fach> Fach { get; set; } = null!;
        public DbSet<Leistungsbewertung> Leistungsbewertung { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DbSchulnoten;Integrated Security=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Prozentwert>()
                .Property(i => i.Note)
                .HasPrecision(2, 1);
        }
    }
}
