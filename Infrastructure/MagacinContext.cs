using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class MagacinContext : DbContext
    {
        public DbSet<Artikal> Artikli { get; set; }
        public DbSet<Kategorija> Kategorije { get; set; }
        public DbSet<Popis> Popisi { get; set; }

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

            modelBuilder.Entity<Kategorija>()
                .Property(k => k.Naziv)
                .HasMaxLength(100);

            // Dve kategorije sa istim nazivom bile bi dvosmislene
            modelBuilder.Entity<Kategorija>()
                .HasIndex(k => k.Naziv)
                .IsUnique();

            modelBuilder.Entity<Artikal>()
                .HasOne(a => a.Kategorija) //Artikal
                .WithMany(k => k.Artikli) // Kategorija
                .HasForeignKey(a => a.KategorijaId) //Artikal
                .OnDelete(DeleteBehavior.Restrict); // kategorija se ne brise dok ima artikala

            modelBuilder.Entity<Popis>()
                .HasMany(p => p.Artikli)
                .WithMany()
                .UsingEntity<StavkaPopisa>(mb =>
                {
                    mb.HasKey(sp => new { sp.PopisId, sp.ArtikalId });
                    mb.HasOne(sp => sp.Popis)
                    .WithMany(p => p.Stavke)
                    .HasForeignKey(sp => sp.PopisId);

                    mb.HasOne(sp => sp.Artikal)
                    .WithMany()
                    .HasForeignKey(sp => sp.ArtikalId);
                });
        }
    }
}
