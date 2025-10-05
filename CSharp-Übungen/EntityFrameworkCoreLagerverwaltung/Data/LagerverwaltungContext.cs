using EntityFrameworkCoreLagerverwaltung.Models;
using Microsoft.EntityFrameworkCore;


namespace EntityFrameworkCoreLagerverwaltung.Data
{
    public class LagerverwaltungContext : DbContext
    {
        public DbSet<Kiste> Kisten { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Lagerverwaltung;Integrated Security=True;");
        }
    }
}
