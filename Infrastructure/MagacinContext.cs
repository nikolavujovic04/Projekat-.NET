using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    // IdentityDbContext dodaje tabele za korisnike i role (AspNetUsers, AspNetRoles, ...)
    public class MagacinContext : IdentityDbContext<Magacioner>
    {
        public DbSet<Artikal> Artikli { get; set; }
        public DbSet<Kategorija> Kategorije { get; set; }
        public DbSet<Popis> Popisi { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\mssqllocaldb; Initial Catalog=Magacin; Integrated Security=True;")
                .LogTo(Console.WriteLine)
                .EnableSensitiveDataLogging();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Bez ovoga Identity tabele nemaju kljuceve i migracija ne prolazi
            base.OnModelCreating(modelBuilder);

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

            modelBuilder.Entity<Kategorija>()
                .HasData(
                new Kategorija { Id = 1, Naziv = "Prehrana" },
                new Kategorija { Id = 2, Naziv = "Pice" },
                new Kategorija { Id = 3, Naziv = "Higijena" },
                new Kategorija { Id = 4, Naziv = "Kucna hemija" },
                new Kategorija { Id = 5, Naziv = "Kancelarija" }
                );

            // 500 artikala za merenje (10, 100 i 500 stavki popisa).
            // Pisati 500 objekata rucno nema smisla, pa ih pravimo petljom:
            // Enumerable.Range(1, 500) daje brojeve 1..500, a Select od svakog broja pravi artikal.
            // Vrednosti su uvek iste (bez DateTime.Now, Random...), jer HasData mora svaki put da da isti seed.
            modelBuilder.Entity<Artikal>()
                .HasData(Enumerable.Range(1, 500).Select(i => new Artikal
                {
                    Id = i,
                    Sifra = $"86000000{i:D5}", // 8600000000001 ... 8600000000500 (13 cifara kao bar-kod)
                    Naziv = $"Artikal {i}",
                    StanjeNaLageru = 100,
                    KategorijaId = (i % 5) + 1
                }));
        }
    }
}
