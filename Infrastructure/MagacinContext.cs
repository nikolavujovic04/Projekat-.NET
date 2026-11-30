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
            modelBuilder.Entity<Artikal>(a =>
            {
                a.ToTable("Artikli", t =>
                    t.HasCheckConstraint("CK_Artikli_StanjeNaLageru", "[StanjeNaLageru] >= 0"));

                a.Property(x => x.Sifra)
                    .IsRequired()
                    .HasMaxLength(50);

                // Oba endpointa (PUT i batch POST) traze artikal po sifri,
                // pa bez indeksa svaka pretraga skenira celu tabelu.
                a.HasIndex(x => x.Sifra)
                    .IsUnique();

                a.Property(x => x.Naziv)
                    .IsRequired()
                    .HasMaxLength(200);
            });
        }
    }
}
