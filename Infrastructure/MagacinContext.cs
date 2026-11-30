using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class MagacinContext : DbContext
    {
        public DbSet<Artikal> Artikli { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb; Initial Catalog=Magacin; Integrated Security=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Artikal>()
                .ToTable("Artikli", t => t.HasCheckConstraint("CK_Artikli_StanjeNaLageru", "[StanjeNaLageru] >= 0"));

            modelBuilder.Entity<Artikal>()
                .Property(a => a.Sifra)
                .HasMaxLength(50);

            // Oba endpointa (PUT i batch POST) traze artikal po sifri,
            // pa bez indeksa svaka pretraga skenira celu tabelu.
            modelBuilder.Entity<Artikal>()
                .HasIndex(a => a.Sifra)
                .IsUnique();

            modelBuilder.Entity<Artikal>()
                .Property(a => a.Naziv)
                .HasMaxLength(200);
        }
    }
}
